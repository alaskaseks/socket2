using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Server
{
    internal class Program
    {
        const string DB_PATH = "games.json";
        const int PORT = 5000;

        static List<Game> LoadGames()
        {
            if (!File.Exists(DB_PATH)) return new List<Game>();
            string json = File.ReadAllText(DB_PATH);
            return JsonSerializer.Deserialize<List<Game>>(json) ?? new List<Game>();
        }

        static void SaveGames(List<Game> games)
        {
            string json = JsonSerializer.Serialize(games, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DB_PATH, json);
        }

        static string HandleCommand(string raw)
        {
            string[] parts = raw.Split('|');
            string command = parts[0].Trim().ToLower();
            List<Game> games = LoadGames();

            switch (command)
            {
                case "get_games":
                    return JsonSerializer.Serialize(games);

                case "add_game":
                    {
                        var game = JsonSerializer.Deserialize<Game>(parts[1]);
                        int nextId = 1;
                        if (games.Count > 0)
                            nextId = games[games.Count - 1].Id + 1;
                        game.Id = nextId;
                        games.Add(game);
                        SaveGames(games);
                        return "ok";
                    }

                case "delete_game":
                    {
                        int id = int.Parse(parts[1]);
                        games.RemoveAll(g => g.Id == id);
                        SaveGames(games);
                        return "ok";
                    }

                case "edit_game":
                    {
                        var updated = JsonSerializer.Deserialize<Game>(parts[1]);
                        int index = games.FindIndex(g => g.Id == updated.Id);
                        if (index == -1) return "error: not found";
                        games[index] = updated;
                        SaveGames(games);
                        return "ok";
                    }

                default:
                    return "error: unknown command";
            }
        }

        static void Main(string[] args)
        {
            if (!File.Exists(DB_PATH))
            {
                var seed = new List<Game>
                {
                    new Game { Id = 1, Name = "The Witcher 3", Description = "Open world RPG", Price = 29.99m, YearOfRelease = 2015, PictureFilePath = "witcher3.jpg" },
                    new Game { Id = 2, Name = "Cyberpunk 2077", Description = "Futuristic RPG", Price = 49.99m, YearOfRelease = 2020, PictureFilePath = "cyberpunk.jpg" },
                    new Game { Id = 3, Name = "Hades", Description = "Roguelike dungeon crawler", Price = 24.99m, YearOfRelease = 2020, PictureFilePath = "hades.jpg" }
                };
                SaveGames(seed);
            }

            IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, PORT);
            using Socket listener = new Socket(endPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(endPoint);
            listener.Listen(10);
            Console.WriteLine($"Server listening on port {PORT}...");

            while (true)
            {
                using Socket handler = listener.Accept();
                Console.WriteLine("Client connected.");

                byte[] buffer = new byte[65536];
                int received = handler.Receive(buffer);
                string message = Encoding.UTF8.GetString(buffer, 0, received);
                Console.WriteLine($"Command: {message.Split('|')[0]}");

                string response = HandleCommand(message);
                handler.Send(Encoding.UTF8.GetBytes(response));
                handler.Shutdown(SocketShutdown.Both);
                handler.Close();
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