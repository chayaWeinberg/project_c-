
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.XML
{
    public class XmlRepository<T> : IRepository<T> where T : class, IEntity, new()
    {
        private readonly string _filePath;
        private readonly string _elementName;
        private const string IdAttributeName = "Id";

        // קונסטרקטור מקבל תיקיית בסיס (baseFolder) ויוצר קובץ בשם typeof(T).Name + ".xml"
        public XmlRepository(string baseFolder)
        {
            if (string.IsNullOrWhiteSpace(baseFolder))
                throw new ArgumentException("baseFolder is required", nameof(baseFolder));

            // ודא שהתיקייה קיימת
            if (!Directory.Exists(baseFolder))
                Directory.CreateDirectory(baseFolder);

            _elementName = typeof(T).Name;
            _filePath = Path.Combine(baseFolder, _elementName + ".xml");

            // ודא שהקובץ ותחתית ה־XML קיימים
            XmlDocManager.LoadOrCreate(_filePath, _elementName + "s");
        }

        public void Add(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            if (entity.Id <= 0)
            {
                var all = GetAll();
                entity.Id = all.Any() ? all.Max(e => e.Id) + 1 : 1;
            }

            var el = XmlDocManager.CreateElementFromObject(entity, _elementName);
            var idChild = el.Element(IdAttributeName);
            idChild?.Remove();
            el.SetAttributeValue(IdAttributeName, entity.Id);
            XmlDocManager.AddElement(_filePath, el);
        }

        public T? GetById(int id)
        {
            var el = XmlDocManager.GetElementById(_filePath, _elementName, IdAttributeName, id.ToString());
            if (el == null) return null;
            return DeserializeElement(el);
        }

        public IEnumerable<T> GetAll()
        {
            var els = XmlDocManager.GetElements(_filePath, _elementName);
            return els.Select(DeserializeElement).Where(x => x != null)!;
        }

        public void Update(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            XmlDocManager.RemoveElementById(_filePath, _elementName, IdAttributeName, entity.Id.ToString());

            var el = XmlDocManager.CreateElementFromObject(entity, _elementName);
            var idChild = el.Element(IdAttributeName);
            idChild?.Remove();
            el.SetAttributeValue(IdAttributeName, entity.Id);
            XmlDocManager.AddElement(_filePath, el);
        }

        public void Delete(int id)
        {
            XmlDocManager.RemoveElementById(_filePath, _elementName, IdAttributeName, id.ToString());
        }

        private static T? DeserializeElement(XElement src)
        {
            if (src == null) return null;

            var working = new XElement(src); // clone
            var idAttr = working.Attribute(IdAttributeName);
            var idChild = working.Element(IdAttributeName);
            if (idChild != null && idAttr == null)
            {
                working.Add(new XAttribute(IdAttributeName, idChild.Value));
                idChild.Remove();
            }

            var serializer = new XmlSerializer(typeof(T));
            using var reader = working.CreateReader();
            try
            {
                var obj = serializer.Deserialize(reader) as T;
                return obj;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}