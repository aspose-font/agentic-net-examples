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
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Simple Morse encoder
            string textToEncode = "HELLO WORLD";
            string separator = "|";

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

            var morseParts = new List<string>();
            foreach (char ch in textToEncode.ToUpperInvariant())
            {
                if (ch == ' ')
                {
                    // Word separator: three spaces (standard Morse word gap)
                    morseParts.Add("   ");
                }
                else if (morseMap.TryGetValue(ch, out string code))
                {
                    morseParts.Add(code);
                }
                else
                {
                    // Unsupported character, skip
                }
            }

            string morseCode = string.Join(separator, morseParts);

            // Render Morse code to PNG
            double fontSize = 48.0;
            using (Stream pngStream = RenderingUtils.DrawText(font, morseCode, fontSize))
            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Encoded \"{textToEncode}\" to Morse PNG at \"{outputPath}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
