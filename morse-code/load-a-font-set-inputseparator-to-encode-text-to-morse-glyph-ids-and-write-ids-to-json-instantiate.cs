using System;
using System.IO;
using System.Text.Json;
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
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse_ids.json";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Sample text to encode
            string inputText = "HELLO WORLD";

            // Morse code dictionary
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

            // Convert input text to Morse string with '/' as word separator
            string[] words = inputText.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var morseWords = new List<string>();
            foreach (var word in words)
            {
                var morseChars = new List<string>();
                foreach (char ch in word)
                {
                    if (morseMap.TryGetValue(ch, out string code))
                    {
                        morseChars.Add(code);
                    }
                }
                morseWords.Add(string.Concat(morseChars));
            }
            string morseString = string.Join("/", morseWords);

            // Load the font
            var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph IDs for the Morse string
            GlyphId[] glyphIds = font.GetGlyphsForText(morseString);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Convert glyph IDs to string representations (numeric values)
            var glyphIdStrings = new List<string>();
            foreach (var gid in glyphIds)
            {
                uint numericId = gid.ToGlyphUInt32Id().Value;
                glyphIdStrings.Add(numericId.ToString());
            }

            // Write JSON output
            string json = JsonSerializer.Serialize(glyphIdStrings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Input text: \"{inputText}\"");
            Console.WriteLine($"Morse string: \"{morseString}\"");
            Console.WriteLine($"Glyph IDs count: {glyphIdStrings.Count}");
            Console.WriteLine($"JSON written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
