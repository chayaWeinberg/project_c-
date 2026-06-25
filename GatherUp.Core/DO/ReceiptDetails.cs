
using System;
using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class ReceiptDetails
    {
        [XmlAttribute]
        public string ReceiptNumber { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public ReceiptDetails()
        {
        }

        public ReceiptDetails(string receiptNumber, decimal amount, DateTime date)
        {
            ReceiptNumber = receiptNumber;
            Amount = amount;
            Date = date;
        }
    }
}
