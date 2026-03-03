namespace Truecraft.Models;

public class GeminiContent
{
    public string Role { get; set; } = "";
    public List<GeminiPart> Parts { get; set; } = [];
}

public class GeminiPart
{
    public string? Text { get; set; }
}
