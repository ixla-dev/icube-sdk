using System.Xml;

namespace iCube.SDK.Models.Commands.Interface.Model;

public abstract class Entity
{
    public string Name { get; set; }
    public abstract void Serialize(XmlWriter writer);
}