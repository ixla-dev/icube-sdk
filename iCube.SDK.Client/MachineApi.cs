using iCube.SDK.Models.Commands;
using iCube.SDK.Models.Commands.Encoder;
using iCube.SDK.Models.Commands.Interface;
using iCube.SDK.Models.Commands.Interface.Model;
using iCube.SDK.Models.Commands.Laser;
using iCube.SDK.Models.Commands.Status;
using iCube.SDK.Models.Commands.System;
using iCube.SDK.Models.Commands.Transport;
using iCube.SDK.Models.Commands.Vision;

namespace iCube.SDK.Client;

/// <summary>
/// This is a Facade for the machines API surface. It uses the Machine client to handle the
/// communication. I didn't implement the entire machine API, feel free to extend/modify
/// </summary>
public class MachineApi : IDisposable
{
        
    private readonly MachineClient _client;

    /// <summary>
    /// </summary>
    /// <param name="client">A machine client. Make sure you call ConnectAsync on the machine client instance before trying to use the methods of this class</param>
    public MachineApi(MachineClient client)
    {
        _client = client;
    }

    public async Task<MoveCardResponse> MoveCard(MoveCardSource source, MoveCardDestination destination)
    {
        return await _client.SendCommandAsync<MoveCardResponse>(new MoveCardCommand(source, destination)).ConfigureAwait(false);
    }

    public async Task<OcrResponse> Ocr(string patternName,
        int rotation = 0,
        string dataFormat = "",
        bool noSpaces = false)
    {
        return await _client.SendCommandAsync<OcrResponse>(
                new OcrCommand(patternName, dataFormat, rotation, noSpaces))
            .ConfigureAwait(false);
    }

    public async Task<FlipCardResponse> FlipCard(FlipOverPositions flipPosition)
    {
        return await _client.SendCommandAsync<FlipCardResponse>(new FlipCardCommand(flipPosition)).ConfigureAwait(false);
    }

    /// <summary>
    /// Resets the machine and waits for the response
    /// </summary>
    /// <returns>A ResetResponse object</returns>
    public async Task<ResetResponse> ResetAsync() =>
        await _client.SendCommandAsync<ResetResponse>(new ResetCommand()).ConfigureAwait(false);

    /// <summary>
    /// Returns the machine status
    /// </summary>
    /// <returns></returns>
    public async Task<MachineStatusResponse> GetMachineStatus() =>
        await _client.SendCommandAsync<MachineStatusResponse>(new MachineStatusCommand()).ConfigureAwait(false);

    /// <summary>
    /// Moves a passport from the feeder to the laser position
    /// </summary>
    /// <returns></returns>
    public async Task<LoadPassportResponse> LoadPassportAsync() =>
        await _client.SendCommandAsync<LoadPassportResponse>(new LoadPassportCommand()).ConfigureAwait(false);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public async Task<ReadBarcodeResponse> ReadBarcodeAsync() =>
        await _client.SendCommandAsync<ReadBarcodeResponse>(new ReadBarcodeCommand()).ConfigureAwait(false);

    /// <summary>
    /// Ejects a passport from the laser position
    /// </summary>
    /// <returns></returns>
    public async Task<EjectResponse> EjectAsync() =>
        await _client.SendCommandAsync<EjectResponse>(new EjectCommand()).ConfigureAwait(false);

    /// <summary>
    /// Retrieves the list of currently loaded layouts in SAMLight
    /// </summary>
    /// <returns></returns>
    public async Task<GetLayoutsResponse> GetLayoutsAsync() =>
        await _client.SendCommandAsync<GetLayoutsResponse>(new GetLayoutsCommand()).ConfigureAwait(false);

    /// <summary>
    /// Loads a new document in samlight
    /// </summary>
    /// <param name="layoutName">The name that will be used to reference the loaded sjf file in other calls (eg. MarkLayout)</param>
    /// <param name="data"></param>
    /// <param name="rotation"></param>
    /// <returns></returns>
    public async Task<LoadDocumentResponse> LoadDocumentAsync(string layoutName,
        byte[] data,
        int rotation = 0) =>
        await _client.SendCommandAsync<LoadDocumentResponse>(new LoadDocumentCommand(layoutName, data, rotation)).ConfigureAwait(false);

    public async Task<LoadDocumentResponse> LoadDocumentAsync(string layoutName,
        string filePath,
        int rotation = 0) =>
        await _client.SendCommandAsync<LoadDocumentResponse>(new LoadDocumentCommand(layoutName, await File.ReadAllBytesAsync(filePath),
            rotation)).ConfigureAwait(false);

    /// <summary>
    /// Updates data in the current layout
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    public async Task<UpdateDocumentResponse> UpdateDocumentAsync(IEnumerable<Entity> entities) =>
        await _client.SendCommandAsync<UpdateDocumentResponse>(new UpdateDocumentCommand(entities)).ConfigureAwait(false);

    /// <summary>
    /// Tries to connect to a smart card using the contactless reader using the PCSC interface
    /// </summary>
    /// <returns>A Connect2RfIdRespnose object. The response object contains </returns>
    public async Task<Connect2RfIdResponse> Connect2RfId() =>
        await _client.SendCommandAsync<Connect2RfIdResponse>(new Connect2RfIdCommand()).ConfigureAwait(false);

    /// <summary>
    /// Tries to send an APDU to the card
    /// </summary>
    /// <param name="apdu"></param>
    /// <returns></returns>
    public async Task<Transmit2RfIdResponse> Transmit2RfId(params byte[] apdu) =>
        await _client.SendCommandAsync<Transmit2RfIdResponse>(new Transmit2RfIdCommand(apdu)).ConfigureAwait(false);


