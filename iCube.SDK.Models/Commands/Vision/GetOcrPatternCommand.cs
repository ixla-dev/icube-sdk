using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class GetOcrPatternCommand : MachineCommand
{
    public GetOcrPatternCommand() : base("GetOcrPattern")
    {
    }
}

public class GetOcrPatternResponse : MachineResponseBase
{
    public OcrPattern OcrPattern { get; set; }

    public GetOcrPatternResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var searchAreaLowerRightX = reader.GetAttribute("SearchAreaLowerRightX");
        var searchAreaLowerRightY = reader.GetAttribute("SearchAreaLowerRightY");
        var searchAreaUpperLeftX = reader.GetAttribute("SearchAreaUpperLeftX");
        var searchAreaUpperLeftY = reader.GetAttribute("SearchAreaUpperLeftY");
        var topLeftX = reader.GetAttribute("SearchArea");

        OcrPattern = new OcrPattern
        {
            SearchAreaLowerRightX = int.TryParse(searchAreaLowerRightX, out var a) ? a : 0,
            SearchAreaLowerRightY = int.TryParse(searchAreaLowerRightY, out var b) ? b : 0,
            SearchAreaUpperLeftX = int.TryParse(searchAreaUpperLeftX, out var c) ? c : 0,
            SearchAreaUpperLeftY = int.TryParse(searchAreaUpperLeftY, out var d) ? d : 0
        };
    }
}