using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;
using UglyToad.PdfPig.DocumentLayoutAnalysis.ReadingOrderDetector;

namespace SmartDocAI.Api.Services;

public class PdfService
{
    public List<(int Page, string Text)> ExtractText(Stream stream)
    {
        var pages = new List<(int Page, string Text)>();

        using var document = PdfDocument.Open(stream);

        foreach (var page in document.GetPages())
        {
            var words = page.GetWords(
                NearestNeighbourWordExtractor.Instance);

            var orderedWords = words
                .OrderByDescending(w => w.BoundingBox.Bottom)
                .ThenBy(w => w.BoundingBox.Left)
                .ToList();

            string text = string.Join(
                " ",
                orderedWords.Select(w => w.Text));

            if (!string.IsNullOrWhiteSpace(text))
            {
                pages.Add((page.Number, text));
            }
        }

        return pages;
    }
}