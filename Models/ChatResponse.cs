namespace ApiIA.Models;

public class ChatResponse
{
    public string Reply { get; set; } = string.Empty;

    public int PromptTokens { get; set; }

    public int ResponseTokens { get; set; }

    public int TotalTokens { get; set; }
}