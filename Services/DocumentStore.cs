using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class DocumentStore
{
    private readonly List<DocumentChunk> _chunks = new();
    private readonly object _lock = new();

    private int _nextId = 1;

    public void AddChunks(List<DocumentChunk> chunks)
    {
        lock (_lock)
        {
            // Replace the previously uploaded PDF
            _chunks.Clear();
            _nextId = 1;

            foreach (var chunk in chunks)
            {
                chunk.Id = _nextId++;
                _chunks.Add(chunk);
            }
        }
    }

    public List<DocumentChunk> GetAll()
    {
        lock (_lock)
        {
            return _chunks.Select(c => new DocumentChunk
            {
                Id = c.Id,
                DocumentName = c.DocumentName,
                PageNumber = c.PageNumber,
                Content = c.Content
            }).ToList();
        }
    }
}