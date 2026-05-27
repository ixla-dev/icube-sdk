using System.Xml;

namespace iCube.SDK.Models.Commands.Interface;

public class GetLayoutsResponse : MachineResponseBase
{
    public IEnumerable<string> Layouts { get; set; } = Array.Empty<string>();
    public GetLayoutsResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var list = reader.GetAttribute("layouts");
        if (string.IsNullOrEmpty(list)) return;
        Layouts = list.Split(";");
    }
}