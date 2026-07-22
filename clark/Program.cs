using Discord;
using Discord.WebSocket;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.IO;

namespace BackroomsBot
{
    class Program
    {
        private DiscordSocketClient _client;
        private SessionManager _sessionManager = new SessionManager();

        static void Main(string[] args) => new Program().MainASYNC().GetAwaiter().GetResult();

        public async Task MainASYNC()
        {
            var config = new DiscordSocketConfig { GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent };
            _client = new DiscordSocketClient(config);

            _client.Log += Log;
            _client.Ready += ReadyASYNC;

            _client.SlashCommandExecuted += SlashCommandHandler;
            _client.ButtonExecuted += ButtonHandler;

            string token = File.ReadAllText("token.txt");

            await _client.LoginAsync(TokenType.Bot, token);
            await _client.StartAsync();

            await Task.Delay(-1);
        }

        private Task Log(LogMessage msg)
        {
            Console.WriteLine(msg.ToString());
            return Task.CompletedTask;
        }

        private async Task ReadyASYNC()
        {
            Console.WriteLine("Bot Online");

            ulong serverId = 1511472352007946522ul;
            var guild = _client.GetGuild(serverId);

            if(guild != null)
            {
                var pingCommand = new SlashCommandBuilder()
                    .WithName("ping")
                    .WithDescription("Ping the ASYNC Database.");

                var exploreCommand = new SlashCommandBuilder()
                    .WithName("explore")
                    .WithDescription("Step into the Complex.");

                await guild.CreateApplicationCommandAsync(pingCommand.Build());
                await guild.CreateApplicationCommandAsync(exploreCommand.Build());

                Console.WriteLine("Slash command registered");
            }
        }

        private async Task SlashCommandHandler(SocketSlashCommand command)
        {
            var name = command.Data.Name;
            if (name == "ping")
            {
                await command.RespondAsync("Signal Aquired. Connection: OK");
            }

            else if (name == "explore")
            {
                var buttonBuilder = new ComponentBuilder()
                    .WithButton("Enter The Threshold", "btn_enter", ButtonStyle.Danger);

                await command.RespondAsync(
                    "The Threshold hums with energy. " +
                    "The massive steel doors groan as they scrape across the ground. " +
                    "The room seems to distort around you, as the doors fully open, revealing the Complex. Are you ready to begin?",
                    components: buttonBuilder.Build()
                    );
            }
        }

        private async Task ButtonHandler(SocketMessageComponent component)
        {
            if(component.Data.CustomId == "btn_enter")
            {
                var player = _sessionManager.StartNewSession(component.User.Id);

                await component.RespondAsync(
                    $"You step through the massive steel doors.\nAnother loud scraping sound is heard as they shut behind you, " +
                    $"severing you from the world. Except for your connection to ASYNC, you are completely alone.\n\n" +
                    $"**Hazmat Integrity:** {player.hazmatIntegrity}%\n" +
                    $"**Depth:** {player.depth}"
                    );
            }
        }    
    }
}