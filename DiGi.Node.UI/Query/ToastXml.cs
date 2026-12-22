using System;
using System.Globalization;
using System.Text;
using System.Xml;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the XML document of a toast notification for the event.
        /// </summary>
        /// <param name="nodeEvent">The event whose identifier and text are shown; a null event or a null or white-space text produces no document.</param>
        /// <returns>The toast XML document, or null when the event or its text is missing.</returns>
        public static string? ToastXml(DiGi.Node.Classes.NodeEvent? nodeEvent)
        {
            if (nodeEvent == null || string.IsNullOrWhiteSpace(nodeEvent.Text))
            {
                return null;
            }

            string text = nodeEvent.Text;
            StringBuilder cleanedText = new(text.Length);
            for (int index = 0; index < text.Length; index++)
            {
                char current = text[index];
                if (char.IsHighSurrogate(current) && index + 1 < text.Length)
                {
                    char next = text[index + 1];
                    if (char.IsLowSurrogate(next) && XmlConvert.IsXmlSurrogatePair(next, current))
                    {
                        cleanedText.Append(current);
                        cleanedText.Append(next);
                        index++;
                    }
                }
                else if (XmlConvert.IsXmlChar(current))
                {
                    cleanedText.Append(current);
                }
            }

            string id = nodeEvent.Id.ToString("D", CultureInfo.InvariantCulture);
            StringBuilder xml = new();
            using (XmlWriter xmlWriter = XmlWriter.Create(xml, new XmlWriterSettings() { OmitXmlDeclaration = true }))
            {
                xmlWriter.WriteStartElement("toast");
                xmlWriter.WriteAttributeString("launch", id);

                xmlWriter.WriteStartElement("visual");
                xmlWriter.WriteStartElement("binding");
                xmlWriter.WriteAttributeString("template", "ToastGeneric");
                xmlWriter.WriteElementString("text", "DiGi Node");
                xmlWriter.WriteElementString("text", cleanedText.ToString());
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();

                xmlWriter.WriteStartElement("actions");
                xmlWriter.WriteStartElement("action");
                xmlWriter.WriteAttributeString("content", "Open");
                xmlWriter.WriteAttributeString("arguments", id);
                xmlWriter.WriteAttributeString("activationType", "foreground");
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndElement();

                xmlWriter.WriteEndElement();
            }

            return xml.ToString();
        }
    }
}