using System.Xml;

namespace iCube.SDK.Models.Commands.Interface.Model;

public class UpdateImageEntity : Entity
{
    public byte[] Image { get; set; }
    public override void Serialize(XmlWriter writer)
    {
        writer.WriteStartElement("entity");
        writer.WriteAttributeString("Name", Name);
        writer.WriteAttributeString("Image", Convert.ToBase64String(Image));
        writer.WriteEndElement();
    }

    public UpdateImageEntity()
    {
    }
    public UpdateImageEntity(string name, byte[] imageData) : this()
    {
        Name = name;
        Image = imageData;
    }
}