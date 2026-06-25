
using System;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    internal static class XmlDocManager
    {
        public static XDocument LoadOrCreate(string filePath, string rootName = "Root")
        {
            if (File.Exists(filePath))
                return XDocument.Load(filePath);

            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var doc = new XDocument(new XElement(rootName));
            doc.Save(filePath);
            return doc;
        }

        public static void Save(XDocument doc, string filePath)
        {
            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            doc.Save(filePath);
        }

        public static XElement CreateElementFromObject<T>(T obj, string? elementName = null) where T : class, new()
        {
            var serializer = new XmlSerializer(typeof(T));
            using var ms = new MemoryStream();
            using var writer = XmlWriter.Create(ms, new XmlWriterSettings { OmitXmlDeclaration = true, Encoding = System.Text.Encoding.UTF8 });
            serializer.Serialize(writer, obj);
            ms.Position = 0;
            var doc = XDocument.Load(ms);
            var root = doc.Root ?? new XElement(elementName ?? typeof(T).Name);
            if (!string.IsNullOrEmpty(elementName))
                root.Name = elementName;
            return root;
        }

        public static void AddElement(string filePath, XElement element)
        {
            var doc = LoadOrCreate(filePath, element.Name + "s");
            if (doc.Root == null)
                throw new InvalidOperationException("The XML document does not have a root element.");
            doc.Root.Add(element);
            Save(doc, filePath);
        }

        public static XElement? GetElementById(string filePath, string elementName, string idAttributeName, string idValue)
        {
            if (!File.Exists(filePath)) return null;
            var doc = XDocument.Load(filePath);
            return doc.Root?
                      .Elements(elementName)
                      .FirstOrDefault(e => string.Equals((string?)e.Attribute(idAttributeName), idValue, StringComparison.Ordinal));
        }

        public static bool RemoveElementById(string filePath, string elementName, string idAttributeName, string idValue)
        {
            if (!File.Exists(filePath)) return false;
            var doc = XDocument.Load(filePath);
            var el = doc.Root?
                        .Elements(elementName)
                        .FirstOrDefault(e => string.Equals((string?)e.Attribute(idAttributeName), idValue, StringComparison.Ordinal));
            if (el == null) return false;
            el.Remove();
            Save(doc, filePath);
            return true;
        }

        public static XElement[] GetElements(string filePath, string elementName)
        {
            if (!File.Exists(filePath)) return Array.Empty<XElement>();
            var doc = XDocument.Load(filePath);
            return doc.Root?.Elements(elementName).ToArray() ?? Array.Empty<XElement>();
        }
    }
}