using GatherUp.Core.interfaces;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class PollQuestion : IEntity
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;

        [XmlArray("Options")]
        [XmlArrayItem("Option")]
        public List<string> Options { get; set; } = new List<string>();

        [XmlArray("ParticipantAnswers")]
        [XmlArrayItem("Answer")]
        public List<ParticipantAnswer> ParticipantAnswers { get; set; } = new List<ParticipantAnswer>();

        public PollQuestion()
        {
        }
    }
}