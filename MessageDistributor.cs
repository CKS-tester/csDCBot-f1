using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Events;


public class MessageHandler
{
    private readonly DiscordSocketClient _client;
    private readonly Config _config;

    public MessageHandler(DiscordSocketClient client, Config config) //have _client
    {
        _client = client;
        _config = config;
        _client.MessageReceived += HandleMessageAsync;
    }

    private async Task HandleMessageAsync(SocketMessage message)
    {
        if (message.Author.IsBot) return; //ignore bots

        if(message.Channel.Id == _config.DSSubmit){
            await DSSubmissions.DSSubmissionAsync(message, _client, _config);
            return;
        } else if (message.Channel.Id != _config.DSSubmit && message.Channel.Id != _config.GradeChannel){
            await Gravity.EERibAsync(message);
            await Furious.FuriosAsync(message);
            await Quote.WorkedAsync(message);
            return;
        } else {
            return;
        }
    }
} 




