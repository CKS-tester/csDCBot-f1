using Discord;
using Discord.WebSocket;
using System.Threading.Tasks;

namespace Events{
    public static class Furious{
        public static async Task FuriosAsync(SocketMessage message){
            if(message.Author.IsBot) return; //ingore bots

            if(message.Content.Contains("Furios", StringComparison.OrdinalIgnoreCase)){ //contains "furios"
                var reference = new MessageReference(message.Id); //reference to reply
                await message.Channel.SendMessageAsync("https://tenor.com/view/cat-angry-furious-furios-gif-26039002", messageReference: reference);
            }
        }
    }
}