using Microsoft.ML.OnnxRuntime;

namespace SmartDocAI.Api.Services;

public class EmbeddingService : IDisposable
{
    private readonly InferenceSession? _session;

    public bool IsModelLoaded => _session != null;

    public EmbeddingService(IWebHostEnvironment environment)
    {
        string modelPath = Path.Combine(
            environment.ContentRootPath,
            "AIModels",
            "embedding-model.onnx");

        if (File.Exists(modelPath))
        {
            _session = new InferenceSession(modelPath);
        }
    }

    public float[] GenerateEmbedding(string text)
    {
        if (_session == null)
        {
            throw new InvalidOperationException(
                "Embedding model is not configured. " +
                "Add a compatible ONNX model and tokenizer.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException(
                "Text cannot be empty.",
                nameof(text));
        }

        // TODO:
        // 1. Tokenize text using the model's tokenizer.
        // 2. Construct input_ids and attention_mask tensors.
        // 3. Run the ONNX model.
        // 4. Apply the model's required pooling.
        // 5. Normalize and return the embedding vector.

        throw new NotImplementedException(
            "Model-specific tokenization and inference " +
            "must be implemented before generating embeddings.");
    }

    public void Dispose()
    {
        _session?.Dispose();
    }
}