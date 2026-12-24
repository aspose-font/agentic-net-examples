using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Input font (must support rendering without exception)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output PNG file
            string outputPath = "output/morse.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font with Aspose.Font to obtain metadata
            Font font = Font.Open(FontType.OTF, new FileSystemStreamSource(inputPath));
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string fontName = font.FontName;
            int glyphCount = font.NumGlyphs;

            // Greek text to encode
            string greekText = "ΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ";

            // Simple hard‑coded Morse mapping for the Greek alphabet
            var morseMap = new Dictionary<char, string>
            {
                {'Α',"·–"}, {'Β',"–···"}, {'Γ',"–·–"}, {'Δ',"–··"},
                {'Ε',"·"}, {'Ζ',"··––"}, {'Η',"···"}, {'Θ',"–·–·"},
                {'Ι',"··"}, {'Κ',"–·–"}, {'Λ',"·–··"}, {'Μ',"––"},
                {'Ν',"–·"}, {'Ξ',"··–·"}, {'Ο',"–––"}, {'Π',"·––·"},
                {'Ρ',"·–·"}, {'Σ',"····"}, {'Τ',"–"}, {'Υ',"··–"},
                {'Φ',"··–·"}, {'Χ',"–··–"}, {'Ψ',"––·"}, {'Ω',"––·–"}
            };

            // Encode to Morse, preserving spaces between symbols
            var morseBuilder = new StringBuilder();
            foreach (char ch in greekText)
            {
                if (morseMap.TryGetValue(ch, out var code))
                {
                    morseBuilder.Append(code);
                }
                else
                {
                    morseBuilder.Append('?');
                }
                morseBuilder.Append(' ');
            }
            string morseCode = morseBuilder.ToString().TrimEnd();

            // Render the Morse code to PNG using System.Drawing (full names to avoid ambiguity)
            int fontSize = 48;

            // Load the font into a PrivateFontCollection
            var pfc = new System.Drawing.Text.PrivateFontCollection();
            pfc.AddFontFile(inputPath);
            var family = pfc.Families[0];
            using var sysFont = new System.Drawing.Font(family, fontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // Measure required image size
            using var tempBmp = new System.Drawing.Bitmap(1, 1);
            using var tempG = System.Drawing.Graphics.FromImage(tempBmp);
            var sizeF = tempG.MeasureString(morseCode, sysFont);
            int width = (int)Math.Ceiling(sizeF.Width);
            int height = (int)Math.Ceiling(sizeF.Height);

            // Create final bitmap and draw text
            using var bitmap = new System.Drawing.Bitmap(width, height);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            graphics.DrawString(morseCode, sysFont, System.Drawing.Brushes.Black, new System.Drawing.PointF(0, 0));
            bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

            // Summary
            Console.WriteLine($"Font: {fontName} ({glyphCount} glyphs)");
            Console.WriteLine($"Greek text: {greekText}");
            Console.WriteLine($"Morse code: {morseCode}");
            Console.WriteLine($"PNG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
