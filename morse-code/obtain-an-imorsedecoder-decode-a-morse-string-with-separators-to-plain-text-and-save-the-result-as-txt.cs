using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        // Paths
        string fontPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/morse.txt";

        // Verify input font exists
        if (!File.Exists(fontPath))
        {
            Console.Error.WriteLine($"File not found: {fontPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        try
        {
            // Load font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(fontPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs)");

            // Morse decoding (manual implementation)
            var morseMap = new Dictionary<string, string>
            {
                {".-", "A"}, {"-...", "B"}, {"-.-.", "C"}, {"-..", "D"},
                {".", "E"}, {"..-.", "F"}, {"--.", "G"}, {"....", "H"},
                {"..", "I"}, {".---", "J"}, {"-.-", "K"}, {".-..", "L"},
                {"--", "M"}, {"-.", "N"}, {"---", "O"}, {".--.", "P"},
                {"--.-", "Q"}, {".-.", "R"}, {"...", "S"}, {"-", "T"},
                {"..-", "U"}, {"...-", "V"}, {".--", "W"}, {"-..-", "X"},
                {"-.--", "Y"}, {"--..", "Z"},
                {"-----", "0"}, {".----", "1"}, {"..---", "2"}, {"...--", "3"},
                {"....-", "4"}, {".....", "5"}, {"-....", "6"}, {"--...", "7"},
                {"---..", "8"}, {"----.", "9"}
            };

            string morseInput = "... --- ..."; // SOS
            string plainText = DecodeMorse(morseInput, morseMap);

            File.WriteAllText(outputPath, plainText);
            Console.WriteLine($"Decoded Morse: \"{plainText}\"");
            Console.WriteLine($"Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    static string DecodeMorse(string input, Dictionary<string, string> map)
    {
        // Words are separated by three spaces, letters by a single space
        var words = input.Split(new[] { "   " }, StringSplitOptions.None);
        var decodedWords = new List<string>();

        foreach (var word in words)
        {
            var symbols = word.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var sb = new System.Text.StringBuilder();
            foreach (var symbol in symbols)
            {
                if (map.TryGetValue(symbol, out var letter))
                    sb.Append(letter);
                else
                    sb.Append('?');
            }
            decodedWords.Add(sb.ToString());
        }

        return string.Join(" ", decodedWords);
    }
}
