using Discord;
using System.Threading.Tasks;
using Discord.Interactions;

public class Remrole : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("remrole", "Remove a role from a user.")]
    public async Task RemroleAsync(
        [Summary("user", "User to give the role to.")] IUser user,
        [Summary("role", "Name of the role to give")] string roleName
    )
    {
        var exec = Context.User as IGuildUser;
        var role = Context.Guild.Roles.FirstOrDefault(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        if(role.Position >= exec.Hierarchy)
        {
            await RespondAsync("You can not remove that role.", ephemeral: true);
            return;
        }
        if(Context.User is IGuildUser guildCUser && guildCUser.GuildPermissions.ManageRoles)
        {
            if(user is IGuildUser guildUser && guildUser.RoleIds.Contains(role.Id))
            {
                try
                {
                    await guildUser.RemoveRoleAsync(role);
                    await RespondAsync($"{user.Mention} now does not has the {role.Mention} role");
                    return;
                } catch (Exception ex)
                {
                    Console.WriteLine($"ERROR: {nameof(RemroleAsync)}:\n{ex}");
                    await RespondAsync("Something went wrong, please check your input again.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            }else
            {
                await RespondAsync($"{user.Mention} does not has the {role.Mention} role.", ephemeral: true);
                return;
            }
        } else
        {
            await RespondAsync("You do not have the following permission: Manage Roles", ephemeral: true);
            return;
        }
    }
}