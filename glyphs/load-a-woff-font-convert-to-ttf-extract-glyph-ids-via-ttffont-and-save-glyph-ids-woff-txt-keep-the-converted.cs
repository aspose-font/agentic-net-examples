using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths (hard‑coded)
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string woffGlyphIdsOutputPath = "output/glyph_ids_woff.txt";

            // Verify input file exists
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(woffGlyphIdsOutputPath));

            // Load the WOFF font (treated as TTF)
            Font woffFont = Font.Open(FontType.TTF, woffInputPath);
            if (woffFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF) – the result is a TtfFont
            Font convertedFont = woffFont.Convert(FontType.TTF);
            if (convertedFont == null)
            {
                Console.Error.WriteLine($"Failed to convert font to TTF: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont ttfFont = convertedFont as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Converted font is not a TTF font: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Extract all glyph IDs
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph IDs to the output text file
            using (var writer = new StreamWriter(woffGlyphIdsOutputPath))
            {
                foreach (var gid in glyphIds)
                {
                    writer.WriteLine(gid);
                }
            }

            // Summary for the WOFF conversion
            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) – glyph IDs saved to {woffGlyphIdsOutputPath}");

            // -----------------------------------------------------------------
            // Additional processing: load a regular OTF font, get glyphs for sample text,
            // and report missing glyphs (if any).
            // -----------------------------------------------------------------
            string otfInputPath = "samples/SourceCodePro-Regular.otf";
            string sampleText = "Hello, World!";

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

            // Get glyph IDs for the sample text
            GlyphId[] textGlyphIds = otfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();

            // Determine if any characters were missing (glyph ID count less than text length)
            bool missingGlyphs = textGlyphIds.Length < sampleText.Length;

            // Project plain values (glyph IDs) to console
            Console.WriteLine($"Font \"{otfFont.FontName}\" processed for sample text.");
            Console.WriteLine($"Requested characters: {sampleText.Length}, glyphs found: {textGlyphIds.Length}");
            if (missingGlyphs)
            {
                Console.WriteLine("Warning: Some characters are missing glyphs in this font.");
            }
            Console.WriteLine("Glyph IDs for the sample text:");
            foreach (var gid in textGlyphIds)
            {
                Console.WriteLine(gid);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
