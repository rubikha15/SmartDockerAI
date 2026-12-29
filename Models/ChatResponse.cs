namespace SmartDocAI.Api.Models;

public class ChatResponse
{
    public string Answer { get; set; } = "";

    public List<DocumentChunk> Sources { get; set; } = new();
}