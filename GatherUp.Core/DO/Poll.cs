using System;
using GatherUp.Core.interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class Poll: IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public  string Name { get; set; }=string.Empty;
        public Description Description { get; set; } = new Description();
        [XmlArray("Questions")]
        [XmlArrayItem("Question")]
        public List<PollQuestion> Questions { get; set; } = new List<PollQuestion>();
        public Poll()
        {
        }

    }
}
