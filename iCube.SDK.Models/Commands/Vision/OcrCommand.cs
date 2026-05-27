using System.Globalization;
using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class OcrCommand : MachineCommand
{
    public string OcrName { get; set; }
    public string DataType { get; set; }
    public bool NoSpaces { get; set; }
    public int Rotation { get; set; }
    public double OffsetX { get; set; }
    public double OffsetY { get; set; }

    public OcrCommand(
        string ocrName,
        string dataType = "",
        int rotation = 0,
        bool noSpaces = false,
        double offsetX = 0d,
        double offsetY = 0d
    ) : base("ocr")
    {
        OcrName = ocrName;
        DataType = dataType;
        NoSpaces = noSpaces;
        Rotation = rotation;
        OffsetX = offsetX;
        OffsetY = offsetY;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("OCRName", OcrName);
        writer.WriteAttributeString("PatternName", OcrName);
        writer.WriteAttributeString("Rotation", Rotation.ToString());
        writer.WriteAttributeString("OffsetX", OffsetX.ToString(CultureInfo.InvariantCulture));
        writer.WriteAttributeString("OffsetY", OffsetY.ToString(CultureInfo.InvariantCulture));
        if (NoSpaces)
            writer.WriteAttributeString("NoSpaces", NoSpaces.ToString());
        if (!string.IsNullOrEmpty(DataType))
            writer.WriteAttributeString("DataType", DataType);
    }
}

public class OcrResponse : MachineResponseBase
{
    public string OCR { get; set; }

    public OcrResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        OCR = reader.GetAttribute("OCR") ?? "";
    }
}