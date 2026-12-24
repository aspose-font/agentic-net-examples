using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Default input font and output image paths
            string fontPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/morse.png";

            // Verify input font exists
            if (!File.Exists(fontPath))
            {
                Console.Error.WriteLine($"File not found: {fontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(fontPath))
            );
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Plain text to encode
            string plainText = "HELLO WORLD";

            // Simple Morse code map
            var morseMap = new Dictionary<char, string>
            {
                {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."},
                {'E', "."}, {'F', "..-."}, {'G', "--."}, {'H', "...."},
                {'I', ".."}, {'J', ".---"}, {'K', "-.-"}, {'L', ".-.."},
                {'M', "--"}, {'N', "-."}, {'O', "---"}, {'P', ".--."},
                {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
                {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"},
                {'Y', "-.--"}, {'Z', "--.."},
                {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
                {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."},
                {'8', "---.."}, {'9', "----."}
            };

            // Encode to Morse, preserving spaces as word separators
            var sb = new StringBuilder();
            foreach (char ch in plainText)
            {
                if (ch == ' ')
                {
                    sb.Append("   "); // word separator (3 spaces)
                }
                else
                {
                    if (morseMap.TryGetValue(char.ToUpperInvariant(ch), out string code))
                    {
                        sb.Append(code);
                        sb.Append(' '); // letter separator
                    }
                }
            }
            string morseText = sb.ToString().TrimEnd();

            // Render Morse text to PNG
            using Stream imageStream = RenderingUtils.DrawText(font, morseText, 48);

            // Save the PNG image
            using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            imageStream.CopyTo(fileStream);

            // Summary output
            Console.WriteLine($"Morse PNG saved to {outputPath} (font: {font.FontName}, {font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
