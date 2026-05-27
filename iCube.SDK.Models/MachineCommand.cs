using System.Xml;

namespace iCube.SDK.Models;

/// <summary>
/// Base type for commands and responses sent to the SDK.
/// </summary>
public class XmlMessageBase
{
    public string Name { get; set; }
    public virtual string Serialize()
    {
        using var stringWriter = new StringWriter();
        using var xmlWriter = new XmlTextWriter(stringWriter);

        xmlWriter.WriteStartElement("command");
        xmlWriter.WriteAttributeString("name", Name);
        SerializeAttributes(xmlWriter);
        xmlWriter.WriteEndElement();

        stringWriter.Flush();
        return stringWriter.ToString();
    }
        
    /// <summary>
    /// Derived types must implement serialize attributes to
    /// customize the generated XML 
    /// </summary>
    /// <param name="writer"></param>
    protected virtual void SerializeAttributes(XmlWriter writer)
    {
    } 
}

public class MachineCommand : XmlMessageBase
{
    public bool IsAsync { get; }
    // public string Name { get; }

    public MachineCommand(string name, bool isAsync = false)
    {
        IsAsync = isAsync;
        Name = name;
    }
}