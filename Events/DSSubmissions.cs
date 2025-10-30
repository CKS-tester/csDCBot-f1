using Discord;
using Discord.WebSocket;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Events{
    public static class DSSubmissions{
        public static async Task DSSubmissionAsync(SocketMessage message, DiscordSocketClient client)
        {
            ulong dsChannelId = 1433415380600094750;
            if (message.Channel.Id != dsChannelId){
                return;
            }

            var lines = message.Content.Split('\n', StringSplitOptions.None);

            if (lines.Length != 9 || !lines[0].StartsWith("Username: ", StringComparison.OrdinalIgnoreCase) || !lines[1].StartsWith("Duty: ", StringComparison.OrdinalIgnoreCase) || !Regex.IsMatch(lines[2], @"^https?:\/\/\S+$") || !string.IsNullOrWhiteSpace(lines[3]) || !lines[4].StartsWith("Time Started: ", StringComparison.OrdinalIgnoreCase) || !lines[5].StartsWith("Tablist Started: ", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(lines[6]) || !lines[7].StartsWith("Time Ended: ", StringComparison.OrdinalIgnoreCase) || !lines[8].StartsWith("Tablist Ended: ", StringComparison.OrdinalIgnoreCase)){
                var embed1 = new EmbedBuilder()
                    .WithTitle("Failed Submission")
                    .WithDescription("Follow the format please!")
                    .WithColor(Color.Red)
                    .Build();

                await message.AddReactionAsync(new Emoji("❌"));
                await message.Channel.SendMessageAsync(embed: embed1);
            } else {
                var embed2 = new EmbedBuilder()
                    .WithTitle("Succesfull Submission")
                    .WithDescription("You will be notified when an officer graded you duty states.")
                    .WithColor(new Color(255, 255, 0))
                    .Build();

                ulong gradeChannelId = 1433518223843917996;
                var gradeChannel = client.GetChannel(gradeChannelId) as IMessageChannel;

                var summaryEmbed = new EmbedBuilder()
                    .WithTitle("New Submission")
                    .AddField("Username", $"{message.Author.Username}")
                    .AddField("Start Time", lines[4].Replace("Time Started: ", ""))
                    .AddField("End Time", lines[7].Replace("Time Ended: ", ""))
                    .AddField("Links", $"{lines[2]}\n{lines[5]}\n{lines[8]}")
                    .WithFooter($"{message.Author.Id} | {message.Channel.Id} | {message.Id}")
                    .WithColor(new Color(255, 255, 0))
                    .Build();

                var reactions = new ComponentBuilder()
                    .WithButton("Deny ❌", "deny_button", ButtonStyle.Danger)
                    .WithButton("Approve ✅", "approve_button", ButtonStyle.Success)
                    .Build();

                var summary = await gradeChannel.SendMessageAsync(embed: summaryEmbed, components: reactions);
                await message.AddReactionAsync(new Emoji("⚙️"));
                await message.Channel.SendMessageAsync(embed: embed2);
            }
        }
    }
}
