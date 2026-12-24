using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            const string inputPath = "samples/SourceCodePro-Regular.otf";
            const string outputPath = "output/morse.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to encode
            const string paragraph = "The quick brown fox jumps over the lazy dog";

            // Encode to Morse
            string morseText = EncodeToMorse(paragraph);

            // Render Morse text to PNG (font size 18)
            using Stream pngStream = RenderingUtils.DrawText(font, morseText, 18);
            if (pngStream == null)
            {
                Console.Error.WriteLine("Failed to render PNG.");
                Environment.ExitCode = 1;
                return;
            }

            // Save PNG to file
            using (var fileStream = File.Create(outputPath))
            {
                pngStream.Position = 0;
                pngStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Original text length: {paragraph.Length}");
            Console.WriteLine($"Morse text length: {morseText.Length}");
            Console.WriteLine($"PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static string EncodeToMorse(string text)
    {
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
            ['9'] = "----."
        };

        var result = new List<string>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var word in words)
        {
            var letters = new List<string>();
            foreach (char ch in word)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    char upper = char.ToUpperInvariant(ch);
                    if (morseMap.TryGetValue(upper, out string code))
                    {
                        letters.Add(code);
                    }
                }
            }
            result.Add(string.Join(" ", letters));
        }
        // Separate words with three spaces (standard Morse word gap)
        return string.Join("   ", result);
    }
}
