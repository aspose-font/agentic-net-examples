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
            // Default input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse.png";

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
            Font font = Font.Open(FontType.OTF, new FileSystemStreamSource(inputPath));
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Text to encode
            string text = "HELLO WORLD";

            // Morse code mapping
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

            // Convert to Morse code (space between letters, three spaces between words)
            var morseBuilder = new System.Text.StringBuilder();
            foreach (char ch in text.ToUpperInvariant())
            {
                if (ch == ' ')
                {
                    morseBuilder.Append("   "); // word separator
                }
                else if (morseMap.TryGetValue(ch, out string code))
                {
                    morseBuilder.Append(code);
                    morseBuilder.Append(' '); // letter separator
                }
            }
            string morseString = morseBuilder.ToString().TrimEnd();

            // Render Morse code to PNG using RenderingUtils
            // Using the overload that accepts font, text, and font size
            Stream imageStream = RenderingUtils.DrawText(font, morseString, 48);

            // Save the PNG stream to file
            using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                imageStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Encoded \"{text}\" to Morse PNG at {outputPath}");
            Console.WriteLine($"Font used: {font.FontName} ({font.NumGlyphs} glyphs)");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
