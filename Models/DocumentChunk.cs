namespace SmartDocAI.Api.Models;

public class DocumentChunk
{
    public int Id { get; set; }

    public string DocumentName { get; set; } = "";

    public int PageNumber { get; set; }

    public string Content { get; set; } = "";
}