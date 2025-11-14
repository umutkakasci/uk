using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace EFaturaVeriban.Helpers
{
    /// <summary>
    /// XML İşlemleri için Yardımcı Sınıf
    /// </summary>
    public static class XmlHelper
    {
        /// <summary>
        /// Nesneyi XML string'e çevirir
        /// </summary>
        public static string SerializeToXml<T>(T obj)
        {
            try
            {
                var xmlSerializer = new XmlSerializer(typeof(T));
                using (var stringWriter = new StringWriter())
                {
                    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
                    {
                        Indent = true,
                        IndentChars = "  ",
                        Encoding = Encoding.UTF8,
                        OmitXmlDeclaration = false
                    }))
                    {
                        xmlSerializer.Serialize(xmlWriter, obj);
                        return stringWriter.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"XML serileştirme hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// XML string'i nesneye çevirir
        /// </summary>
        public static T DeserializeFromXml<T>(string xml)
        {
            try
            {
                var xmlSerializer = new XmlSerializer(typeof(T));
                using (var stringReader = new StringReader(xml))
                {
                    return (T)xmlSerializer.Deserialize(stringReader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"XML deserileştirme hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// XML'i formatlar ve düzenler
        /// </summary>
        public static string FormatXml(string xml)
        {
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xml);

                using (var stringWriter = new StringWriter())
                using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
                {
                    Indent = true,
                    IndentChars = "  ",
                    Encoding = Encoding.UTF8
                }))
                {
                    doc.Save(xmlWriter);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"XML formatlama hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// XML'i doğrular
        /// </summary>
        public static bool ValidateXml(string xml)
        {
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xml);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// String'i Base64'e çevirir
        /// </summary>
        public static string ToBase64(string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Base64'ü string'e çevirir
        /// </summary>
        public static string FromBase64(string base64)
        {
            var bytes = Convert.FromBase64String(base64);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
