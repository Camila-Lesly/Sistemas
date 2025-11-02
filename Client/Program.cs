using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Text;
using System.Threading.Tasks;

namespace Cliente
{
    public interface MovieTicketInterface
    {
        string GetTicketStatus(string stringToPrint);
    }

    class MyClient
    {
        public static void Main()
        {
            TcpChannel tcpChannel = new TcpChannel();
            ChannelServices.RegisterChannel(tcpChannel);
            Type requiredType = typeof(MovieTicketInterface);
            MovieTicketInterface remoteObject =
            (MovieTicketInterface)Activator.GetObject(requiredType,
            "tcp://localhost:9998/MovieTicketBooking");
            Console.WriteLine(remoteObject.GetTicketStatus("Ticket No: 3344"));
        }
    }
}