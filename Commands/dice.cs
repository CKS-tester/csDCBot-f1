using Discord;
using Discord.Interactions;
using System.Threading.Tasks;

public class Dice : InteractionModuleBase<SocketInteractionContext>
{
    [SlashCommand("dice", "Roll a dice")]
    public async Task DiceAsync(
        [Summary("max", "maximum amount")] int max = 6
    )
    {
        if(Context.User is IGuildUser)
        {
            if (0 <= max)
            {
                try
                {
                    var rnd = new Random();
                    var rand = rnd.Next(0, max + 1);
                    await RespondAsync($"{Context.User.Mention}, you got: {rand}");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR: {nameof(DiceAsync)}:\n{ex}");
                    await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                    return;
                }
            } else
            {
                await RespondAsync("Invalid number, choose an integer over 0.", ephemeral: true);
                return;
            }
        } else
        {
            await RespondAsync("Somehow, you are not a guild user.", ephemeral: true);
            return;
        }
    }
}