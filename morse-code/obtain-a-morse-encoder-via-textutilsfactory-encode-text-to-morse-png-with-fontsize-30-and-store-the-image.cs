using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Default input and output paths
            string inputFontPath = "samples/SourceCodePro-Regular.otf";
            string outputImagePath = "output/morse.png";

            // Verify input font exists
            if (!File.Exists(inputFontPath))
            {
                Console.Error.WriteLine($"File not found: {inputFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputFontPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Simple Morse encoder
            string EncodeToMorse(string text)
            {
                var morseMap = new System.Collections.Generic.Dictionary<char, string>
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

                var result = new System.Text.StringBuilder();
                string[] words = text.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                for (int w = 0; w < words.Length; w++)
                {
                    string word = words[w];
                    for (int i = 0; i < word.Length; i++)
                    {
                        char c = word[i];
                        if (morseMap.TryGetValue(c, out string code))
                        {
                            result.Append(code);
                            if (i < word.Length - 1)
                                result.Append(' '); // intra‑letter space
                        }
                    }
                    if (w < words.Length - 1)
                        result.Append("   "); // word separator (3 spaces)
                }
                return result.ToString();
            }

            // Text to encode
            string text = "HELLO WORLD";

            // Encode to Morse
            string morse = EncodeToMorse(text);

            // Render Morse code to PNG stream
            Stream pngStream = RenderingUtils.DrawText(font, morse, 30);

            // Save PNG to file
            using (var fileStream = new FileStream(outputImagePath, FileMode.Create, FileAccess.Write))
            {
                pngStream.CopyTo(fileStream);
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Encoded \"{text}\" to Morse \"{morse}\"");
            Console.WriteLine($"Image saved to {outputImagePath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
