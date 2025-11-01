using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Servidor
{
    internal class Server
    {
        private static int requestCounter = 0;
        private static Object lockObject = new Object();

        public void StartServer(string host, string port)
        {
            try
            {
                IPAddress localAddr = IPAddress.Parse(host);
                int localPort = Int32.Parse(port);

                TcpListener server = new TcpListener(localAddr, localPort);
                server.Start();

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    lock (lockObject)
                    {
                        requestCounter += 1;
                        Console.WriteLine("Petición #{0} recibida", requestCounter);
                    }

                    App app = new App(client);
                    Thread appThread = new Thread(new ThreadStart(app.ProcessRequest));
                    appThread.Start();
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }
        }
    }
}
