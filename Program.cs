using SmartDocAI.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// 1. REGISTER CONTROLLERS
// =====================================

builder.Services.AddControllers();

// =====================================
// 2. CONFIGURE SWAGGER
// =====================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =====================================
// 3. REGISTER APPLICATION SERVICES
// =====================================

// PDF text extraction
builder.Services.AddSingleton<PdfService>();

// Split extracted text into chunks
builder.Services.AddSingleton<ChunkingService>();

// Store uploaded document chunks
builder.Services.AddSingleton<DocumentStore>();

// Retrieve relevant document chunks
builder.Services.AddSingleton<RetrievalService>();

// Generate structured answers
builder.Services.AddSingleton<AnswerService>();

// =====================================
// 4. BUILD APPLICATION
// =====================================

var app = builder.Build();

// =====================================
// 5. ENABLE SWAGGER
// =====================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// =====================================
// 6. ENABLE FRONTEND
// =====================================

app.UseDefaultFiles();
app.UseStaticFiles();

// =====================================
// 7. MAP API CONTROLLERS
// =====================================

app.MapControllers();

// =====================================
// 8. START APPLICATION
// =====================================

app.Run();