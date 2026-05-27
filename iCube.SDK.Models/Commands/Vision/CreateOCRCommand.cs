using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class OcrPattern
{
    public int CharHeight { get; set; }
    public int CharWidth { get; set; }
    public string Font { get; set; }
    public int MaxWindowingValue { get; set; }
    public int MinWindowingValue { get; set; }
    public string OCRName { get; set; }
    public int SearchAreaLowerRightX { get; set; }
    public int SearchAreaLowerRightY { get; set; }
    public int SearchAreaUpperLeftX { get; set; }
    public int SearchAreaUpperLeftY { get; set; }
    public int Threshold { get; set; }
    public bool Windowing { get; set; }
}

public class CreateOCRCommand : MachineCommand
{
    public OcrPattern OcrPattern { get; set; }

    public CreateOCRCommand() : base("createocr")
    {
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("OCRName", OcrPattern.OCRName);
        writer.WriteAttributeString("CharHeight", OcrPattern.CharHeight.ToString());
        writer.WriteAttributeString("CharWidth", OcrPattern.CharWidth.ToString());
        writer.WriteAttributeString("Font", OcrPattern.Font);
        writer.WriteAttributeString("MaxWindowingValue", OcrPattern.MaxWindowingValue.ToString());
        writer.WriteAttributeString("MinWindowingValue", OcrPattern.MinWindowingValue.ToString());
        writer.WriteAttributeString("SearchAreaLowerRightX", OcrPattern.SearchAreaLowerRightX.ToString());
        writer.WriteAttributeString("SearchAreaLowerRightY", OcrPattern.SearchAreaLowerRightY.ToString());
        writer.WriteAttributeString("SearchAreaUpperLeftX", OcrPattern.SearchAreaUpperLeftX.ToString());
        writer.WriteAttributeString("SearchAreaUpperLeftY", OcrPattern.SearchAreaUpperLeftY.ToString());
        writer.WriteAttributeString("Threshold", OcrPattern.Threshold.ToString());
        writer.WriteAttributeString("Windowing", OcrPattern.Windowing.ToString());

        base.SerializeAttributes(writer);
    }
}

public class CreateOCRResponse : MachineResponseBase
{
    public CreateOCRResponse(MachineCommand command) : base(command)
    {
    }
}