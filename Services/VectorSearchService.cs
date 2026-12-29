using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class VectorSearchService
{
    private readonly List<VectorDocument> _documents = new();

    private readonly object _lock = new();

    public void AddDocument(
        DocumentChunk chunk,
        float[] embedding)
    {
        if (embedding == null || embedding.Length == 0)
        {
            throw new ArgumentException(
                "Embedding cannot be empty.");
        }

        if (embedding.Any(x => !float.IsFinite(x)))
        {
            throw new ArgumentException(
                "Embedding contains invalid values.");
        }

        lock (_lock)
        {
            if (_documents.Count > 0 &&
                _documents[0].Embedding.Length != embedding.Length)
            {
                throw new ArgumentException(
                    "Embedding dimensions must match.");
            }

            _documents.Add(new VectorDocument
            {
                Chunk = chunk,
                Embedding = (float[])embedding.Clone()
            });
        }
    }

    public List<DocumentChunk> Search(
        float[] queryEmbedding,
        int topK = 3)
    {
        if (queryEmbedding == null ||
            queryEmbedding.Length == 0 ||
            queryEmbedding.Any(x => !float.IsFinite(x)))
        {
            throw new ArgumentException(
                "Query embedding is invalid.");
        }

        if (topK <= 0)
            return new List<DocumentChunk>();

        lock (_lock)
        {
            return _documents
                .Where(d =>
                    d.Embedding.Length == queryEmbedding.Length)
                .Select(d => new
                {
                    d.Chunk,
                    Score = CosineSimilarity(
                        queryEmbedding,
                        d.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToList();
        }
    }

    private static double CosineSimilarity(
        float[] a,
        float[] b)
    {
        double dot = 0;
        double normA = 0;
        double normB = 0;

        for (int i = 0; i < a.Length; i++)
        {
            dot += (double)a[i] * b[i];
            normA += (double)a[i] * a[i];
            normB += (double)b[i] * b[i];
        }

        if (normA == 0 || normB == 0)
            return 0;

        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }

    private sealed class VectorDocument
    {
        public DocumentChunk Chunk { get; set; } = new();

        public float[] Embedding { get; set; } =
            Array.Empty<float>();
    }
}