using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Servidor
{
    public class App
    {
        private TcpClient client = null;

        public App(TcpClient client)
        {
            this.client = client;
        }

        public void ProcessRequest()
        {
            Byte[] buffer = new Byte[256];
            NetworkStream stream = client.GetStream();

            StringBuilder data = new StringBuilder();
            int bytesRead;
            do
            {
                bytesRead = stream.Read(buffer, 0, buffer.Length);
                data.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
            } while (stream.DataAvailable);

            string requestData = data.ToString();
            // Console.WriteLine("Recibido: {0}", requestData);

            string name;
            bool hasCharger;
            Xml.XmlParser.ProcesarXmlRequest(requestData,out name, out hasCharger);

            string response = "";
            int slot = -1;
            if (hasCharger)
            {
                Console.WriteLine("Petición de plaza eléctrica de {0}", name);
                slot = Parking.ReserveElectricSlot(name);
                if (slot == -1)
                {
                   response = Xml.XmlParser.GenerarPaqueteXmlResponseError( "No hay plazas eléctricas disponibles");
                }
            }
            else
            {
                Console.WriteLine("Petición de plaza normal de {0}", name);
                slot = Parking.ReserveNormalSlot(name);
                if (slot == -1)
                {
                    response = Xml.XmlParser.GenerarPaqueteXmlResponseError("No hay plazas normales disponibles");
                }
            }

            if (response == "")
            {
                response = Xml.XmlParser.GenerarPaqueteXmlResponse(name, hasCharger, slot);
            }

            Byte[] msg = System.Text.Encoding.UTF8.GetBytes(response);
            stream.Write(msg, 0, msg.Length);
            // Console.WriteLine("Enviado: {0}", xmlResponse);
            client.Close();
        }
    }
}
