using System.Xml;
using iCube.SDK.Models.Commands.Interface.Model;

namespace iCube.SDK.Models.Commands.Interface;

public class UpdateDocumentCommand : MachineCommand
{
    public IEnumerable<Entity> Entities { get; set; }

    public UpdateDocumentCommand(IEnumerable<Entity> entities) : base("updatedocument", true)
    {
        Entities = entities;
    }

    public override string Serialize()
    {
        using var stringWriter = new StringWriter();
        using var xmlWriter = new XmlTextWriter(stringWriter);

        xmlWriter.WriteStartElement("command");
        xmlWriter.WriteAttributeString("name", Name);

        foreach (var e in Entities)
            e.Serialize(xmlWriter);

        xmlWriter.WriteFullEndElement();

        stringWriter.Flush();
        return stringWriter.ToString();
    }
}