using GatherUp.Core.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;



namespace GatherUp.Core.DO
{
    public class GatherEvent:IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal PricePerParticipant { get; set; }
        public string PaymentMethods { get; set; } = string.Empty;

        [XmlArray("ParticipantIds")]
        [XmlArrayItem("ParticipantId")]
        public List<int> ParticipantIds { get; set; }= new List<int>();
        public int ManagerId {  get; set; }
        public int HostId { get; set; }
        [XmlArray("Vendors")]
        [XmlArrayItem("Vendor")]
        public List<VendorAllocation> Vendors { get; set; } = new List<VendorAllocation>();
        [XmlArray("PollIds")]
        [XmlArrayItem("PollId")]
        public List<int> PollIds { get; set; } = new List<int>();
        public GatherEvent()
        {
           

        }


    }
}
