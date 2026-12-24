using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string primaryFontPath = "samples/Montserrat-Regular.ttf";
            string secondaryFontPath = "samples/Montserrat-Bold.ttf";
            string outputPath = "output/merged.ttf";

            // Verify input files exist
            if (!File.Exists(primaryFontPath))
            {
                Console.Error.WriteLine($"File not found: {primaryFontPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(secondaryFontPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load primary font from a memory stream
            byte[] primaryBytes = File.ReadAllBytes(primaryFontPath);
            var primaryFont = Font.Open(FontType.TTF, new ByteContentStreamSource(primaryBytes)) as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to load primary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font from disk via FontDefinition
            var secondaryDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(secondaryFontPath)));
            var secondaryFont = Font.Open(secondaryDef) as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to load secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Explicit character selections (non‑overlapping)
            string primaryChars = "ABC";
            string secondaryChars = "xyz";

            GlyphId[] primaryGlyphs = primaryFont.GetGlyphsForText(primaryChars);
            GlyphId[] secondaryGlyphs = secondaryFont.GetGlyphsForText(secondaryChars);

            primaryGlyphs ??= Array.Empty<GlyphId>();
            secondaryGlyphs ??= Array.Empty<GlyphId>();

            // Create merger and merge fonts
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            var mergedFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "MergedFont") as TtfFont;
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Failed to merge fonts.");
                Environment.ExitCode = 1;
                return;
            }

            // Save merged font as TTF
            mergedFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Merged font saved: {outputPath}");
            Console.WriteLine($"Font name: {mergedFont.FontName}");
            Console.WriteLine($"Glyph count: {mergedFont.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
