using Microsoft.AspNetCore.Mvc;
using SmartDocAI.Api.Models;
using SmartDocAI.Api.Services;

namespace SmartDocAI.Api.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly RetrievalService _retrievalService;
    private readonly DocumentStore _store;
    private readonly AnswerService _answerService;

    public ChatController(
        RetrievalService retrievalService,
        DocumentStore store,
        AnswerService answerService)
    {
        _retrievalService = retrievalService;
        _store = store;
        _answerService = answerService;
    }

    // POST: api/chat/ask
    [HttpPost("ask")]
    public IActionResult Ask([FromBody] ChatRequest request)
    {
        // Step 1: Validate the question
        if (request == null ||
            string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                Message = "Please enter a valid question."
            });
        }

        string question = request.Question.Trim();
        string q = question.ToLowerInvariant();

        // Step 2: Handle greetings
        if (new[] { "hi", "hello", "hey" }.Contains(q))
        {
            return Ok(new ChatResponse
            {
                Answer = "Hello! 👋 I'm SmartDoc AI. Ask me questions about your uploaded PDF.",
                Sources = new List<DocumentChunk>()
            });
        }

        // Step 3: Check whether documents are uploaded
        var allChunks = _store.GetAll();

        if (allChunks.Count == 0)
        {
            return Ok(new ChatResponse
            {
                Answer = "No PDF documents found. Please upload a PDF first.",
                Sources = new List<DocumentChunk>()
            });
        }

        // Step 4: Identify structured questions
        bool structuredQuestion =
            q.Contains("skill") ||
            q.Contains("csharp") ||
            q.Contains("c#") ||
            q.Contains("hsc") ||
            q.Contains("summar") ||
            q.Contains("sumar") ||
            q.Contains("overview");

        // Step 5: Retrieve relevant document chunks
        List<DocumentChunk> chunks;

        if (structuredQuestion)
        {
            // Use all chunks for structured questions
            chunks = allChunks;
        }
        else
        {
            // Use keyword retrieval for other questions
            chunks = _retrievalService.Search(question);
        }

        // Step 6: Handle no matching content
        if (chunks.Count == 0)
        {
            return Ok(new ChatResponse
            {
                Answer = "I couldn't find relevant information in your PDF. Try asking about a specific topic.",
                Sources = new List<DocumentChunk>()
            });
        }

        // Step 7: Generate a meaningful answer
        string answer = _answerService.GenerateAnswer(
            question,
            chunks);

        // Step 8: Return response
        return Ok(new ChatResponse
        {
            Answer = answer,
            Sources = chunks
        });
    }
}