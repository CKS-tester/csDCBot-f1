using Discord.Interactions;
using System.Threading.Tasks;
using Discord;

public class GetPinged : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("getpinged", "Pings someone while saying Get Pinged (sent by: @you)")]
    public async Task GetPingedAsync(
        [Summary("user", "User to ping.")] IUser user
    )
    {
        await RespondAsync($"{user.Mention} you were summoned by {Context.User.Mention}");
    }
}
