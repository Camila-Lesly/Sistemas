using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Xml
{
    public class XmlParser
    {
        public static void ProcesarXmlRequest(string xmlData, out string name, out bool hasCharger)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlData);
            var nameMode = doc.SelectSingleNode("//name");
            var chargerNode = doc.SelectSingleNode("//hasCharger");
            name = nameMode.InnerText;
            hasCharger = Convert.ToBoolean(chargerNode.InnerText);
        }

        public static string ProcesarXmlResponse(string xmlData, out int slot)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlData);
            var assignedSlot = doc.SelectSingleNode("//assignedSlot");
            var error = doc.SelectSingleNode("//error");
            slot = -1;
            if (assignedSlot != null)
            {
                slot = Convert.ToInt32(assignedSlot.InnerText);
            }
            if (error != null)
            {
                return error.InnerText;
            }
            else
            {
                return "";
            }
        }
        public static string GenerarPaqueteXmlResponse(string clientName, bool hasCharger, int reservedSlot)
        {
            XmlDocument doc = new XmlDocument();
            XmlNode docNode = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            doc.AppendChild(docNode);
            XmlNode responseNode = doc.CreateElement("RespuestaReservaPlaza");
            doc.AppendChild(responseNode);
            XmlNode nameMode = doc.CreateElement("name");
            nameMode.InnerText = clientName;
            responseNode.AppendChild(nameMode);
            XmlNode chargerNode = doc.CreateElement("hasCharger");
            chargerNode.InnerText = hasCharger.ToString();
            responseNode.AppendChild(chargerNode);
            XmlNode assignedSlotNode = doc.CreateElement("assignedSlot");
            assignedSlotNode.InnerText = reservedSlot.ToString();
            responseNode.AppendChild(assignedSlotNode);
            return doc.InnerXml;
        }
        public static string GenerarPaqueteXmlResponseError(string message)
        {
            XmlDocument doc = new XmlDocument();
            XmlNode docNode = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            doc.AppendChild(docNode);
            XmlNode responseNode = doc.CreateElement("RespuestaReservaPlaza");
            doc.AppendChild(responseNode);
            XmlNode errorNode = doc.CreateElement("error");
            errorNode.InnerText = message;
            responseNode.AppendChild(errorNode);
            return doc.InnerXml;
        }

        public static string GenerarPaqueteXmlRequest(string clientName, bool hasCharger)
        {
            XmlDocument doc = new XmlDocument();
            XmlNode docNode = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            doc.AppendChild(docNode);
            XmlNode requestNode = doc.CreateElement("PeticionReservaPlaza");
            doc.AppendChild(requestNode);
            XmlNode nameMode = doc.CreateElement("name");
            nameMode.InnerText = clientName;
            requestNode.AppendChild(nameMode);
            XmlNode chargerNode = doc.CreateElement("hasCharger");
            chargerNode.InnerText = hasCharger.ToString();
            requestNode.AppendChild(chargerNode);
            return doc.InnerXml;
        }
    }
}
