using System.Text;
using Truecraft.Models;
using Truecraft.Services;

namespace Truecraft;

internal class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        if (OperatingSystem.IsWindows())
            Console.BufferHeight = short.MaxValue - 1;

        var consoleService = new ConsoleService();
        consoleService.SetFontSize(16);

        var configService = new ConfigService();
        var config = await configService.LoadAsync();
        if (config is null || config.MenuItems.Count == 0)
        {
            Console.WriteLine("Ошибка загрузки конфигурации!");
            return;
        }

        using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        var geminiService = new GeminiService(httpClient);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║     Вам нужны знания об?            ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            for (int i = 0; i < config.MenuItems.Count; i++)
                Console.WriteLine($"  {i + 1}. {config.MenuItems[i].Name}");

            Console.WriteLine($"  0. Выход");
            Console.WriteLine();
            Console.Write("Выберите пункт: ");

            var input = Console.ReadLine()?.Trim();
            if (!int.TryParse(input, out var choice) || choice < 0 || choice > config.MenuItems.Count)
            {
                Console.WriteLine("Неверный выбор.");
                Thread.Sleep(1000);
                continue;
            }

            if (choice == 0)
                break;

            var menuItem = config.MenuItems[choice - 1];

            Console.WriteLine();
            Console.WriteLine($"── {menuItem.Name} ──");
            Console.Write("Введите запрос: ");
            var userQuery = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(userQuery))
                continue;

            var systemPrompt = $"{config.BaseContext}\n{menuItem.Context}";
            var chatHistory = new List<GeminiContent>
            {
                new()
                {
                    Role = "user",
                    Parts = [new GeminiPart { Text = $"{systemPrompt}\n\n{userQuery}" }]
                }
            };

            await SendAndDisplay(geminiService, consoleService, config, chatHistory);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("(Введите вопрос для продолжения или пустую строку для возврата в меню)");
                Console.Write("> ");
                var followUp = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(followUp))
                    break;

                chatHistory.Add(new GeminiContent
                {
                    Role = "user",
                    Parts = [new GeminiPart { Text = followUp }]
                });

                await SendAndDisplay(geminiService, consoleService, config, chatHistory);
            }
        }

        Console.WriteLine("До встречи!");
    }

    static async Task SendAndDisplay(GeminiService geminiService, ConsoleService consoleService, AppConfig config, List<GeminiContent> chatHistory)
    {
        Console.WriteLine();
        Console.Write("Думаю...");

        var apiKey = config.ApiKeys[Random.Shared.Next(config.ApiKeys.Count)];

        try
        {
            var text = await geminiService.SendAsync(config.Model, apiKey, chatHistory);

            consoleService.ClearLine();
            Console.WriteLine(text);

            chatHistory.Add(new GeminiContent
            {
                Role = "model",
                Parts = [new GeminiPart { Text = text ?? "" }]
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}
