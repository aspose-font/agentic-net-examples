using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/kerning.csv";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the TrueType font
            Font font = Font.Open(FontType.TTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TrueType‑specific members
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Collect non‑zero kerning pairs
            var lines = new System.Collections.Generic.List<string>();
            lines.Add("LeftGlyphId,RightGlyphId,KerningValue");

            int nonZeroCount = 0;
            for (int i = 0; i < glyphIds.Length; i++)
            {
                for (int j = 0; j < glyphIds.Length; j++)
                {
                    double kerning = ttfFont.Metrics.GetKerningValue(glyphIds[i], glyphIds[j]);
                    if (kerning != 0)
                    {
                        lines.Add($"{glyphIds[i]},{glyphIds[j]},{kerning}");
                        nonZeroCount++;
                    }
                }
            }

            // Write CSV file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - {nonZeroCount} non‑zero kerning pairs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
