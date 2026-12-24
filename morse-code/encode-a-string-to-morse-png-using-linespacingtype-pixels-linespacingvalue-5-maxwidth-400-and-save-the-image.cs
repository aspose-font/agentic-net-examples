using System;
using System.Collections.Generic;
using System.IO;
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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/morse.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font (CFF format)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Simple Morse code map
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

            // Encode source text to Morse
            string sourceText = "HELLO WORLD";
            var morseParts = new List<string>();
            foreach (char ch in sourceText)
            {
                if (ch == ' ')
                {
                    // Word separator (7 units in Morse, represented here by three spaces)
                    morseParts.Add("   ");
                }
                else
                {
                    char upper = char.ToUpperInvariant(ch);
                    if (morseMap.TryGetValue(upper, out string code))
                    {
                        morseParts.Add(code);
                    }
                }
            }
            string morseText = string.Join(" ", morseParts).Replace("    ", "   "); // ensure proper spacing

            if (string.IsNullOrWhiteSpace(morseText))
            {
                Console.Error.WriteLine("Morse encoding produced no output.");
                Environment.ExitCode = 1;
                return;
            }

            // Render the Morse text to a bitmap (returns a Stream with image data)
            const double fontSize = 48;
            using Stream imageStream = RenderingUtils.DrawText(font, morseText, fontSize);
            if (imageStream == null)
            {
                Console.Error.WriteLine("Failed to render text to image stream.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the image stream to a PNG file
            using (var fileStream = File.Create(outputPath))
            {
                imageStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Source text: \"{sourceText}\"");
            Console.WriteLine($"Morse: {morseText}");
            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
