using Discord;
using System.Threading.Tasks;
using Discord.Interactions;
using System;

public class Unmute : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("unmute", "Unmute the user.")]
    public async Task UnmuteAsync(
        [Summary("user", "User to unmute")] IUser user,
        [Summary("reason", "Reason for unmute")] string reason
    )
    {
        if(user is IGuildUser guildUser){
            if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.ModerateMembers){
                try{
                    var embed = new EmbedBuilder()
                        .WithTitle("Unmute")
                        .WithDescription($"{user.Mention} was unmuted by {Context.User.Mention}")
                        .AddField("Reason", reason)
                        .Build();
                    var nullTime = new TimeSpan(0,0,1);
                    await guildUser.SetTimeOutAsync(nullTime);
                    await RespondAsync(embed: embed);
                    return;
                }
                catch (Exception ex){
                    Console.WriteLine($"ERROR: {nameof(UnmuteAsync)}:\n{ex}");
                    await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            } else {
                await RespondAsync("You do not have the following permission: Moderate Members", ephemeral: true);
                return;
            }
        } else {
            await RespondAsync("The user is not part of this guild.", ephemeral: true);
            return;
        }
    }
}