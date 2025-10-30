using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Events;


public class MessageHandler
{
    private readonly DiscordSocketClient _client;

    public MessageHandler(DiscordSocketClient client)
    {
        _client = client;
        _client.MessageReceived += HandleMessageAsync;
    }

    private async Task HandleMessageAsync(SocketMessage message)
    {
        if (message.Author.IsBot) return;
	
        if (message.Content.Contains("furios", StringComparison.OrdinalIgnoreCase))
        {
            var embed = new EmbedBuilder()
                .WithTitle("Furios cat")
                .WithDescription($"{message.Author.Username} made this cat furios!")
                .WithImageUrl("https://www.gannett-cdn.com/-mm-/d2cc49fd87b054ca2cff2acbba0e0524e9053c8f/c=29-0-464-327&r=x513&c=680x510/local/-/media/Phoenix/None/2014/10/17/635491415661570024-garfi8.PNG")
                .WithColor(Color.Red)
                .Build();
	
            await message.Channel.SendMessageAsync(embed: embed);
        }

        await DSSubmissions.DSSubmissionAsync(message, _client);
        
    }

    private async Task HandleButtonAsync(SocketMessageComponent component){
        if(component.Data.CustomId == "deny_submission"){
            return;
        } else if (component.Data.CustomId == "approve_submission"){
            return;
        }
    }
} 




