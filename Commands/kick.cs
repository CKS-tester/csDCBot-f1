using Discord;
using Discord.Interactions;
using System.Threading.Tasks;
using System;

public class Kick : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("kick", "Kick someone")]
    public async Task KickAsync(
        [Summary("user", "User to kick.")] IUser user,
        [Summary("reason", "Reason for kicking.")] string reason = "NA"
    )
    {
        if(user is IGuildUser guildUser){
            if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.KickMembers){
                try{    
                    var embed = new EmbedBuilder()
                        .WithTitle("Kick")
                        .WithDescription($"{user.Mention} was kicked by {Context.User.Mention}")
                        .AddField("Reason", reason)
                        .Build();
                    await guildUser.KickAsync(reason);
                    await RespondAsync(embed: embed);
                    return;
                } catch (Exception ex){
                    Console.WriteLine($"ERROR: {nameof(KickAsync)}:\n{ex}");
                    await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            } else {
                await RespondAsync("You do not have the following permission: Kick Members");
                return;
            } 
        } else {
            await RespondAsync("User is not in this guild.", ephemeral: true);
            return;
        }
    }
}
