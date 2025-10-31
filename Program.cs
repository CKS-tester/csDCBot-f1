//initiate the bot

using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var bot = new Bot();
        await bot.RunAsync();
    }
}