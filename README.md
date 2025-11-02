#Basic Discord bot
A basic discord bot written in Microsoft C# using discord.NET and .NET runtime. Good for basic use, or a base for making your own bot.

##Features
- Easily costumizable for your needs with config.json
- Events based on message content
- Slash commands
- Moderation and fun on basic level
- Easy to add new events or commands

##Setup
1. Clone the repository
2. Open the solution in Visual Studio or VS Code
3. Restore dependencies with `dotnet restore`
4. Create a `config.json` file (see `config.example.json`)
5. Run with `dotnet run`

##Folder and file structure
/csDCBot -> bot.cs, program.cs, MessageDistributor.cs, config.json
~/Commands -> Slash command files, like ping.cs
~/Events -> Event files, like catgif.cs
~/Utilities -> Fetch the data from config.json

##Commands
- kick
- mute and unmute
- ban and unban
- 8ball
- coin
- dice
- ping
- getpinged
- role and remrole

##Events
- "Furios" -> Send furios gif
- "DSSubmission" -> if you leave it in, or give it a channel id, it will check if the messages follow a format
- "Noah" -> Sends Noah's legendary message

##License
_MIT_, see LICENSE