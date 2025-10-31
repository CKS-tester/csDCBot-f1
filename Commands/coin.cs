using Discord;
using Discord.Interactions;
using System.Threading.Tasks;

public class Coinflip : InteractionModuleBase<SocketInteractionContext>{
    [SlashCommand("coinflip", "Flip a coin!")]
    public async Task CoinflipAsync(){
        try{
            var rand = new Random();
            string result = "";
            int random = rand.Next(0,2);
            if(random==0){
                result = "Heads";
            } else {
                result = "Tails";
            }
            await RespondAsync($"{Context.User.Mention} you got: {result}!");
            return;
        }
        catch(Exception ex){
            await RespondAsync("Sorry, smoething went wrong. Try again later!\nIf the issue persist, report it on the GitHub repo.");
            Console.WriteLine($"ERROR: {nameof(CoinflipAsync)}:\n{ex}");
        }
    }
}