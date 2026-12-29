using System.Text.RegularExpressions;
using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class RetrievalService
{
    private readonly DocumentStore _store;

    public RetrievalService(DocumentStore store)
    {
        _store = store;
    }

    private static HashSet<string> Tokenize(string text)
    {
        return Regex.Matches(
                text.ToLowerInvariant(),
                @"[\p{L}\p{N}]+")
            .Select(m => m.Value)
            .Where(w => w.Length > 2)
            .ToHashSet();
    }

    public List<DocumentChunk> Search(string question)
    {
        var chunks = _store.GetAll();

        if (chunks.Count == 0)
            return new List<DocumentChunk>();

        string q = question.ToLowerInvariant().Trim();

        // General document questions
        if (q.Contains("contain") ||
            q.Contains("summar") ||
            q.Contains("sumar") ||
            q.Contains("about") ||
            q.Contains("overview") ||
            q.Contains("describe"))
        {
            return chunks
                .OrderBy(c => c.PageNumber)
                .ToList();
        }

        // Handle skills-related questions
        if (q.Contains("skill"))
        {
            var skillChunks = chunks
                .Where(c =>
                    c.Content.Contains(
                        "skill",
                        StringComparison.OrdinalIgnoreCase) ||
                    c.Content.Contains(
                        "technologies",
                        StringComparison.OrdinalIgnoreCase) ||
                    c.Content.Contains(
                        "technical",
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (skillChunks.Count > 0)
                return skillChunks;
        }

        // Keyword matching
        var questionWords = Tokenize(question);

        var results = chunks
            .Select(chunk => new
            {
                Chunk = chunk,
                Score = Tokenize(chunk.Content)
                    .Count(w => questionWords.Contains(w))
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(3)
            .Select(x => x.Chunk)
            .ToList();

        return results;
    }
}