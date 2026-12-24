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
            // Default input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Open the font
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

            if (font.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is unavailable.");
                Environment.ExitCode = 1;
                return;
            }

            // Input text and separators
            string text = "HELLO|WORLD";
            char inputSeparator = '|';
            string outputSeparator = "_";

            // Morse code map (A-Z, 0-9)
            var morseMap = new Dictionary<char, string>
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

            var lines = new List<string>();
            int processedChars = 0;

            string[] words = text.Split(inputSeparator);
            foreach (var word in words)
            {
                foreach (char ch in word)
                {
                    char upper = char.ToUpperInvariant(ch);
                    if (!morseMap.TryGetValue(upper, out string morse))
                    {
                        continue; // Skip unsupported characters
                    }

                    var glyphIds = new List<string>();
                    foreach (char symbol in morse)
                    {
                        GlyphId gid = font.Encoding.UnicodeToGid(symbol);
                        glyphIds.Add(gid.ToString());
                    }

                    string csvLine = $"{upper},{morse},{string.Join(outputSeparator, glyphIds)}";
                    lines.Add(csvLine);
                    processedChars++;
                }
            }

            // Write CSV
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"Processed {processedChars} characters, output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
