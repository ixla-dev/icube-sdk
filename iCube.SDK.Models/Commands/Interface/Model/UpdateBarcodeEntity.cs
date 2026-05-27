using System.Xml;

namespace iCube.SDK.Models.Commands.Interface.Model;

public class UpdateBarcodeEntity : Entity
{
    public string Code { get; set; }
    public bool Base64 { get; set; }

    public override void Serialize(XmlWriter writer)
    {
        writer.WriteStartElement("entity");
        writer.WriteAttributeString("Name", Name);
        if (Base64)
            writer.WriteAttributeString("Code64", Base64 ? "True" : "False");
        writer.WriteAttributeString("Code", Code);
        writer.WriteEndElement();
    }

    public UpdateBarcodeEntity()
    { }
    public UpdateBarcodeEntity(string name, string code) : this()
    {
        Name = name;
        Code = code;
        Base64 = false;
    }
    public UpdateBarcodeEntity(string name, byte[] code)
    {
        Name = name;
        Code = Convert.ToBase64String(code);
        Base64 = true;
    }
}