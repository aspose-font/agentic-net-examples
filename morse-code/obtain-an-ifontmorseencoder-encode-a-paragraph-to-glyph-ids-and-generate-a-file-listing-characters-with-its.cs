using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class MyMorseEncoder
{
    private readonly Font _font;
    private static readonly Dictionary<char, string> _morseMap = new Dictionary<char, string>
    {
        {'A', ".-"},    {'B', "-..."},  {'C', "-.-."}, {'D', "-.."},
        {'E', "."},     {'F', "..-."},  {'G', "--."},  {'H', "...."},
        {'I', ".."},    {'J', ".---"},  {'K', "-.-"},  {'L', ".-.."},
        {'M', "--"},    {'N', "-."},    {'O', "---"},  {'P', ".--."},
        {'Q', "--.-"},  {'R', ".-."},   {'S', "..."},  {'T', "-"},
        {'U', "..-"},   {'V', "...-"},  {'W', ".--"},  {'X', "-..-"},
        {'Y', "-.--"},  {'Z', "--.."},
        {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
        {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."},
        {'8', "---.."}, {'9', "----."},
        {' ', " "} // space will be handled as a separator
    };

    public MyMorseEncoder(Font font)
    {
        _font = font ?? throw new ArgumentNullException(nameof(font));
    }

    public GlyphId[] Encode(string text)
    {
        if (text == null) return Array.Empty<GlyphId>();
        var result = new List<GlyphId>();
        foreach (char ch in text)
        {
            if (ch == ' ')
            {
                // Add a space glyph if needed
                GlyphId[] spaceGlyphs = _font.GetGlyphsForText(" ");
                if (spaceGlyphs != null) result.AddRange(spaceGlyphs);
                continue;
            }

            if (!_morseMap.TryGetValue(char.ToUpperInvariant(ch), out string morse))
                continue; // skip unsupported characters

            foreach (char symbol in morse)
            {
                if (symbol == ' ') continue; // ignore internal spaces
                string symStr = symbol.ToString();
                GlyphId[] glyphs = _font.GetGlyphsForText(symStr);
                if (glyphs != null) result.AddRange(glyphs);
            }

            // Add a separator glyph (e.g., space) between characters
            GlyphId[] sepGlyphs = _font.GetGlyphsForText(" ");
            if (sepGlyphs != null) result.AddRange(sepGlyphs);
        }
        return result.ToArray();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Default input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse_mapping.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare text to encode
            string paragraph = "Hello World";

            // Create Morse encoder
            var morseEncoder = new MyMorseEncoder(font);

            // Encode the whole paragraph to glyph IDs
            GlyphId[] encodedGlyphs = morseEncoder.Encode(paragraph);
            if (encodedGlyphs == null) encodedGlyphs = Array.Empty<GlyphId>();

            // Write mapping information
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Paragraph: \"{paragraph}\"");
                writer.WriteLine($"Total encoded glyphs: {encodedGlyphs.Length}");
                writer.WriteLine();

                writer.WriteLine("Per‑character glyph IDs (font.GetGlyphsForText):");
                foreach (char ch in paragraph)
                {
                    string charStr = ch.ToString();
                    GlyphId[] glyphsForChar = font.GetGlyphsForText(charStr);
                    if (glyphsForChar == null) glyphsForChar = Array.Empty<GlyphId>();

                    string ids = string.Join(", ", Array.ConvertAll(glyphsForChar, g => g.ToString()));
                    writer.WriteLine($"'{ch}' => [{ids}]");
                }

                writer.WriteLine();
                writer.WriteLine("Encoded Morse glyph sequence:");
                string encodedIds = string.Join(", ", Array.ConvertAll(encodedGlyphs, g => g.ToString()));
                writer.WriteLine($"[{encodedIds}]");
            }

            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Processed {paragraph.Length} characters, encoded {encodedGlyphs.Length} glyphs.");
            Console.WriteLine($"Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
