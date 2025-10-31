using Discord;
using Discord.WebSocket;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Events{
    public static class DSSubmissions{
        public static async Task DSSubmissionAsync(SocketMessage message, DiscordSocketClient client, Config config)
        {

            var lines = message.Content.Split('\n', StringSplitOptions.None); //split the input string to the lines

            if (lines.Length != 9 || !lines[0].StartsWith("Username: ", StringComparison.OrdinalIgnoreCase) || !lines[1].StartsWith("Duty: ", StringComparison.OrdinalIgnoreCase) || !Regex.IsMatch(lines[2], @"^https?:\/\/\S+$") || !string.IsNullOrWhiteSpace(lines[3]) || !lines[4].StartsWith("Time Started: ", StringComparison.OrdinalIgnoreCase) || !lines[5].StartsWith("Tablist Started: ", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(lines[6]) || !lines[7].StartsWith("Time Ended: ", StringComparison.OrdinalIgnoreCase) || !lines[8].StartsWith("Tablist Ended: ", StringComparison.OrdinalIgnoreCase)){ //badly done, but checks if the lines follow the format (could be done line by line, better error message, to-do...)
                /*var embed1 = new EmbedBuilder()
                    .WithTitle("Failed Submission")
                    .WithDescription("Follow the format please!")
                    .WithColor(Color.Red)
                    .Build();
                var reference1 = new MessageReference(message.Id);
                await message.AddReactionAsync(new Emoji("❌"));
                await message.Channel.SendMessageAsync(embed: embed1, messageReference: reference1);*/
                if(lines.Length != 9){
                    var embed404=new EmbedBuilder()
                        .WithTitle("Failed Submission")
                        .WithDescription("Missing or extra line(s), please check out the duty state format")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1=new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed404, messageReference: reference1);
                    return;
                }
                if(!lines[0].StartsWith("Username: ", StringComparison.OrdinalIgnoreCase)){
                    var embed0 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 1, format: \"Username: Coded_jkl\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed0, messageReference: reference1);
                    return;
                }
                if(!lines[1].StartsWith("Duty: ", StringComparison.OrdinalIgnoreCase)){
                    var embed1 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 2, format: \"Duty: Guarding the Border\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed1, messageReference: reference1);
                    return;
                }
                if(!Regex.IsMatch(lines[2], @"^https?:\/\/\S+$")){
                    var embed2 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 3, format: \"{Link to the duty post picture}\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed2, messageReference: reference1);
                    return;
                }
                if(!string.IsNullOrWhiteSpace(lines[3])){
                    var embed3 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 4, format: \"[Blank line]\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed3, messageReference: reference1);
                    return;
                }
                if(!lines[4].StartsWith("Time started: ", StringComparison.OrdinalIgnoreCase)){
                    var embed4 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 5, format: \"Time started: 10:00 GMT+1\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed4, messageReference: reference1);
                    return;
                }
                if(!lines[5].StartsWith("Tablist started: ", StringComparison.OrdinalIgnoreCase)){
                    var embed5 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 6, format: \"Tablist started: {link to the tablist started}\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed5, messageReference: reference1);
                    return;
                }
                if(!string.IsNullOrWhiteSpace(lines[6])){
                    var embed6 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 7, format: \"[Blank line]\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed6, messageReference: reference1);
                    return;
                }
                if(!lines[7].StartsWith("Time ended: ", StringComparison.OrdinalIgnoreCase)){
                    var embed7 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 8, format: \"Time ended: 10:30 GMT+1\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed7, messageReference: reference1);
                    return;
                }
                if(!lines[8].StartsWith("Tablist ended: ", StringComparison.OrdinalIgnoreCase)){
                    var embed8 = new EmbedBuilder()
                        .WithTitle("Failed submission")
                        .WithDescription("Line 9, format: \"Tablist started: {link to the tablist started}\"")
                        .WithColor(Color.Red)
                        .Build();
                    var reference1 = new MessageReference(message.Id);
                    await message.AddReactionAsync(new Emoji("❌"));
                    await message.Channel.SendMessageAsync(embed: embed8, messageReference: reference1);
                    return;
                }
            } else {
                var embed2 = new EmbedBuilder()
                    .WithTitle("Succesfull Submission")
                    .WithDescription("You will be notified when an officer graded you duty states.")
                    .WithColor(new Color(255, 255, 0))
                    .Build();

                ulong gradeChannelId = config.GradeChannel;
                var gradeChannel = client.GetChannel(gradeChannelId) as IMessageChannel; //channel to send summary

                var summaryEmbed = new EmbedBuilder()
                    .WithTitle("New Submission")
                    .AddField("Username", $"{message.Author.Username}")
                    .AddField("Start Time", lines[4].Replace("Time Started: ", ""))
                    .AddField("End Time", lines[7].Replace("Time Ended: ", ""))
                    .AddField("Links", $"{lines[2]}\n{lines[5]}\n{lines[8]}")
                    .WithFooter($"{message.Author.Id} | {message.Channel.Id} | {message.Id}")
                    .WithColor(new Color(255, 255, 0))
                    .Build();

                var reactions = new ComponentBuilder() //create the buttons
                    .WithButton("Deny ❌", "deny_button", ButtonStyle.Danger)
                    .WithButton("Approve ✅", "approve_button", ButtonStyle.Success)
                    .Build();

                var reference2 = new MessageReference(message.Id);
        
                var summary = await gradeChannel.SendMessageAsync(embed: summaryEmbed, components: reactions); //send summary and components
                await message.AddReactionAsync(new Emoji("⚙️")); //react gear
                await message.Channel.SendMessageAsync(embed: embed2, messageReference: reference2); //send waiting embed
            }
        }
    }
}
