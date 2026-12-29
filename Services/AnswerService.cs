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

        string q = question.ToLowerInvariant();

        string text = string.Join(
            "\n",
            chunks.Select(c => c.Content));

        // Answer questions about C#
        if (q.Contains("csharp") || q.Contains("c#"))
        {
            bool found = text.Contains(
                "C#",
                StringComparison.OrdinalIgnoreCase);

            return found
                ? "Yes, C# is mentioned in the resume."
                : "C# was not found in the retrieved text.";
        }

        // Answer HSC percentage questions
        if (q.Contains("hsc") && q.Contains("percentage"))
        {
            var match = Regex.Match(
                text,
                @"HSC.*?20\d{2}\s+(\d+(?:\.\d+)?)",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return match.Success
                ? $"The HSC percentage is {match.Groups[1].Value}%."
                : "I couldn't identify the HSC percentage.";
        }

        // Answer skills questions
        if (q.Contains("skill"))
        {
            var match = Regex.Match(
                text,
                @"SKILLS\s+Area\s+Skills(.*?)(?:PERSONAL DETAILS|$)",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return match.Success
                ? "Skills mentioned in the resume:\n\n" +
                  match.Groups[1].Value.Trim()
                : "I couldn't extract the skills section.";
        }

        // Basic summary
        if (q.Contains("summar") ||
            q.Contains("sumar") ||
            q.Contains("overview"))
        {
            var sentences = Regex.Split(
                text,
                @"(?<=[.!?])\s+");

            return "Document overview:\n\n" +
                   string.Join(" ", sentences.Take(4));
        }

        // Default response
        return string.Join(
            "\n\n",
            chunks.Take(2).Select(c => c.Content));
    }
}