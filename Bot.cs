using Microsoft.Extensions.DependencyInjection;
using Discord;
using Discord.WebSocket;
using Discord.Interactions;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

public class Bot
{
    private DiscordSocketClient _client = null!;
    private InteractionService _commands = null!;
    private IServiceProvider _services = null!;
    private Config _config = null!;

    public async Task RunAsync()
    {
        _config = Config.Load();


        //gateways
		_client = new DiscordSocketClient(new DiscordSocketConfig
		{
    		GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent,
    		LogLevel = LogSeverity.Info
		});

        _client.Log += LogAsync;

        
        _commands = new InteractionService(_client.Rest);

        _services = new ServiceCollection()
            .AddSingleton(_client)
            .AddSingleton(_commands)
            .BuildServiceProvider();

//interactions
_client.InteractionCreated += async (interaction) =>
{
    try
    {
        var ctx = new SocketInteractionContext(_client, interaction);
        await _commands.ExecuteCommandAsync(ctx, _services);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Interaction Error] {ex}");
    }
};

        
        _client.Ready += ReadyAsync;
        
        await _client.LoginAsync(TokenType.Bot, _config.Token); //login
        
        await _client.StartAsync();

        //add commands
        await _commands.AddModulesAsync(System.Reflection.Assembly.GetEntryAssembly(), _services);

        new MessageHandler(_client, _config); //message dsiturbor connection for event based stuff

        await Task.Delay(-1); //run till stopped
    }

    private Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log);
        return Task.CompletedTask;
    }

    private async Task ReadyAsync()
    {
        ulong guildId = _config.GuildId;
        var guild = _client.GetGuild(guildId);
        await _commands.RegisterCommandsToGuildAsync(guild.Id); //register commands to guild, avoid wait time

        Console.WriteLine($"{_client.CurrentUser} is connected and commands are registered!");
        Console.WriteLine($"---==={_client.CurrentUser}===---\nC# Discord bot made by CodingKnowingSome\n2025 OCtober, and going on.\nPlease  report bugs to me.\nHave a good time using the bot!\n---==={_client.CurrentUser}===---");
    }
}
