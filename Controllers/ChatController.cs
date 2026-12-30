using Microsoft.AspNetCore.Mvc;
using SmartDocAI.Api.Models;
using SmartDocAI.Api.Services;
using System.Text.RegularExpressions;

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

    [HttpPost("ask")]
    public IActionResult Ask([FromBody] ChatRequest? request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new
            {
                Message = "Please enter a valid question."
            });
        }

        string question = request.Question.Trim();

        // Greetings
        if (Regex.IsMatch(
            question,
            @"^(hi|hello|hey)[!.]?$",
            RegexOptions.IgnoreCase))
        {
            return Ok(new ChatResponse
            {
                Answer = "Hello! Ask me questions about your uploaded PDF."
            });
        }

        var allChunks = _store.GetAll();

        if (allChunks.Count == 0)
        {
            return Ok(new ChatResponse
            {
                Answer = "Please upload a PDF first."
            });
        }

        bool isSummary = Regex.IsMatch(
            question,
            @"\b(summarize|summarise|summary|sumarize|overview)\b",
            RegexOptions.IgnoreCase);

        bool isYesNo = Regex.IsMatch(
            question,
            @"^(does|do|did|is|are|was|were|has|have|had|can|could)\b",
            RegexOptions.IgnoreCase);

        var chunks = (isSummary || isYesNo)
            ? allChunks
            : _retrievalService.Search(question);

        if (chunks.Count == 0)
        {
            return Ok(new ChatResponse
            {
                Answer = "I couldn't find relevant information in the document."
            });
        }

        string answer = _answerService.GenerateAnswer(
            question,
            chunks);

        return Ok(new ChatResponse
        {
            Answer = answer,
            Sources = chunks
        });
    }
}