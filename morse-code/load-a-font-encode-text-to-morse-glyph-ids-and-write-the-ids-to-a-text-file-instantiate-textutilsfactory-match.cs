using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse_ids.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font (OTF)
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain glyph IDs for dot and dash characters
            GlyphId[] dotIds = font.GetGlyphsForText(".");
            GlyphId[] dashIds = font.GetGlyphsForText("-");

            if (dotIds == null || dotIds.Length == 0 || dashIds == null || dashIds.Length == 0)
            {
                Console.Error.WriteLine("Font does not contain glyphs for '.' or '-'.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId dotGlyph = dotIds[0];
            GlyphId dashGlyph = dashIds[0];

            // Sample text to encode
            string text = "SOS";

            // Encode the text to Morse glyph IDs
            GlyphId[] morseGlyphIds = MorseEncoder.Encode(text, dotGlyph, dashGlyph);

            // Write glyph IDs to the output file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in morseGlyphIds)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            // Summary output
            Console.WriteLine($"Encoded \"{text}\" to {morseGlyphIds.Length} Morse glyph IDs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Simple Morse encoder that maps '.' to dotGlyph and '-' to dashGlyph
    static class MorseEncoder
    {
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
            {'8', "---.."}, {'9', "----."}
        };

        public static GlyphId[] Encode(string text, GlyphId dotGlyph, GlyphId dashGlyph)
        {
            var result = new List<GlyphId>();

            foreach (char ch in text.ToUpperInvariant())
            {
                if (ch == ' ')
                {
                    // Word separator: we could add a special separator glyph if needed.
                    continue;
                }

                if (_morseMap.TryGetValue(ch, out string code))
                {
                    foreach (char symbol in code)
                    {
                        if (symbol == '.')
                            result.Add(dotGlyph);
                        else if (symbol == '-')
                            result.Add(dashGlyph);
                    }
                }
            }

            return result.ToArray();
        }
    }
}
