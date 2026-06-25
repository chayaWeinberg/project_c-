using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class ParticipantAnswer
    {
        [XmlAttribute]
        public int ParticipantId { get; set; }

        // מאנדקס את האפשרות שנבחרה (index בתוך Options)
        public int SelectedOptionIndex { get; set; }

        public ParticipantAnswer()
        {
        }
    }
}