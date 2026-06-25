
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public static class XmlSerializerEngine
    {
        public static void Save<T>(string filePath, T obj) where T : class, new()
        {
            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var serializer = new XmlSerializer(typeof(T));
            using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            serializer.Serialize(stream, obj);
        }

        public static T? Load<T>(string filePath) where T : class, new()
        {
            if (!File.Exists(filePath))
                return null;

            var serializer = new XmlSerializer(typeof(T));
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return serializer.Deserialize(stream) as T;
        }

        public static List<TItem> LoadList<TItem>(string filePath) where TItem : class, new()
        {
            var list = Load<List<TItem>>(filePath);
            return list ?? new List<TItem>();
        }

        public static void SaveList<TItem>(string filePath, List<TItem> list) where TItem : class, new()
        {
            Save(filePath, list);
        }
    }
}