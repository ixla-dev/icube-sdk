using System.Threading.Channels;
using System.Xml;

namespace iCube.SDK.Models.Commands.Interface;

public class ResetInterfaceCommand : MachineCommand
{
    public ResetInterfaceCommand() : base("resetinterface", true)
    {
    }
}

public class ResetInterfaceResponse : MachineResponseBase
{
    public ResetInterfaceResponse(MachineCommand command) : base(command)
    {
    }
}

public class GetInterfaceParametersCommand : MachineCommand
{
    public GetInterfaceParametersCommand() : base("getinterfaceparameters", true)
    {
    }
}

public class GetLaserAnalogCommand : MachineCommand
{
    public GetLaserAnalogCommand() : base("getlaseranalog")
    {
    }
}

public class LaserAnalogs
{
    public double DriverTemperature { get; set; }
    public double HeatSinkTemperature { get; set; }
    public double DiodeTemperature { get; set; }
}

public class GetLaserAnalogResponse : MachineResponseBase
{
    public LaserAnalogs Analogs { get; set; }

    public GetLaserAnalogResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        Analogs = new LaserAnalogs
        {
            DriverTemperature = Convert.ToDouble(reader.GetAttribute("drivertemperature") ?? "0.0"),
            HeatSinkTemperature = Convert.ToDouble(reader.GetAttribute("heatsinktemperature") ?? "0.0"),
            DiodeTemperature = Convert.ToDouble(reader.GetAttribute("diodetemperature") ?? "0.0")
        };
    }
}

public class InterfaceParameters
{
    public double XGain { get; set; }
    public double YGain { get; set; }
    public double XOffset { get; set; }
    public double YOffset { get; set; }
}

public class GetInterfaceParametersResponse : MachineResponseBase
{
    public InterfaceParameters? InterfaceParameters { get; set; }

    public GetInterfaceParametersResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        InterfaceParameters = new InterfaceParameters
        {
            XGain = Convert.ToDouble(reader.GetAttribute("XOffset") ?? "0.0"),
            YGain = Convert.ToDouble(reader.GetAttribute("XOffset") ?? "0.0"),
            XOffset = Convert.ToDouble(reader.GetAttribute("XOffset") ?? "0.0"),
            YOffset = Convert.ToDouble(reader.GetAttribute("XOffset") ?? "0.0")
        };
    }
}