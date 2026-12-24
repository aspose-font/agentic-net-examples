using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Rendering;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string inputFontPath = "samples/SourceCodePro-Regular.otf";
            string outputIdsPath = "output/morse_ids.txt";
            string outputImagePath = "output/morse.png";

            // Verify input font exists
            if (!File.Exists(inputFontPath))
            {
                Console.Error.WriteLine($"File not found: {inputFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(outputIdsPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputFontPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Morse string to decode (dots, dashes, and separators)
            string morseInput = "... --- ...   .- .-."; // SOS AR

            // Manual Morse decoding
            var morseMap = new Dictionary<string, char>
            {
                {".-", 'A'}, {"-...", 'B'}, {"-.-.", 'C'}, {"-..", 'D'}, {".", 'E'},
                {"..-.", 'F'}, {"--.", 'G'}, {"....", 'H'}, {"..", 'I'}, {".---", 'J'},
                {"-.-", 'K'}, {".-..", 'L'}, {"--", 'M'}, {"-.", 'N'}, {"---", 'O'},
                {".--.", 'P'}, {"--.-", 'Q'}, {".-.", 'R'}, {"...", 'S'}, {"-", 'T'},
                {"..-", 'U'}, {"...-", 'V'}, {".--", 'W'}, {"-..-", 'X'}, {"-.--", 'Y'},
                {"--..", 'Z'},
                {"-----", '0'}, {".----", '1'}, {"..---", '2'}, {"...--", '3'}, {"....-", '4'},
                {".....", '5'}, {"-....", '6'}, {"--...", '7'}, {"---..", '8'}, {"----.", '9'}
            };

            string decodedText = DecodeMorse(morseInput, morseMap);

            // Get glyph IDs for the decoded text
            GlyphId[] glyphIds = font.GetGlyphsForText(decodedText);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Write glyph IDs to a text file (one per line)
            using (var writer = new StreamWriter(outputIdsPath))
            {
                foreach (var gid in glyphIds)
                {
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    writer.WriteLine(numericId);
                }
            }

            // Render the decoded text to an image (PNG)
            using (Stream imageStream = RenderingUtils.DrawText(font, decodedText, 48.0))
            using (var fileStream = new FileStream(outputImagePath, FileMode.Create, FileAccess.Write))
            {
                imageStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Decoded text: \"{decodedText}\"");
            Console.WriteLine($"Glyph count: {glyphIds.Length}");
            Console.WriteLine($"Glyph IDs saved to: {outputIdsPath}");
            Console.WriteLine($"Rendered image saved to: {outputImagePath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static string DecodeMorse(string morse, Dictionary<string, char> map)
    {
        var words = morse.Split(new string[] { "   " }, StringSplitOptions.None);
        var decodedWords = new List<string>();

        foreach (var word in words)
        {
            var letters = word.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var decodedLetters = new List<char>();
            foreach (var letter in letters)
            {
                if (map.TryGetValue(letter, out char ch))
                    decodedLetters.Add(ch);
                else
                    decodedLetters.Add('?');
            }
            decodedWords.Add(new string(decodedLetters.ToArray()));
        }

        return string.Join(' ', decodedWords);
    }
}
