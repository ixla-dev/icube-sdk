using System.Net.Sockets;
using System.Text;
using System.Xml;

using iCube.SDK.Models;

namespace iCube.SDK.Client;

/// <summary>
/// This type abstracts the network layer and handles the application protocol, based on the type of command
/// waits for acks/execution
/// </summary>
public class MachineClient : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    /// <summary>
    /// Handler for interlock events raised by the machine when the laser interlock status changes
    /// </summary>
    public delegate void InterlockEventHandler(MachineClient sender, InterlockNotificationEventArgs args);

    /// <summary>
    /// Raised when the client receives <command name="interlock" />
    /// </summary>
    public event InterlockEventHandler OnInterlockNotification;

    private bool _disposing;
    private bool _disposed;

    private readonly TcpClient _tcpClient = new()
    {
        LingerState = new LingerOption(true, 0)
    };

    private StreamReader _reader;
    private StreamWriter _writer;

    private bool _logMessages;


    public void EnableMessageLogging()
    {
        _logMessages = true;
    }

    public void DisableMessageLogging()
    {
        _logMessages = false;
    }

    /// <summary>
    /// Opens a new tcp connection to the specified hostname:port 
    /// </summary>
    /// <param name="hostname"></param>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    public async Task ConnectAsync(string hostname, int port, CancellationToken cancellationToken = default(CancellationToken))
    {
        await _tcpClient.ConnectAsync(hostname, port, cancellationToken).ConfigureAwait(false);
        var socket = _tcpClient.Client;

        // set keep-alive to detect disconnections
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
        socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveTime, 2);
        socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveInterval, 2);
        socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveRetryCount, 2);

        var networkStream = _tcpClient.GetStream();
        _reader = new StreamReader(networkStream);
        _writer = new StreamWriter(networkStream);
        _writer.AutoFlush = true;
        await ConsumeWelcomeMessage().ConfigureAwait(false);
    }

    /// <summary>
    /// Used only by ConnectAsync to consume the welcome message from the machine
    /// </summary>
    private async Task ConsumeWelcomeMessage()
    {
        await _reader.ReadLineAsync().ConfigureAwait(false);
        await _reader.ReadLineAsync().ConfigureAwait(false);
    }

    public async Task SendRawAsync(string command, bool awaitExecution = false, int timeout = 10_000)
    {
        await _semaphore.WaitAsync();
        await _writer.WriteLineAsync(command).ConfigureAwait(false);
        using var ackXmlReader = await WaitAck();
        if (awaitExecution)
        {
            var commandExecuting = ackXmlReader.GetAttribute("valid")?.ToLowerInvariant() ?? "false";
            if (commandExecuting == "true")
                await WaitCompletion(timeout);
        }

        _semaphore.Release();
    }

    /// <summary>
    /// Sends a Machine command to the server and waits for responses accordingly. 
    /// </summary>
    /// <param name="command"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TResponse"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="Exception"></exception>
    public async Task<TResponse> SendCommandAsync<TResponse>(MachineCommand command,
        int timeout = Timeout.Infinite,
        CancellationToken cancellationToken = default(CancellationToken))
        where TResponse : MachineResponseBase
    {
        try
        {
            // i use a semaphore to avoid mixing responses. If you need to parallelize some operations
            // (typically encoding and marking) you can open a parallel connection (on port 5556 for example) 
            // and send the encoding commands there. 
            await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);

            // careful, this does not guarantee that the tcp connection is still open. The connected flag only indicates
            // that the last packet transmission was successful

            var payload = command.Serialize();

            if (_logMessages)
            {
                var log = payload;
                if (log.Length > 100)
                    log = log[..100] + "...";
                Console.WriteLine($@">> {log}");
            }

            await _writer.WriteLineAsync(payload).ConfigureAwait(false);

            // wait command valid=true/false from the server
            using var ackXmlReader = await WaitAck().ConfigureAwait(false);

            // instantiate the response object
            var response = (TResponse)Activator.CreateInstance(typeof(TResponse), command)!;

            // if this throws is a bug (response object with wrong constructor) 
            if (response is null)
                throw new Exception(
                    $"Failed to create response object via reflection for type {typeof(TResponse).Name}");

            // populate response properties
            response.Hydrate(ackXmlReader, true);

            // if the server returns valid=false then we will not receive further messages 
            if (!response.Valid) throw new Exception($"Invalid command. Error message: {response.Error}");
            if (!command.IsAsync)
                return response;

            using var executionXmlReader = await WaitCompletion(timeout).ConfigureAwait(false);

            // for async commands usually the second response (executed true/false) carries also data
            response.Hydrate(executionXmlReader, false);
            return !response.Executed
                ? throw new Exception(
                    $"Failed to execute command {command.Name}. Error message: {command.Name}")
                : response;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Wait for <command valid="true/false" /> from the server
    /// </summary>
    private async Task<XmlReader> WaitAck(int timeout = Timeout.Infinite)
    {
        var response = await WaitMessage(timeout);
        if (response is null)
            throw new IOException("Incomplete server response");
        return response.GetAttribute("valid") is null
            ? throw new Exception($"Unexpected server response: {await response.ReadOuterXmlAsync()}")
            : response;
    }


    /// <summary>
    /// Waits for valid async commands to complete execution (eg. <command executed="true/false" />)
    /// </summary>
    public async Task<XmlReader> WaitCompletion(int timeout = Timeout.Infinite)
    {
        var response = await WaitMessage(timeout);
        if (response is null)
            throw new IOException($"Incomplete server response.");

        return response.GetAttribute("executed") is null
            ? throw new Exception($"Unexpected server response: {await response.ReadOuterXmlAsync()}")
            : response;
    }

    /// <summary>
    /// Handle interlock notifications sent by the machine. These notifications are sent to all connected clients
    /// when the laser interlock changes status. You can use the GetInterlocksCommand to read the current interlock status
    /// </summary>
    /// <param name="reader"></param>
    /// <param name="line"></param>
    public void HandleInterlockEvent(XmlReader reader, string line)
    {
        if (reader.GetAttribute("name")?.Trim().ToLower() == "interlock")
            OnInterlockNotification?.Invoke(this, new InterlockNotificationEventArgs { MessageText = line });
    }

    /// <summary>
    /// Asynchronously consumes lines from the network stream until it finds a <command ... /> tag
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<XmlReader?> WaitMessage(CancellationToken cancellationToken)
    {
        string? line = null;
        var sb = new StringBuilder();
        var isConsumingResponse = false;

        while (!cancellationToken.IsCancellationRequested)
        {
            var content = await _reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (content is null)
            {
                throw new IOException("Remote host closed the connection");
            }

            if (_logMessages)
                Console.WriteLine($@"<< {content}");

            if (!isConsumingResponse && (content?.StartsWith("<command") ?? false))
            {
                isConsumingResponse = true;
                sb.Append(content.Trim());

                if (content.Contains("/>"))
                {
                    break;
                }
            }

            if (!isConsumingResponse || !(content?.Contains("/>") ?? false)) continue;
            sb.Append(content.Trim());
            break;
        }

        line = sb.ToString();

        if (string.IsNullOrEmpty(line))
            return null;
        line = line.Trim();

        using var stringReader = new StringReader(line);
        var xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
        {
            Async = true
        });
        await xmlReader.ReadAsync();
        HandleInterlockEvent(xmlReader, line);

        return xmlReader;
    }

    /// <summary>
    /// Asynchronously consumes lines from the network stream until it finds a <command/> tag
    /// </summary>
    /// <param name="timeout">The number of milliseconds to wait before cancelling the operation</param>
    /// <returns></returns>
    public async Task<XmlReader?> WaitMessage(int timeout = Timeout.Infinite)
    {
        if (timeout == Timeout.Infinite)
            return await WaitMessage(CancellationToken.None);
        using var tcs = new CancellationTokenSource();
        tcs.CancelAfter(timeout);
        return await WaitMessage(tcs.Token).ConfigureAwait(false);
    }

    /// <summary>
    /// Disposes the tcp client and the stream reader/writer
    /// </summary>
    public void Dispose()
    {
        if (_disposing || _disposed) return;
        try
        {
            _disposing = true;
            _reader.Dispose();
            _writer.Dispose();
            _tcpClient.Dispose();
        }
        catch (Exception e)
        {
            // no-op
        }

        _disposing = false;
        _disposed = true;
    }
}