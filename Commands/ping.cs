using Discord.Interactions;
using System.Threading.Tasks;

public class PingCommand : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("ping", "Replies with pong")]
    public async Task PingAsync()
    {
        try{
            await RespondAsync("Pong!");
        }
        catch (Exception ex){
            Console.WriteLine($"ERROR: {nameof(PingAsync)}:\n{ex}");
            await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
            return;
        }
    }
}
