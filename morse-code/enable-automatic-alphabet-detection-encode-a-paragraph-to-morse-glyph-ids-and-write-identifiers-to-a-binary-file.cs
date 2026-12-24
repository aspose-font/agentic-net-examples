using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        // Hard‑coded paths
        string inputFontPath = "samples/SourceCodePro-Regular.otf";
        string outputBinaryPath = "output/morse_ids.bin";

        // Verify input file exists
        if (!File.Exists(inputFontPath))
        {
            Console.Error.WriteLine($"File not found: {inputFontPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputBinaryPath));

        try
        {
            // Load the OTF font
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
            string paragraph = "THE QUICK BROWN FOX JUMPS OVER THE LAZY DOG";

            // Simple Morse code map for A‑Z and space
            var morseMap = new Dictionary<char, string>
            {
                ['A'] = ".-",
                ['B'] = "-...",
                ['C'] = "-.-.",
                ['D'] = "-..",
                ['E'] = ".",
                ['F'] = "..-.",
                ['G'] = "--.",
                ['H'] = "....",
                ['I'] = "..",
                ['J'] = ".---",
                ['K'] = "-.-",
                ['L'] = ".-..",
                ['M'] = "--",
                ['N'] = "-.",
                ['O'] = "---",
                ['P'] = ".--.",
                ['Q'] = "--.-",
                ['R'] = ".-.",
                ['S'] = "...",
                ['T'] = "-",
                ['U'] = "..-",
                ['V'] = "...-",
                ['W'] = ".--",
                ['X'] = "-..-",
                ['Y'] = "-.--",
                ['Z'] = "--..",
                ['0'] = "-----",
                ['1'] = ".----",
                ['2'] = "..---",
                ['3'] = "...--",
                ['4'] = "....-",
                ['5'] = ".....",
                ['6'] = "-....",
                ['7'] = "--...",
                ['8'] = "---..",
                ['9'] = "----.",
                [' '] = " " // word separator will be handled separately
            };

            // Build Morse string: letters separated by single space, words by three spaces
            var morseBuilder = new System.Text.StringBuilder();
            string[] words = paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int w = 0; w < words.Length; w++)
            {
                string word = words[w];
                for (int i = 0; i < word.Length; i++)
                {
                    char ch = char.ToUpperInvariant(word[i]);
                    if (morseMap.TryGetValue(ch, out string code))
                    {
                        morseBuilder.Append(code);
                        if (i < word.Length - 1)
                            morseBuilder.Append(' ');
                    }
                }
                if (w < words.Length - 1)
                    morseBuilder.Append("   "); // three spaces between words
            }

            string morseString = morseBuilder.ToString();

            // Get glyph IDs for the Morse string
            GlyphId[] glyphIds = font.GetGlyphsForText(morseString);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Write glyph identifiers to binary file (uint per id, little‑endian)
            using (var bw = new BinaryWriter(File.OpenWrite(outputBinaryPath)))
            {
                foreach (var gid in glyphIds)
                {
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    bw.Write(numericId);
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Paragraph encoded to {glyphIds.Length} Morse glyph IDs.");
            Console.WriteLine($"Binary output written to: {outputBinaryPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
