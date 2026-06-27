using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ConsoleClient
{
    internal class Program
    {
        const int PORT = 5000;

        static string SendCommand(string command)
        {
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, PORT);
            using Socket client = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            client.Connect(endPoint);
            client.Send(Encoding.UTF8.GetBytes(command));

            byte[] buffer = new byte[65536];
            int received = client.Receive(buffer);
            return Encoding.UTF8.GetString(buffer, 0, received);
        }

        static void PrintGames()
        {
            string response = SendCommand("get_games");
            var games = JsonSerializer.Deserialize<List<Game>>(response);

            foreach (var g in games)
            {
                Console.WriteLine($"[{g.Id}] {g.Name} ({g.YearOfRelease})");
                Console.WriteLine($"{g.Description}");
                Console.WriteLine($"Price: ${g.Price}");
                Console.WriteLine($"Picture: {g.PictureFilePath}");
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            PrintGames();

            while (true)
            {
                Console.Write("Reload games? (yes/no): ");
                string input = Console.ReadLine()?.ToLower();

                if (input == "yes")
                    PrintGames();
                else
                    break;
            }
        }
    }

    internal class Game
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int YearOfRelease { get; set; }
        public string PictureFilePath { get; set; }
    }
}