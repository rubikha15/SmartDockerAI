using Microsoft.AspNetCore.Mvc;
using SmartDocAI.Api.Services;

namespace SmartDocAI.Api.Controllers;

[ApiController]
[Route("api/document")]
public class DocumentController : ControllerBase
{
    private readonly PdfService _pdfService;
    private readonly ChunkingService _chunkingService;
    private readonly DocumentStore _store;

    public DocumentController(
        PdfService pdfService,
        ChunkingService chunkingService,
        DocumentStore store)
    {
        _pdfService = pdfService;
        _chunkingService = chunkingService;
        _store = store;
    }

    // =====================================
    // 1. UPLOAD PDF
    // POST: api/document/upload
    // =====================================

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10_000_000)]
    public IActionResult Upload([FromForm] IFormFile file)
    {
        // Check whether file exists
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                Message = "Please select a PDF file."
            });
        }

        // Check file size
        if (file.Length > 10_000_000)
        {
            return BadRequest(new
            {
                Message = "Maximum file size is 10 MB."
            });
        }

        // Check file extension
        string extension = Path.GetExtension(file.FileName);

        if (!extension.Equals(
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                Message = "Only PDF files are supported."
            });
        }

        try
        {
            using var stream = file.OpenReadStream();

            // Extract text from PDF
            var pages = _pdfService.ExtractText(stream);

            if (pages.Count == 0)
            {
                return BadRequest(new
                {
                    Message = "No readable text found in PDF."
                });
            }

            // Convert extracted text into chunks
            var allChunks = pages
                .SelectMany(page =>
                    _chunkingService.CreateChunks(
                        Path.GetFileName(file.FileName),
                        page.Page,
                        page.Text))
                .ToList();

            if (allChunks.Count == 0)
            {
                return BadRequest(new
                {
                    Message = "Unable to create document chunks."
                });
            }

            // Store chunks
            _store.AddChunks(allChunks);

            return Ok(new
            {
                Message = "Document uploaded successfully.",
                FileName = file.FileName,
                Pages = pages.Count,
                Chunks = allChunks.Count
            });
        }
        catch (Exception)
        {
            return BadRequest(new
            {
                Message = "Unable to process PDF. Please upload a valid PDF."
            });
        }
    }

    // =====================================
    // 2. LIST UPLOADED DOCUMENTS
    // GET: api/document/list
    // =====================================

    [HttpGet("list")]
    public IActionResult ListDocuments()
    {
        var documents = _store.GetAll()
            .GroupBy(chunk => chunk.DocumentName)
            .Select(group => new
            {
                FileName = group.Key,
                ChunkCount = group.Count()
            })
            .ToList();

        return Ok(documents);
    }

    // =====================================
    // 3. VIEW EXTRACTED PDF CHUNKS
    // GET: api/document/chunks
    // =====================================

    [HttpGet("chunks")]
    public IActionResult GetChunks()
    {
        var chunks = _store.GetAll();

        if (chunks.Count == 0)
        {
            return Ok(new
            {
                TotalChunks = 0,
                Message = "No documents uploaded yet.",
                Chunks = new object[0]
            });
        }

        return Ok(new
        {
            TotalChunks = chunks.Count,

            Chunks = chunks.Select(chunk => new
            {
                chunk.Id,
                chunk.DocumentName,
                chunk.PageNumber,
                chunk.Content
            }).ToList()
        });
    }
}