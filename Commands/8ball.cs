using Discord;
using Discord.Interactions;
using System.Threading.Tasks;

public class Ball : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("8ball", "Get a random response.")]
    public async Task BallAsync(
        [Summary("statement", "What should the ball decide?")] string statement
    )
    {
        if(Context.User is IGuildUser)
        {
            try
            {
                string[] responses = {    "It is certain.",
                    "It is decidedly so.",
                    "Without a doubt.",
                    "Yes – definitely.",
                    "You may rely on it.",
                    "As I see it, yes.",
                    "Most likely.",
                    "Outlook good.",
                    "Yes.",
                    "Signs point to yes.",
                    "Reply hazy, try again.",
                    "Ask again later.",
                    "Better not tell you now.",
                    "Cannot predict now.",
                    "Concentrate and ask again.",
                    "Don't count on it.",
                    "My reply is no.",
                    "My sources say no.",
                    "Outlook not so good.",
                    "Very doubtful."
                };
                var rnd = new Random();
                int random = rnd.Next(0, 20);
                await RespondAsync($"{Context.User.Mention}, my answer is:\n{responses[random]}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {nameof(BallAsync)}:\n{ex}");
                await RespondAsync("There was an error, please try again later.\nIf the error persist, report it on GitHub.", ephemeral: true);
                return;
            }
        } else
        {
            await RespondAsync("Somehow, you are not a member of the guild.", ephemeral: true);
            return;
        }
    }
}