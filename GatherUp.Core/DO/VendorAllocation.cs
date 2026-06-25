using System;
using System.Collections.Generic;
using System.Linq;
using GatherUp.Core.interfaces;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class VendorAllocation:IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public decimal AmountOwed { get; set; }
        public bool HasReceipt { get; set; }
        [XmlArray("Receipts")]
        [XmlArrayItem("Receipt")]
        public List<ReceiptDetails> Receipts { get; set; } = new List<ReceiptDetails>();
        public VendorAllocation()
        {

        }
    }
}
