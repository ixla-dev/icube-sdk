using System.Xml;

namespace iCube.SDK.Models.Commands.Encoder;

public class EncoderConnectResponse : MachineResponseBase
{
    public byte[] Atr { get; set; }

    public EncoderConnectResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var atr = reader.GetAttribute("atr");
        if (string.IsNullOrEmpty(atr)) return;
        var bytes = new List<byte>();
        for (var i = 0; i < atr.Length; i+= 2) 
            bytes.Add(Convert.ToByte(atr.Substring(i,2),16));
        Atr = bytes.ToArray();
    }
}

public class EncoderDisconnectResponse : MachineResponseBase
{
    public EncoderDisconnectResponse(MachineCommand command) : base(command)
    {
    }
}