using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class GetImageCommand : MachineCommand
{
    public bool Homography { get; set; }

    public GetImageCommand(bool undistort) : base("getimage", isAsync: false)
    {
        Homography = undistort;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("Homography", Homography ? "true" : "false");
    }
}