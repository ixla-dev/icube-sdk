using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class PerformXyAutoPositionCommand : MachineCommand
{
    public string PatternName { get; set; }

    public PerformXyAutoPositionCommand() : base("autoposition")
    {
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("PatternName", PatternName);
    }
}