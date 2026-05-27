using System.Xml;

namespace iCube.SDK.Models.Commands.Transport;

public class MoveCardCommand : MachineCommand
{
    public MoveCardSource Source { get; set; }
    public MoveCardDestination Destination { get; set; }

    public MoveCardCommand(MoveCardSource source, MoveCardDestination destination) : base("movecard", true)
    {
        Source = source;
        Destination = destination;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString(
            localName: "source",
            value: Source.ToString().ToLowerInvariant()
        );

        writer.WriteAttributeString(
            localName: "destination",
            value: Destination.ToString().ToLowerInvariant()
        );
    }
}

// public class MoveFlipCommand : MachineCommand
// {
//     public FlipOverPositions Side { get; set; }
//
//     public MoveFlipCommand(FlipOverPositions position) : base("moveflip", true)
//     {
//         Side = position;
//     }
//
//     protected override void SerializeAttributes(XmlWriter writer)
//     {
//         writer.WriteAttributeString("Side", Side.ToString().ToLowerInvariant());
//     }
// }
//
// public class MoveFlipResponse : MachineResponseBase
// {
//     public MoveFlipResponse(MachineCommand command) : base(command)
//     {
//     }
// }