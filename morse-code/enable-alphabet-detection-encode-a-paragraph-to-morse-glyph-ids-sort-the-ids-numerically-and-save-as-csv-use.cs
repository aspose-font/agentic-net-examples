using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputFontPath = "samples/SourceCodePro-Regular.otf";
            string outputCsvPath = "output/morse_ids.csv";

            // Verify input file exists
            if (!File.Exists(inputFontPath))
            {
                Console.Error.WriteLine($"File not found: {inputFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputCsvPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputFontPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Paragraph to encode (hard‑coded)
            string paragraph = "Hello World";

            // Encode to Morse code (dots, dashes, and spaces as separators)
            string morseText = MorseEncoder.Encode(paragraph);

            // Obtain glyph IDs for the Morse string
            GlyphId[] glyphIds = font.GetGlyphsForText(morseText);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Build list of (originalPosition, numericGlyphId)
            var list = new List<(int Position, uint GlyphId)>();
            for (int i = 0; i < glyphIds.Length; i++)
            {
                uint numericId = glyphIds[i].ToGlyphUInt32Id().Value;
                list.Add((i, numericId));
            }

            // Sort by numeric glyph ID while keeping original position
            var sorted = list.OrderBy(item => item.GlyphId).ToList();

            // Write CSV
            using (var writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("OriginalPosition,GlyphId");
                foreach (var item in sorted)
                {
                    writer.WriteLine($"{item.Position},{item.GlyphId}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Morse CSV saved to {outputCsvPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}

static class MorseEncoder
{
    private static readonly Dictionary<char, string> _morseMap = new()
    {
        { 'A', ".-" },    { 'B', "-..." },  { 'C', "-.-." },  { 'D', "-.." },
        { 'E', "." },     { 'F', "..-." },  { 'G', "--." },   { 'H', "...." },
        { 'I', ".." },    { 'J', ".---" },  { 'K', "-.-" },   { 'L', ".-.." },
        { 'M', "--" },    { 'N', "-." },    { 'O', "---" },   { 'P', ".--." },
        { 'Q', "--.-" },  { 'R', ".-." },   { 'S', "..." },   { 'T', "-" },
        { 'U', "..-" },   { 'V', "...-" },  { 'W', ".--" },   { 'X', "-..-" },
        { 'Y', "-.--" },  { 'Z', "--.." },
        { '0', "-----" }, { '1', ".----" }, { '2', "..---" }, { '3', "...--" },
        { '4', "....-" }, { '5', "....." }, { '6', "-...." }, { '7', "--..." },
        { '8', "---.." }, { '9', "----." }
    };

    public static string Encode(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        var parts = new List<string>();
        foreach (char ch in text.ToUpperInvariant())
        {
            if (ch == ' ')
            {
                // Preserve word separator as a space
                parts.Add(" ");
            }
            else if (_morseMap.TryGetValue(ch, out string code))
            {
                // Add Morse code for the character
                parts.Add(code);
            }
            // Characters without mapping are ignored
        }

        // Join with a single space between Morse symbols (letters)
        // Multiple spaces may appear for word separators
        return string.Join(" ", parts).Replace("  ", " ");
    }
}
