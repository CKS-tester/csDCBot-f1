using Discord;
using Discord.Interactions;
using System.Threading.Tasks;

public class Unban : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("unban", "Unban a previously banned member")]
    public async Task UnbanAsync(
        [Summary("userid", "User ID of the banned user.")] string userIdstring,
        [Summary("reason", "Reason for the unban")] string reason = "Succesfull appeal"
    )
    {
            if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.BanMembers){
                if(!ulong.TryParse(userIdstring, out var userId)){
                    await RespondAsync("Invalid user id.");
                    return;
                }
                try{
                    var embed = new EmbedBuilder()
                        .WithTitle("Unban")
                        .WithDescription($"<@{userId}> was unbanned by {Context.User.Mention}")
                        .AddField("Reason", reason)
                        .Build();
                    await Context.Guild.RemoveBanAsync(userId);
                    await RespondAsync(embed: embed);
                    return;
                }
                catch(Exception ex){
                    Console.WriteLine($"ERROR: {nameof(UnbanAsync)}:\n{ex}");
                    await RespondAsync("Possibly wrong user id, check that again.\n[There was an error, please try again later.]\n[If the error persist, report it on GitHub.]", ephemeral: true);
                    return;
                }
            } else {
                await RespondAsync("You do not have the following permission: Ban Members", ephemeral: true);
                return;
            }
    }
}