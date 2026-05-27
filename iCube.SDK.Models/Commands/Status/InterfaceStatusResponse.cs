using System.Xml;

namespace iCube.SDK.Models.Commands.Status;

public class InterfaceStatusResponse : MachineResponseBase
{
    public InterfaceStatus Status { get; set; }

    public InterfaceStatusResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var statusStr = reader.GetAttribute("interfacestatus");
        if (Enum.TryParse<InterfaceStatus>(statusStr, out var result))
            Status = result;
    }
}