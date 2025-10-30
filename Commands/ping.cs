using Discord.Interactions;
using System.Threading.Tasks;

public class PingCommand : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("ping", "Replies with pong")]
    public async Task PingAsync()
    {
        await RespondAsync("Pong!");
    }
}
