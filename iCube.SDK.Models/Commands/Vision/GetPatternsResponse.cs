using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class GetPatternsResponse : MachineResponseBase
{
    public IEnumerable<string> Patterns { get; set; } = [];
    public GetPatternsResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var patternsList = reader.GetAttribute("Patterns")?.Trim();
        if (patternsList is null)
            return;
        Patterns = patternsList.Split(";");
    }
}