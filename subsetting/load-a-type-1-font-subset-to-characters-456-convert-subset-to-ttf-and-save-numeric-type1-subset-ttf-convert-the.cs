using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D; // Required by baseline namespace list

class Program
{
    static void Main()
    {
        try
        {
            // Input font paths (hard‑coded)
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";

            // Verify primary font exists
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Verify secondary font exists
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // NOTE: No genuine Type‑1 (.pfa/.pfb) font is present in the sample set.
            // We load a TrueType font instead and treat it as the primary source for the demonstration.

            // Load primary font (TrueType)
            var primaryDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(primaryPath)));
            Font primaryFont = Font.Open(primaryDef);
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to open the primary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (OpenType) and convert to TrueType
            var secondaryDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(secondaryPath)));
            Font secondaryFont = Font.Open(secondaryDef);
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to open the secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert both fonts to TtfFont for merging
            TtfFont primaryTtf = primaryFont.Convert(FontType.TTF) as TtfFont;
            TtfFont secondaryTtf = secondaryFont.Convert(FontType.TTF) as TtfFont;
            if (primaryTtf == null || secondaryTtf == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed for one of the fonts.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyphs for characters "456" from the primary font
            GlyphId[] primaryGlyphs = primaryTtf.GetGlyphsForText("456");
            if (primaryGlyphs == null)
                primaryGlyphs = Array.Empty<GlyphId>();

            // Merge fonts, keeping only the selected glyphs from the primary font
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            Font mergedFont = merger.MergeFonts(primaryGlyphs, new GlyphId[0], "NumericSubset");

            // Prepare output path
            string outputPath = Path.Combine("output", "numeric_type1_subset.ttf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the subset as TTF
            mergedFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Subset saved to: {outputPath}");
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
