using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class GetImageResponse : MachineResponseBase
{
    public byte[] ImageData { get; set; } = [];

    public GetImageResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var base64Encoded = reader.GetAttribute("Image");
        ImageData = base64Encoded == null ? [] : Convert.FromBase64String(base64Encoded);
    }
}