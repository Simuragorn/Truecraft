namespace Truecraft.Models;

public class AppConfig
{
    public string BaseContext { get; set; } = "";
    public List<MenuItem> MenuItems { get; set; } = [];
    public List<string> ApiKeys { get; set; } = [];
    public string Model { get; set; } = "gemini-flash-latest";
}

public class MenuItem
{
    public string Name { get; set; } = "";
    public string Context { get; set; } = "";
}
