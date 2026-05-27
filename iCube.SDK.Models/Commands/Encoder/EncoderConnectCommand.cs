using System.Xml;

namespace iCube.SDK.Models.Commands.Encoder;

public enum EncoderInterfaceType
{
    Contact,
    Contactless
}

public class EncoderDisconnectCommand : MachineCommand
{
    public EncoderInterfaceType Type { get; set; }

    public EncoderDisconnectCommand(EncoderInterfaceType type) : base("encoderdisconnect", true)
    {
        Type = type;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("type", Type.ToString().ToLower());
        base.SerializeAttributes(writer);
    }
}

public class EncoderConnectCommand : MachineCommand
{
    public EncoderInterfaceType Type { get; set; }

    public EncoderConnectCommand(EncoderInterfaceType type) : base("encoderconnect", true)
    {
        Type = type;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteAttributeString("type", Type.ToString().ToLower());
        base.SerializeAttributes(writer);
    }
}