using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Extensions.Generic
{
    public static class Generic
    {
        /// <summary>
        /// Returns an empty string if the string is null or the string if it is not.
        /// </summary>
        /// <param name="str"></param>
        public static string NoNull(this string str)
        {
            return str ?? "";
        }

        /// <summary>
        /// Converts the string to the enum type. If nothing is converted or found then the first enum type is returned.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="str"></param>
        public static T AsEnum<T>(this string str) where T : struct
        {
            str = str.NoNull().Replace(" ", "");
            T item = default(T);

            Enum.TryParse(str, true, out item);

            //If nothing is converted or found then the first enum type is returned from the default(T)
            return item;
        }

        public static T AsEnum<T>(this object obj) where T : struct
        {
            string str = "";

            if (obj != null)
                str = obj.ToString();

            return str.AsEnum<T>();
        }

        public static bool HasValue(this string str)
        {
            return !string.IsNullOrWhiteSpace(str);
        }

        public static XmlDocument AsXmlDocument(this string str)
        {
            byte[] encodedBytes = Encoding.UTF8.GetBytes(str);
            string encodedStr = "";

            using (MemoryStream ms = new MemoryStream(encodedBytes))
            using (StreamReader sr = new StreamReader(ms))
                encodedStr = sr.ReadToEnd();

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(encodedStr);
            return doc;
        }

        public static T Deserialize<T>(this string str)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            object result;

            XmlDocument xmlDoc = AsXmlDocument(str); //Do this to remove the xml declaration at beginning of xml

            using (StringReader sr = new StringReader(xmlDoc.OuterXml))
                result = serializer.Deserialize(sr);

            return (T) result;
        }

        public static T Deserialize<T>(this FileInfo fi)
        {
            string xml = File.ReadAllText(fi.FullName);

            return xml.Deserialize<T>();
        }

        public static string Serialize(this object obj, Encoding encoding = null, XmlSerializerNamespaces ns = null, bool omitXmlDeclaration = false)
        {
            if (encoding == null)
                encoding = Encoding.UTF8;

            string returnStr = "";

            if (obj.GetType().IsSerializable)
            {
                string namespaceStr = ns?.ToString();
                if (!namespaceStr.HasValue())
                {
                    ns = new XmlSerializerNamespaces();
                    ns.Add("", "");
                }

                XmlSerializer serializer = new XmlSerializer(obj.GetType(), namespaceStr);
                using (StringWriter sw = new StringWriter(encoding))
                {
                    using (XmlWriter xw = XmlWriter.Create(sw, new XmlWriterSettings { OmitXmlDeclaration = omitXmlDeclaration, Encoding = encoding }))
                    {
                        serializer.Serialize(xw, obj, ns);
                        returnStr = sw.ToString();
                    }
                }
            }

            return returnStr;
        }
    }
}
