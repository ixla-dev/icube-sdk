using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class ReadBarcodeResponse : MachineResponseBase
{
    public string Barcode { get; set; }
    public ReadBarcodeResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var barcode = reader.GetAttribute("barcode");
        Barcode = barcode;
    }
}