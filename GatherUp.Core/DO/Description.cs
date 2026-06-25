using System.Xml.Serialization;




namespace GatherUp.Core.DO
{
    // טיפוס מעט עוטף למחרוזת תיאור; שימושי אם רוצים כללים או קישוטי Xml מיוחדים
    public class Description
    {
        // ישמש כטקסט פנימי בתוך האלמנט ב-XML
        [XmlText]
        public string Value { get; set; } = string.Empty;

        public Description() { }

        public Description(string value) => Value = value;
    }
}