using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string type1InputPath = "samples/Montserrat-Regular.cff";
            string type1GlyphListPath = "output/type1_glyph_list.txt";
            string localFontPath = "samples/Montserrat-Regular.woff";

            // Verify Type-1 input exists
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Verify local font input exists
            if (!File.Exists(localFontPath))
            {
                Console.Error.WriteLine($"File not found: {localFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(type1GlyphListPath));

            // Load Type-1 (CFF) font
            Font type1Font = Font.Open(FontType.CFF, new FileSystemStreamSource(type1InputPath));
            if (type1Font == null)
            {
                Console.Error.WriteLine($"Failed to open Type-1 font: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = type1Font.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs from the original Type-1 font
            GlyphId[] glyphIds = type1Font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph IDs to file
            string[] glyphLines = new string[glyphIds.Length];
            for (int i = 0; i < glyphIds.Length; i++)
            {
                glyphLines[i] = glyphIds[i].ToString();
            }
            File.WriteAllLines(type1GlyphListPath, glyphLines);

            // Summary for Type-1 processing
            Console.WriteLine($"Loaded Type-1 font \"{type1Font.FontName}\" with {type1Font.NumGlyphs} glyphs.");
            Console.WriteLine($"Converted to TTF (kept in memory). Glyph list saved to \"{type1GlyphListPath}\".");

            // Load an existing local font (WOFF treated as TTF)
            Font localFont = Font.Open(FontType.TTF, new FileSystemStreamSource(localFontPath));
            if (localFont == null)
            {
                Console.Error.WriteLine($"Failed to open local font: {localFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Text to inspect
            string sampleText = "Hello, World!";
            GlyphId[] textGlyphIds = localFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();

            // Determine missing glyphs (null entries)
            int missingCount = 0;
            foreach (var gid in textGlyphIds)
            {
                if (gid == null)
                    missingCount++;
            }

            // Summary for local font inspection
            Console.WriteLine($"Loaded local font \"{localFont.FontName}\" (Family: {localFont.FontFamily}) with {localFont.NumGlyphs} glyphs.");
            Console.WriteLine($"Text \"{sampleText}\" maps to {textGlyphIds.Length} glyph IDs, missing {missingCount} glyphs.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
