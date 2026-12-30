using System.Text.RegularExpressions;
using SmartDocAI.Api.Models;

namespace SmartDocAI.Api.Services;

public class AnswerService
{
    public string GenerateAnswer(
        string question,
        List<DocumentChunk> chunks)
    {
        if (chunks.Count == 0)
        {
            return "I couldn't find relevant information in the document.";
        }

        string q = question.ToLowerInvariant().Trim();

        // Detect summary questions
        if (Regex.IsMatch(
            q,
            @"\b(summarize|summarise|summary|sumarize|overview)\b"))
        {
            return GenerateSummary(chunks);
        }

        // Detect Yes/No questions
        if (Regex.IsMatch(
            q,
            @"^(does|do|did|is|are|was|were|has|have|had|can|could)\b"))
        {
            return AnswerYesNo(question, chunks);
        }

        // General question answering
        return ExtractBestAnswer(question, chunks);
    }

    private static string AnswerYesNo(
        string question,
        List<DocumentChunk> chunks)
    {
        string text = string.Join(
            " ",
            chunks.Select(c => c.Content));

        // Extract the subject of a simple presence question
        string subject = Regex.Replace(
            question.ToLowerInvariant(),
            @"\b(is|are|does|do|did|has|have|had|can|could|she|he|they|the|a|an|skill|skills|skilled|know|knows|knowledge|experience|of|in|with|mention|mentions|contain|contains|include|includes|document|resume|pdf)\b",
            " ");

        subject = Regex.Replace(subject, @"[?!.]", " ");
        subject = Regex.Replace(subject, @"\s+", " ").Trim();

        if (string.IsNullOrWhiteSpace(subject))
            return "Please specify what you want me to check.";

        bool found = Regex.IsMatch(
            text,
            $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(subject)}(?![\p{{L}}\p{{N}}])",
            RegexOptions.IgnoreCase);

        return found
            ? $"Yes, {subject} is mentioned in the document."
            : $"No mention of {subject} was found in the document.";
    }

    private static string ExtractBestAnswer(
        string question,
        List<DocumentChunk> chunks)
    {
        var queryWords = RetrievalService.Tokenize(question);

        if (queryWords.Count == 0)
            return "Please ask a more specific question.";

        var candidates = chunks
            .SelectMany(c => SplitSentences(c.Content))
            .Select(sentence => new
            {
                Sentence = sentence,
                Words = RetrievalService.Tokenize(sentence)
            })
            .Select(x => new
            {
                x.Sentence,
                Score = queryWords.Count(
                    word => x.Words.Contains(word))
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Sentence.Length)
            .Take(2)
            .Select(x => x.Sentence)
            .Distinct()
            .ToList();

        return candidates.Count > 0
            ? string.Join("\n\n", candidates)
            : "I couldn't find a specific answer in the document.";
    }

    private static List<string> SplitSentences(string text)
    {
        return Regex.Split(
                text,
                @"(?<=[.!?])\s+(?=[A-Z0-9])|(?=)|(?=\b(?:SKILLS|QUALIFICATION|ACHIEVEMENTS|PROJECT EXPERIENCE)\b)")
            .Select(s => s.Trim())
            .Where(s => s.Length > 10)
            .ToList();
    }

    private static string GenerateSummary(
        List<DocumentChunk> chunks)
    {
        var sentences = chunks
            .OrderBy(c => c.PageNumber)
            .ThenBy(c => c.Id)
            .SelectMany(c => SplitSentences(c.Content))
            .Distinct()
            .Take(5)
            .ToList();

        return sentences.Count == 0
            ? "No readable content found."
            : "Document overview:\n\n" +
              string.Join("\n\n", sentences);
    }
}