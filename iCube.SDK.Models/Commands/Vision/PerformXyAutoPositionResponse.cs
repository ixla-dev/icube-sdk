using System.Xml;

namespace iCube.SDK.Models.Commands.Vision;

public class PerformXyAutoPositionResponse : MachineResponseBase
{
    public double XOffset { get; set; }
    public double YOffset { get; set; }
    public double DeltaX { get; set; }
    public double DeltaY { get; set; }
    public double Correlation { get; set; }

    public PerformXyAutoPositionResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var offsetX = reader.GetAttribute("XOffset") ?? "";
        var offsetY = reader.GetAttribute("YOffset") ?? "";
        var deltaX = reader.GetAttribute("DeltaX") ?? "";
        var deltaY = reader.GetAttribute("DeltaY") ?? "";
        var correlation = reader.GetAttribute("Correlation") ?? "";

        if (!string.IsNullOrEmpty(deltaX)) DeltaX = double.Parse(deltaX);
        if (!string.IsNullOrEmpty(deltaY)) DeltaY = double.Parse(deltaY);
        if (!string.IsNullOrEmpty(offsetX)) XOffset = double.Parse(offsetX);
        if (!string.IsNullOrEmpty(offsetY)) YOffset = double.Parse(offsetY);
        if (!string.IsNullOrEmpty(correlation)) Correlation = double.Parse(correlation);
    }
}