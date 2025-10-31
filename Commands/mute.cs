using Discord;
using Discord.Interactions;
using System.Threading.Tasks;
using System;

public class Mute : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("mute", "Mute someone for the specified time.")]
    public async Task MuteAsync(
        [Summary("user", "User to mute")] IUser user,
        [Summary("time", "Time of the mute in minutes")] int minutes = 15,
        [Summary("reason", "Provide the reason")] string reason = "NA"
    )
    {
        if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.ModerateMembers){
            if (user is IGuildUser guildUser){
                try{
                    var time = new TimeSpan(0, minutes, 0);
                    var embed = new EmbedBuilder()
                        .WithTitle("Mute")
                        .WithDescription($"{user.Mention} was muted for {minutes} minutes by {Context.User.Mention}")
                        .AddField("Reason", reason)
                        .Build();
                    await guildUser.SetTimeOutAsync(time);
                    await RespondAsync(embed: embed);
                    return;
                }
                catch (Exception ex){
                    Console.WriteLine($"ERROR: {nameof(MuteAsync)}:\n{ex}");
                    await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            } else {
                await RespondAsync("The user is not part of this guild.", ephemeral: true);
                return;
            }
        } else {
            await RespondAsync("You do not have the following permission: Moderate Members", ephemeral: true);
            return;
        }
    }
}