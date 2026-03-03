using System.Text.Json;
using Truecraft.Models;

namespace Truecraft.Services;

public class ConfigService
{
    public async Task<AppConfig?> LoadAsync()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "config.json");
        if (!File.Exists(configPath))
            return null;

        var json = await File.ReadAllTextAsync(configPath);
        return JsonSerializer.Deserialize<AppConfig>(json);
    }
}
