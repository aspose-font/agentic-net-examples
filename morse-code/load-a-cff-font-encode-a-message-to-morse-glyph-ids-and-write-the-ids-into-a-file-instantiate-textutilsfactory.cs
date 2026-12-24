using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            string idsOutputPath = "output/morse_ids.txt";
            string pngOutputPath = "output/morse.png";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(idsOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(pngOutputPath));

            // Load the CFF font using the correct FontDefinition overload
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Message to encode
            string message = "HELLO WORLD";

            // Morse code map (letters and digits)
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

            // Convert message to Morse string (letters separated by space, words by three spaces)
            var morseParts = new List<string>();
            foreach (var word in message.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var letters = new List<string>();
                foreach (char ch in word.ToUpperInvariant())
                {
                    if (morseMap.TryGetValue(ch, out string code))
                        letters.Add(code);
                }
                morseParts.Add(string.Join(" ", letters));
            }
            string morseString = string.Join("   ", morseParts); // three spaces between words

            // Encode Morse string to glyph IDs using the font's encoding
            var glyphIds = new List<GlyphId>();
            if (font.Encoding != null)
            {
                foreach (char c in morseString)
                {
                    // Get glyph ID for the character (including dot, dash, and space)
                    GlyphId gid = font.Encoding.UnicodeToGid(c);
                    glyphIds.Add(gid);
                }
            }

            // Write glyph IDs to file (one per line)
            using (var writer = new StreamWriter(idsOutputPath))
            {
                foreach (var gid in glyphIds)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            // Render the Morse text to a PNG using RenderingUtils
            double fontSize = 48.0;
            Stream pngStream = RenderingUtils.DrawText(font, morseString, fontSize);
            using (var fileStream = new FileStream(pngOutputPath, FileMode.Create, FileAccess.Write))
            {
                pngStream.CopyTo(fileStream);
            }

            // Approximate PNG height using font metrics if available
            int pngHeight = 0;
            if (font.Metrics != null)
            {
                pngHeight = (int)Math.Ceiling(font.Metrics.Ascender - font.Metrics.Descender);
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) loaded.");
            Console.WriteLine($"Message \"{message}\" encoded to {glyphIds.Count} Morse glyph IDs.");
            Console.WriteLine($"Glyph IDs saved to: {idsOutputPath}");
            Console.WriteLine($"Rendered PNG saved to: {pngOutputPath} (height approx. {pngHeight}px)");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
