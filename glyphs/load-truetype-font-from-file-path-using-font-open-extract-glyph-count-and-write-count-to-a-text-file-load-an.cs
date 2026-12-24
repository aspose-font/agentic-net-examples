using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // ---------- Part 1: Load TrueType font and write glyph count ----------
            string ttfInputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(ttfInputPath))
            {
                Console.Error.WriteLine($"File not found: {ttfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Font ttfFont = Font.Open(FontType.TTF, ttfInputPath);
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {ttfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            int glyphCount = ttfFont.NumGlyphs;
            string countOutputPath = "output/glyphcount.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(countOutputPath)!);
            File.WriteAllText(countOutputPath, glyphCount.ToString());

            Console.WriteLine($"Loaded {ttfFont.FontName}, {glyphCount} glyphs. Count written to {countOutputPath}");

            // ---------- Part 2: Load another font, handle missing glyphs, write IDs ----------
            string otfInputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(otfInputPath))
            {
                Console.Error.WriteLine($"File not found: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Font otfFont = Font.Open(FontType.OTF, otfInputPath);
            if (otfFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] allGlyphIds = otfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var lines = new System.Collections.Generic.List<string>();

            foreach (var gid in allGlyphIds)
            {
                Glyph glyph = otfFont.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Missing glyph, note it
                    lines.Add($"{gid} - missing");
                }
                else
                {
                    // Project plain values (glyph ID)
                    lines.Add(gid.ToString());
                }
            }

            string idsOutputPath = "output/glyphids.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(idsOutputPath)!);
            File.WriteAllLines(idsOutputPath, lines);

            Console.WriteLine($"Processed {allGlyphIds.Length} glyph IDs from {otfFont.FontName}. IDs written to {idsOutputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
