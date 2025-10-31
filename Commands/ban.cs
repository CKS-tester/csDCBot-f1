using Discord;
using Discord.Interactions;
using System.Threading.Tasks;
using System;

public class Ban : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("ban", "Ban a member")]
    public async Task BanAsync(
        [Summary("user", "User to ban.")] IUser user,
        [Summary("reason", "Reason of the ban.")] string reason = "NA",
        [Summary("prune_days", "Number of prune days(0-7)")] int pdays = 1
    )
    {
        if(user is IGuildUser guildUser){
            if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.BanMembers){    
                try{
                    var embed = new EmbedBuilder()
                        .WithTitle("Ban")
                        .WithDescription($"{user.Mention} was banned by {Context.User.Mention}.")
                        .AddField("Reason", reason)
                        .Build();
                    await guildUser.Guild.AddBanAsync(user, pdays, reason);
                    await RespondAsync(embed: embed);
                    return;
                } catch (Exception ex){
                    Console.WriteLine($"ERROR: {nameof(BanAsync)}:\n{ex}");
                    await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            } else {
                await RespondAsync("You do not have the following permission: Ban members", ephemeral: true);
                return;
            }
        } else {
            await RespondAsync("User is not in this guild.", ephemeral: true);
            return;
        }
    }
}