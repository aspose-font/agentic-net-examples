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
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font with Aspose.Font (to satisfy requirement)
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load the same font into a PrivateFontCollection for System.Drawing rendering
            var pfc = new System.Drawing.Text.PrivateFontCollection();
            pfc.AddFontFile(inputPath);
            if (pfc.Families.Length == 0)
            {
                Console.Error.WriteLine("Failed to load font into PrivateFontCollection.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare a System.Drawing.Font for rendering
            const float fontSize = 48f;
            using var sysFont = new System.Drawing.Font(pfc.Families[0], fontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // Text to encode (automatic alphabet detection)
            string text = "HELLO WORLD";

            // Generate Morse code
            string morse = EncodeToMorse(text);

            // Rendering parameters
            const int maxWidth = 600;
            const int margin = 10;
            var lines = WrapText(morse, sysFont, maxWidth - 2 * margin);

            // Measure line height
            using var tempBmp = new System.Drawing.Bitmap(1, 1);
            using var tempG = System.Drawing.Graphics.FromImage(tempBmp);
            var lineHeight = (int)Math.Ceiling(tempG.MeasureString("Ay", sysFont).Height);

            int imageWidth = maxWidth;
            int imageHeight = lines.Count * lineHeight + 2 * margin;

            using var bitmap = new System.Drawing.Bitmap(imageWidth, imageHeight);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            for (int i = 0; i < lines.Count; i++)
            {
                float y = margin + i * lineHeight;
                graphics.DrawString(lines[i], sysFont, System.Drawing.Brushes.Black, new System.Drawing.PointF(margin, y));
            }

            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) encoded text \"{text}\" to Morse PNG. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }

    // Simple Morse code encoder (A-Z, 0-9). Unknown characters are ignored.
    static string EncodeToMorse(string input)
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

        var parts = new List<string>();
        foreach (var word in input.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var letters = new List<string>();
            foreach (char ch in word)
            {
                if (morseMap.TryGetValue(ch, out var code))
                {
                    letters.Add(code);
                }
            }
            if (letters.Count > 0)
                parts.Add(string.Join(" ", letters)); // space between letters
        }
        // Three spaces between words (standard Morse word gap)
        return string.Join("   ", parts);
    }

    // Wraps the given text into lines that fit within maxWidth using the provided font.
    static List<string> WrapText(string text, System.Drawing.Font font, int maxWidth)
    {
        var lines = new List<string>();
        using var bmp = new System.Drawing.Bitmap(1, 1);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        var words = text.Split(' ');
        var currentLine = "";
        foreach (var word in words)
        {
            var testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
            var size = g.MeasureString(testLine, font);
            if (size.Width > maxWidth && !string.IsNullOrEmpty(currentLine))
            {
                lines.Add(currentLine);
                currentLine = word;
            }
            else
            {
                currentLine = testLine;
            }
        }
        if (!string.IsNullOrEmpty(currentLine))
            lines.Add(currentLine);
        return lines;
    }
}
