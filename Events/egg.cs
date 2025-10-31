using Discord;
using System.Threading.Tasks;
using Discord.WebSocket;
using System.Text.RegularExpressions;

namespace Events{
    public static class Gravity{
        public static async Task EERibAsync(SocketMessage message){
            if(message.Author.IsBot) return; //ignore bots

            if(message.Content.Contains("Noah is fat", StringComparison.OrdinalIgnoreCase)){     //contains keywords        
                var reference = new MessageReference(message.Id); //reference to reply
                await message.Channel.SendMessageAsync("https://i.imgur.com/GbeOkHc.png", messageReference: reference);
            }
        }
    }
}