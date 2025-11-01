  using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace Servidor
{
    internal class Program
    {
        public static void Main()
        {
            Console.WriteLine("Servidor iniciado");

            string host = ConfigurationManager.AppSettings["host"];
            string port = ConfigurationManager.AppSettings["port"];

            Server server = new Server();
            server.StartServer(host, port);

            Console.WriteLine("Ejecución finalizada, presiona enter para cerrar.");
            Console.ReadLine();

        }
    }
}
