using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    [XmlInclude(typeof(EventManager))]
    [XmlInclude(typeof(EventHost))]
    [XmlInclude(typeof(Participant))]
    public class Person : IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Participant";

        public Person()
        {
        }
    }
}