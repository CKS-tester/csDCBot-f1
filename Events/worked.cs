using Discord;
using Discord.WebSocket;
using System.Threading.Tasks;

namespace Events
{
    public static class Quote
    {
        public static async Task WorkedAsync(SocketMessage message)
        {
            if (message.Author.IsBot) return;

            if (message.Content.Contains("It worked", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var reference = new MessageReference(message.Id);
                    var embed = new EmbedBuilder()
                        .WithDescription($"It worked on my machine. - {message.Author.Mention}")
                        .Build();
                    await message.Channel.SendMessageAsync(embed: embed, messageReference: reference);
                    return;
                } catch (Exception ex)
                {
                    Console.WriteLine($"ERROR: {nameof(WorkedAsync)}:\n{ex}");
                    return;
                }
            }
        }
    }
}