    public async Task<EncoderDisconnectResponse> EncoderDisconnect(EncoderInterfaceType type)
        => await _client.SendCommandAsync<EncoderDisconnectResponse>(new EncoderDisconnectCommand(type)).ConfigureAwait(false);

    public async Task<EncoderConnectResponse> EncoderConnect(EncoderInterfaceType type) =>
        await _client.SendCommandAsync<EncoderConnectResponse>(new EncoderConnectCommand(type)).ConfigureAwait(false);

    /// <summary>
    /// Marks the specified layout
    /// </summary>
    /// <param name="layout">The name of the layout we want to mark. Layouts name are given when LoadDocument is called</param>
    /// <param name="offsetX">x offset in mm by which entities will be translated before marking</param>
    /// <param name="offsetY">y offset in mm by which entities will be translated before marking</param>
    /// <param name="angle">angle by which entities will be rotated before marking</param>
    /// <returns>Returns when the mark process ends</returns>
    public async Task<MarkLayoutResponse> MarkLayoutAsync(string layout,
        double offsetX = 0.0d,
        double offsetY = 0.0d,
        double angle = 0.0d) =>
        await _client.SendCommandAsync<MarkLayoutResponse>(new MarkLayoutCommand
        {
            Layout = layout,
            XOffset = offsetX,
            YOffset = offsetY,
            Angle = angle
        }).ConfigureAwait(false);

    /// <summary>
    /// Get the list of XY AutoPosition patterns present in the system. AutoPosition patterns
    /// can be created using the web interface
    /// </summary>
    /// <returns></returns>
    public async Task<GetPatternsResponse> GetPatterns() =>
        await _client.SendCommandAsync<GetPatternsResponse>(new GetPatternsCommand()).ConfigureAwait(false);

    /// <summary>
    /// Executes XY AutoPosition
    /// </summary>
    /// <param name="patternName">The pattern we want to use as a reference</param>
    /// <returns>
    /// If the pattern matches, returns the offsets by which we should translate entities
    /// before marking
    /// </returns>
    public async Task<PerformXyAutoPositionResponse> PerformAutoPosition(string patternName) =>
        await _client.SendCommandAsync<PerformXyAutoPositionResponse>(new PerformXyAutoPositionCommand
        {
            PatternName = patternName
        }).ConfigureAwait(false);

    /// <summary>
    /// Disposes the underlying MachineClient
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Retrieves a camera frame in jpeg format
    /// </summary>
    /// <returns></returns>
    public async Task<GetImageResponse> GetImage(bool undistort = true)
    {
        return await _client.SendCommandAsync<GetImageResponse>(new GetImageCommand(undistort)).ConfigureAwait(false);
    }

    public async Task ResetLaserAsync()
        => await _client.SendCommandAsync<ResetLaserResponse>(new ResetLaserCommand()).ConfigureAwait(false);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<InterfaceStatusResponse> GetInterfaceStatusAsync()
        => await _client.SendCommandAsync<InterfaceStatusResponse>(new GetInterfaceStatusCommand()).ConfigureAwait(false);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public async Task<CreatePatternResponse> CreateXyPattern(CreatePatternCommand command)
        => await _client.SendCommandAsync<CreatePatternResponse>(command).ConfigureAwait(false);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public async Task<ResetInterfaceResponse> ResetInterfaceAsync()
        => await _client.SendCommandAsync<ResetInterfaceResponse>(new ResetInterfaceCommand()).ConfigureAwait(false);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public async Task<GetOcrPatternsResponse> GetOcrPatterns()
        => await _client.SendCommandAsync<GetOcrPatternsResponse>(new GetOcrPatternsCommand()).ConfigureAwait(false);

    /// <summary>
    /// </summary>
    public async Task Connect2Chip()
        => await _client.SendCommandAsync<EncoderConnectResponse>(
                new EncoderConnectCommand(EncoderInterfaceType.Contact))
            .ConfigureAwait(false);

    /// <summary>
    /// </summary>
    /// <param name="ocrCommand"></param>
    /// <returns></returns>
    public async Task<CreateOCRResponse> CreateOcr(CreateOCRCommand ocrCommand)
        => await _client.SendCommandAsync<CreateOCRResponse>(ocrCommand).ConfigureAwait(false);

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public async Task<InterfaceParameters> GetInterfaceParametersAsync()
    {
        var response = await _client.SendCommandAsync<GetInterfaceParametersResponse>(new GetInterfaceParametersCommand()).ConfigureAwait(false);
        return response.InterfaceParameters!;
    }

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public async Task<LaserAnalogs> GetLaserAnalogsAsync()
    {
        var response = await _client.SendCommandAsync<GetLaserAnalogResponse>(new GetLaserAnalogCommand()).ConfigureAwait(false);
        return response.Analogs;
    }


    public async Task<MachineInfo> GetMachineInfoAsync()
    {
        var response = await _client.SendCommandAsync<GetMachineInfoResponse>(new GetMachineInfoCommand()).ConfigureAwait(false);
        return response.MachineInfo;
    }

    public async Task<PrintJetDocumentResponse> PrintJetDocumentAsync()
    {
        var response = await _client.SendCommandAsync<PrintJetDocumentResponse>(new PrintJetDocumentCommand()).ConfigureAwait(false);
        return response;
    }
}