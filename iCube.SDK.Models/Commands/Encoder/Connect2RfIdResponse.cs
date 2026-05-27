using System.Xml;

namespace iCube.SDK.Models.Commands.Encoder;

public class Connect2RfIdResponse : MachineResponseBase
{
    public byte[] Atr { get; set; }

    public Connect2RfIdResponse(MachineCommand command) : base(command)
    {
    }

    protected override void DeserializeAttributes(XmlReader reader)
    {
        var atr = reader.GetAttribute("ATR");
        if (string.IsNullOrEmpty(atr)) return;

        var bytes = new List<byte>();
        for (var i = 0; i < atr.Length - 2; i += 2)
        {
            var chars = atr.Substring(i, 2);
            bytes.Add(Convert.ToByte(chars, 16));
        }

        Atr = bytes.ToArray();
    }
}