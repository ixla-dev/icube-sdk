using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;

using iCube.SDK.Client;
using iCube.SDK.Models.Commands;
using iCube.SDK.Models.Commands.Interface.Model;
using iCube.SDK.Models.Commands.Transport;
using iCube.SDK.Models.Commands.Vision;

namespace iCube.SDK.Cli;

internal class Program
{
    private static readonly JsonSerializerOptions JsonSerializerSettings = new()
    {
        Converters = { new JsonStringEnumConverter() },
        WriteIndented = true
    };

    public static async Task Main(string[] args)
    {
        var client = new MachineClient();
        client.EnableMessageLogging();
        var address = args[0];
        var port = int.Parse(args[1]);

        Console.WriteLine($"Connecting to: {address}:{port}");

        await client.ConnectAsync(address, port);
        var machineApi = new MachineApi(client);

        while (true)
        {
            try
            {
                Console.Write("> ");
                var line = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(line))
                    continue;

                var tokens = line.Split(" ");
                var input = tokens.First();
                var cmdArgs = tokens.Skip(1).ToArray();

                switch (input)
                {
                    case "close":
                        client.Dispose();
                        break;
                    case "open_close":
                        var c = new TcpClient(cmdArgs[0], int.Parse(cmdArgs[1]));
                        var sr = new StreamReader(c.GetStream());
                        var sw = new StreamWriter(c.GetStream());

                        await sr.ReadLineAsync();
                        await sr.ReadLineAsync();

                        c.Close();
                        await sw.WriteLineAsync("""<command name="reset" />""");
                        await sw.FlushAsync();

                        break;

                    case "test_print":

                        while (true)
                        {
                            await machineApi.PrintJetDocumentAsync();
                            await machineApi.ResetInterfaceAsync();
                            await machineApi.LoadDocumentAsync("CIE_FRONT", @"c:\code\assets\laser_layouts\CIE_FRONT.sjf");
                            await machineApi.MarkLayoutAsync("CIE_FRONT");
                            Thread.Sleep(1000);
                        }

                        break;

                    case "raw":
                        var cmdName = cmdArgs[0];
                        var stringWriter = new StringWriter();
                        var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
                        {
                            Indent = false,
                            NewLineOnAttributes = false,
                            NewLineHandling = NewLineHandling.Replace,
                            NewLineChars = "",
                            Encoding = Encoding.UTF8,
                            OmitXmlDeclaration = true,
                            Async = false,
                            CloseOutput = true,
                            IndentChars = "",
                            CheckCharacters = false,
                            ConformanceLevel = ConformanceLevel.Fragment,
                            DoNotEscapeUriAttributes = true,
                            NamespaceHandling = NamespaceHandling.OmitDuplicates,
                            WriteEndDocumentOnClose = false
                        });

                        xmlWriter.WriteStartElement("command");
                        xmlWriter.WriteAttributeString("name", cmdName);

                        var argsDictionary = cmdArgs
                            .Where(c => c.StartsWith("--") && c.Contains('='))
                            .Select(c => c.Split("="))
                            .ToDictionary(argTokens => argTokens[0][2..], argTokens => argTokens[1]);

                        foreach (var (k, v) in argsDictionary)
                        {
                            xmlWriter.WriteAttributeString(k, v);
                        }

                        xmlWriter.WriteEndElement();
                        xmlWriter.Flush();
                        var cmd = stringWriter.ToString();
                        Console.WriteLine(cmd);

                        var awaitResponse = cmdArgs.Contains("await");
                        await client.SendRawAsync(cmd, awaitResponse);
                        break;

                    case "machine":
                        switch (cmdArgs[0])
                        {
                            case "status":
                                var machineStatusResponse = await machineApi.GetMachineStatus();
                                Console.WriteLine(JsonSerializer.Serialize(machineStatusResponse, JsonSerializerSettings));
                                break;
                            case "info":
                                await client.SendRawAsync("""<command name="getmachineinfo" />""");
                                break;
                            case "reset":
                                break;
                        }

                        break;
                    case "vision":
                        switch (cmdArgs[0])
                        {
                            case "xy":
                                switch (cmdArgs[1])
                                {
                                    case "execute":
                                        var result = await machineApi.PerformAutoPosition(cmdArgs[2]);
                                        Console.WriteLine($"""
                                                           correlation = {result.Correlation}
                                                           dx = {result.XOffset}
                                                           dy = {result.YOffset}
                                                           """);
                                        break;

                                    case "create":
                                        var command = File.ReadAllText(cmdArgs[1]);
                                        await client.SendRawAsync(command);
                                        break;
                                }

                                break;
                        }

                        break;

                    case "mark_layout":
                        var layout = cmdArgs[0];

                        var markOffsetX = 0d;
                        var markOffsetY = 0d;
                        if (cmdArgs.Length > 2)
                        {
                            markOffsetX = Convert.ToDouble(cmdArgs[1]);
                            markOffsetY = Convert.ToDouble(cmdArgs[2]);
                        }

                        await machineApi.MarkLayoutAsync(layout, markOffsetX, markOffsetY);
                        break;

                    case "load_document":
                        var file = cmdArgs[0];
                        var layoutName = Path.GetFileNameWithoutExtension(file);
                        await machineApi.LoadDocumentAsync(layoutName, File.ReadAllBytes(file), 0);
                        break;

                    case "get_layouts":
                        var getLayoutsResponse = await machineApi.GetLayoutsAsync();
                        foreach (var l in getLayoutsResponse.Layouts)
                        {
                            Console.WriteLine(l);
                        }

                        break;

                    case "update_document":
                        await machineApi.UpdateDocumentAsync(new List<Entity> { new UpdateTextEntity(cmdArgs[0], cmdArgs[1]) });
                        break;

                    case "interface":
                        var interfaceCmd = cmdArgs[0];
                        switch (interfaceCmd)
                        {
                            case "parameters": await machineApi.GetInterfaceParametersAsync(); break;
                            case "status": await machineApi.GetInterfaceStatusAsync(); break;
                            case "reset": await machineApi.ResetInterfaceAsync(); break;
                        }

                        break;

                    case "laser":
                        var laserSubCommand = cmdArgs[0];
                        switch (laserSubCommand)
                        {
                            case "analog": await machineApi.GetLaserAnalogsAsync(); break;
                            case "reset": await machineApi.ResetLaserAsync(); break;
                        }

                        break;


                    case "move":
                        var source = cmdArgs[0];
                        var target = cmdArgs[1];
                        if (!Enum.TryParse<MoveCardSource>(source, true, out var s))
                        {
                            Console.WriteLine($"Invalid source: {source}");
                            break;
                        }

                        if (!Enum.TryParse<MoveCardDestination>(target, true, out var d))
                        {
                            Console.WriteLine($"Invalid target: {target}");
                            break;
                        }

                        await machineApi.MoveCard(s, d);
                        break;

                    case "snap":
                        var name = cmdArgs[0];
                        var undistort = cmdArgs.Contains("--homography");
                        var response = await machineApi.GetImage(undistort);
                        File.WriteAllBytes(@$"c:\code\assets\{name}.jpeg", response.ImageData);
                        break;

                    case "reset":
                        await machineApi.ResetAsync(); break;

                    case "get_ocr_patterns":
                        var getOcrPatternsResponse = await machineApi.GetOcrPatterns();
                        foreach (var ocr in getOcrPatternsResponse.Patterns)
                        {
                            Console.WriteLine(ocr);
                        }

                        break;

                    case "ocr":
                        Console.Write("> Pattern Name: ");
                        var patternName = Console.ReadLine()?.Trim();
                        AssertNotEmpty(nameof(patternName), patternName!);
                        Console.Write("> Data Format: ");
                        var dataFormat = Console.ReadLine()?.Trim() ?? "";
                        await client.SendCommandAsync<OcrResponse>(new OcrCommand(patternName!, dataFormat, 0, true));
                        break;

                    case "q": return;

                    case "move_flip":
                        var flipPosition = cmdArgs[0];
                        if (!Enum.TryParse<FlipOverPositions>(flipPosition, true, out var flip))
                        {
                            Console.WriteLine($"Invalid flip position: {flipPosition}");
                        }

                        await machineApi.FlipCard(flip);
                        break;
                }
            }
            catch (Exception e)
            {
                WriteError(e.ToString());
            }
        }

        void AssertNotEmpty(string parameterName, string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new Exception($"{parameterName} cannot be empty");
        }

        void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}