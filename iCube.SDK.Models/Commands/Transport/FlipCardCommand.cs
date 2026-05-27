using System.Xml;

namespace iCube.SDK.Models.Commands.Transport;

public class FlipCardCommand : MachineCommand
{
    public FlipOverPositions Side { get; set; }
    public FlipCardCommand(FlipOverPositions side) : base("flipcard", true)
    {
        Side = side;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("Side", Side.ToString());
        base.SerializeAttributes(writer);
    }
}