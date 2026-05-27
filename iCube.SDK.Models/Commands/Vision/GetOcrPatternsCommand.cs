using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class GetOcrPatternsCommand : MachineCommand
{
    public GetOcrPatternsCommand() : base("GetOcrPatterns")
    {
    }
}

public class GetOcrPatternsResponse : MachineResponseBase
{
    public List<string> Patterns { get; set; }

    public GetOcrPatternsResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var tokens = reader.GetAttribute("Patterns");
        if (tokens != null)
        {
            Patterns = new List<string>(tokens.Split(';'));
        }
    }
}