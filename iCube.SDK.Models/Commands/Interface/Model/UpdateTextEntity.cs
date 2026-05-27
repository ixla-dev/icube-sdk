using System.Xml;

namespace iCube.SDK.Models.Commands.Interface.Model;

public class UpdateTextEntity : Entity
{
    public string Text { get; set; }
    public override void Serialize(XmlWriter writer)
    {
        writer.WriteStartElement("entity");
        writer.WriteAttributeString("Name", Name);
        writer.WriteAttributeString("Text", Text);
        writer.WriteEndElement();
    }

    public UpdateTextEntity()
    {
    }
    public UpdateTextEntity(string name, string text) : this()
    {
        Name = name;
        Text = text;
    }
}