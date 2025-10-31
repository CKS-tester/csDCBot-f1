using Discord.Interactions;
using System.Threading.Tasks;
using Discord;

public class GetPinged : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("getpinged", "Pings someone while saying Get Pinged (sent by: @you)")]
    public async Task GetPingedAsync(
        [Summary("user", "User to ping.")] IUser user //who to ping
    )
    {
        try{
            await RespondAsync($"{user.Mention} you were summoned by {Context.User.Mention}"); //ping
        } 
        catch (Exception ex){
            Console.WriteLine($"ERROR: {nameof(GetPingedAsync)}:\n{ex}");
            await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
            return;
        }
    }
}
