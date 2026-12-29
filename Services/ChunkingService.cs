using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class ChunkingService
{
    public List<DocumentChunk> CreateChunks(
        string documentName,
        int pageNumber,
        string text)
    {
        var chunks = new List<DocumentChunk>();

        var words = text.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        const int chunkSize = 150;
        const int overlap = 30;

        for (int i = 0; i < words.Length; i += chunkSize - overlap)
        {
            var chunkWords = words
                .Skip(i)
                .Take(chunkSize)
                .ToArray();

            if (chunkWords.Length == 0)
                break;

            chunks.Add(new DocumentChunk
            {
                DocumentName = documentName,
                PageNumber = pageNumber,
                Content = string.Join(" ", chunkWords)
            });

            if (i + chunkSize >= words.Length)
                break;
        }

        return chunks;
    }
}