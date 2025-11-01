using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Cliente
{
    internal class Client
    {
        private string host;
        private int port;

        public Client(string host, int port)
        {
            this.host = host;
            this.port = port;
        }

        public string SendRequest(string request)
        {
            String responseData = string.Empty;
            try
            {
                TcpClient client = new TcpClient(this.host, this.port);

                Byte[] data = System.Text.Encoding.UTF8.GetBytes(request);
                NetworkStream stream = client.GetStream();
                stream.Write(data, 0, data.Length);

                StringBuilder response = new StringBuilder();
                Byte[] buffer = new Byte[256];
                int bytesRead;
                do
                {
                    bytesRead = stream.Read(buffer, 0, buffer.Length);
                    response.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                } while (stream.DataAvailable);

                responseData = response.ToString();

                stream.Close();
                client.Close();
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (SocketException e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }
            return responseData;
        }
    }
}
