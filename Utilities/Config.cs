using System;
using System.IO;
using System.Text.Json;

public class Config
{
    public string Token { get; set; } = "";
    public ulong GuildId { get; set; }
    public ulong DSSubmit { get; set; } 
    public ulong GradeChannel { get; set; }

    public static Config Load()
    {
        string path = "config.json";

        if (!File.Exists(path))
        {
            var defaultConfig = new Config
            {
                Token = "YOUR_BOT_TOKEN_HERE",
                GuildId = 0
            };
            File.WriteAllText(path, JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("Fill in config.json!");
            Environment.Exit(0);
        }

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Config>(json)!;
    }
}
