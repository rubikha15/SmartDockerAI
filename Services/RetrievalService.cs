using System.Text.RegularExpressions;
using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class RetrievalService
{
    private readonly DocumentStore _store;

    private static readonly HashSet<string> StopWords = new()
    {
        "what", "which", "where", "when", "who",
        "how", "why", "the", "this", "that",
        "are", "was", "were", "is", "it",
        "in", "on", "of", "to", "for",
        "and", "a", "an", "does", "did",
        "give", "me", "tell", "about",
        "please", "have", "has", "she", "he",
        "document", "pdf", "resume"
    };

    public RetrievalService(DocumentStore store)
    {
        _store = store;
    }

    public static HashSet<string> Tokenize(string text)
    {
        text = text.ToLowerInvariant()
            .Replace("c#", "csharp")
            .Replace(".net", "dotnet");

        return Regex.Matches(text, @"[\p{L}\p{N}]+")
            .Select(m => m.Value)
            .Where(w => w.Length > 1 && !StopWords.Contains(w))
            .ToHashSet();
    }

    public List<DocumentChunk> Search(string question)
    {
        var chunks = _store.GetAll();
        var queryWords = Tokenize(question);

        if (queryWords.Count == 0)
            return new List<DocumentChunk>();

        return chunks
            .Select(chunk =>
            {
                var words = Tokenize(chunk.Content);

                double score = queryWords.Count(
                    word => words.Contains(word));

                return new
                {
                    Chunk = chunk,
                    Score = score
                };
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(3)
            .Select(x => x.Chunk)
            .ToList();
    }
}