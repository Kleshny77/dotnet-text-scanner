using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace FileAnalysisService.Services;

internal static class WordCloudRenderer
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private static readonly Regex Word = new(@"[\p{L}\p{M}\p{Nd}]+", RegexOptions.NonBacktracking);
    private static readonly string[] Colors = ["#174d82", "#196c48", "#a13b17", "#60498b"];

    public static string Render(string text)
    {
        var words = Word.Matches(text).Cast<Match>()
            .Where(match => match.Length <= 80)
            .GroupBy(match => match.Value, StringComparer.OrdinalIgnoreCase)
            .Select(group => (Text: group.Key, Count: group.Count()))
            .OrderByDescending(word => word.Count)
            .ThenBy(word => word.Text, StringComparer.OrdinalIgnoreCase)
            .Take(24)
            .ToArray();

        var svg = new XElement(Svg + "svg",
            new XAttribute("viewBox", "0 0 800 520"),
            new XAttribute("width", "800"),
            new XAttribute("height", "520"),
            new XAttribute("role", "img"),
            new XAttribute("aria-label", "Word frequency cloud"),
            new XElement(Svg + "rect",
                new XAttribute("width", "800"),
                new XAttribute("height", "520"),
                new XAttribute("fill", "white")));

        for (var index = 0; index < words.Length; index++)
        {
            var word = words[index];
            var fontSize = 14 + (int)(28.0 * word.Count / words[0].Count);
            var textElement = new XElement(Svg + "text",
                new XAttribute("x", 100 + (index % 4) * 200),
                new XAttribute("y", 55 + (index / 4) * 83),
                new XAttribute("text-anchor", "middle"),
                new XAttribute("font-family", "sans-serif"),
                new XAttribute("font-weight", "600"),
                new XAttribute("font-size", fontSize),
                new XAttribute("fill", Colors[index % Colors.Length]));
            if (word.Text.Length * fontSize > 180)
            {
                textElement.Add(new XAttribute("textLength", 180));
                textElement.Add(new XAttribute("lengthAdjust", "spacingAndGlyphs"));
            }
            textElement.Add(word.Text);
            svg.Add(textElement);
        }

        return svg.ToString(SaveOptions.DisableFormatting);
    }
}
