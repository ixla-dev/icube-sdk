using System.Xml;

namespace iCube.SDK.Models.Commands.Encoder;

public class Transmit2RfIdCommand : MachineCommand
{
    public byte[] Apdu { get; set; }
    public Transmit2RfIdCommand(byte[] apdu) : base("transmit2rfid")
    {
        Apdu = apdu;
    }

    protected override void SerializeAttributes(XmlWriter writer)
    {
        writer.WriteStartAttribute("APDU");
        writer.WriteValue(Convert.ToBase64String(Apdu));
        writer.WriteEndAttribute();
    }
}