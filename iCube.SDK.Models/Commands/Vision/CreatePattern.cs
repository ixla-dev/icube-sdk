using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class CreatePatternResponse : MachineResponseBase
{
    public CreatePatternResponse(MachineCommand command) : base(command)
    {
    }
}

public class XyPattern
{
    public byte[]? Image { get; set; }
    public required string PatternName { get; set; }
    public required int PatternLowerRightX { get; set; }
    public required int PatternLowerRightY { get; set; }
    public required int PatternUpperLeftX { get; set; }
    public required int PatternUpperLeftY { get; set; }
    public required int SearchAreaLowerRightX { get; set; }
    public required int SearchAreaLowerRightY { get; set; }
    public required int SearchAreaUpperLeftX { get; set; }
    public required int SearchAreaUpperLeftY { get; set; }
    public float Threshold { get; set; }
}

public class CreatePatternCommand : MachineCommand
{
    public required XyPattern XyPattern { get; set; }

    public CreatePatternCommand() : base("createpattern")
    {
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("PatternName", XyPattern.PatternName);
        if (XyPattern.Image is not null)
            writer.WriteAttributeString("Image", Convert.ToBase64String(XyPattern.Image));

        writer.WriteAttributeString("PatternLowerRightX", XyPattern.PatternLowerRightX.ToString());
        writer.WriteAttributeString("PatternLowerRightY", XyPattern.PatternLowerRightY.ToString());
        writer.WriteAttributeString("PatternUpperLeftX", XyPattern.PatternUpperLeftX.ToString());
        writer.WriteAttributeString("PatternUpperLeftY", XyPattern.PatternUpperLeftY.ToString());
        writer.WriteAttributeString("SearchAreaLowerRightX", XyPattern.SearchAreaLowerRightX.ToString());
        writer.WriteAttributeString("SearchAreaLowerRightY", XyPattern.SearchAreaLowerRightY.ToString());
        writer.WriteAttributeString("SearchAreaUpperLeftX", XyPattern.SearchAreaUpperLeftX.ToString());
        writer.WriteAttributeString("SearchAreaUpperLeftY", XyPattern.SearchAreaUpperLeftY.ToString());
    }
}