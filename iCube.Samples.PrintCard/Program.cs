using iCube.SDK.Client;
using iCube.SDK.Models.Commands.Interface.Model;
using iCube.SDK.Models.Commands.Transport;

namespace iCube.Samples.PrintCard;

public class Program
{
    public static async Task Main(string[] args)
    {
        var ip_address = args[0];
        var front_sjf_path = args[1];
        var rear_sjf_path = args[2];

        var client = new MachineClient();
        client.EnableMessageLogging();
        
        await client.ConnectAsync(ip_address, 5555, CancellationToken.None);
        var api = new MachineApi(client);

        await api.LoadDocumentAsync("FRONT", await File.ReadAllBytesAsync(front_sjf_path));
        await api.LoadDocumentAsync("REAR", await File.ReadAllBytesAsync(rear_sjf_path));
        
        await api.MoveCard(MoveCardSource.Manual, MoveCardDestination.Laser);

        // this command runs template matching on a fresh camera frame
        // and return the offsets in mm for the alignment. Alignment settings 
        // are created via web-interface hosted by the machine. The system will be
        // already configured for you
        var frontAlignmentResult = await api.PerformAutoPosition("FRONT_ALIGNMENT_SETTINGS");
        
        // mark one of the preloaded layouts, 2nd and 3rd parameters are the alignment offsets

        await api.UpdateDocumentAsync(
            new List<Entity>() {
                new UpdateTextEntity("SOME_TEXT_ENTITY_NAME", "NEW VALUE"),
                new UpdateBarcodeEntity("SOME_BARCODE_ENTITY_NAME", "BARCODE/QRCode data"),
                new UpdateImageEntity("IMAGE_ENTITY_NAME", await File.ReadAllBytesAsync("SOME_IMAGE_PATH"))
            }
        );
        await api.MarkLayoutAsync("FRONT", frontAlignmentResult.XOffset, frontAlignmentResult.YOffset);
        
        
        
        await api.MoveCard(MoveCardSource.Laser, MoveCardDestination.FlipOver);
        await api.FlipCard(FlipOverPositions.Rear);
        await api.MoveCard(MoveCardSource.FlipOver, MoveCardDestination.Laser);
        
        // this command runs template matching on a fresh camera frame
        // and return the offsets in mm for the alignment
        var rearAlignmentResult = await api.PerformAutoPosition("REAR_ALIGNMENT_SETTINGS");
        await api.MarkLayoutAsync("REAR", rearAlignmentResult.XOffset, rearAlignmentResult.YOffset);

        // eject the card
        await api.MoveCard(MoveCardSource.Laser, MoveCardDestination.Exit);
    }
}