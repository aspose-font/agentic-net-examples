using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/merged.ttf";

            // Verify input files exist
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load primary TTF font
            var primaryDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(primaryPath)));
            Font primaryBase = Font.Open(primaryDef);
            if (primaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open font: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryFont = primaryBase as TtfFont;
            if (primaryFont == null)
            {
                // Attempt conversion to TTF if needed
                primaryFont = primaryBase.Convert(FontType.TTF) as TtfFont;
                if (primaryFont == null)
                {
                    Console.Error.WriteLine($"Primary font is not a TrueType font: {primaryPath}");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // Load secondary font (OTF) and ensure it is a TtfFont
            var secondaryDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(secondaryPath)));
            Font secondaryBase = Font.Open(secondaryDef);
            if (secondaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open font: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont secondaryFont = secondaryBase as TtfFont;
            if (secondaryFont == null)
            {
                // Convert OTF to TTF
                secondaryFont = secondaryBase.Convert(FontType.TTF) as TtfFont;
                if (secondaryFont == null)
                {
                    Console.Error.WriteLine($"Secondary font could not be converted to TTF: {secondaryPath}");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // ---------- Subset primary font ----------
            // Example text to keep in the subset
            string subsetText = "Hello World";

            // Get glyph IDs for the text
            GlyphId[] primaryGlyphIds = primaryFont.GetGlyphsForText(subsetText);
            if (primaryGlyphIds == null) primaryGlyphIds = Array.Empty<GlyphId>();

            // Convert glyph IDs to Unicode code points, skipping unmapped (0) entries
            List<uint> primaryCodes = new List<uint>();
            if (primaryFont.Encoding != null)
            {
                foreach (var gid in primaryGlyphIds)
                {
                    uint code = primaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code))
                        primaryCodes.Add(code);
                }
            }

            // Create a merger for primary font with itself (empty secondary selection)
            var mergerPrimary = HelpersFactory.GetFontCharactersMerger(primaryFont, primaryFont);
            TtfFont subsetFont = mergerPrimary.MergeFonts(
                primaryCodes.ToArray(),
                Array.Empty<uint>(),
                "SubsetFont") as TtfFont;

            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // ---------- Merge subset with secondary font ----------
            // Gather all Unicode codes from secondary font
            GlyphId[] secondaryGlyphIds = secondaryFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            List<uint> secondaryCodesAll = new List<uint>();
            if (secondaryFont.Encoding != null)
            {
                foreach (var gid in secondaryGlyphIds)
                {
                    uint code = secondaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0 && !secondaryCodesAll.Contains(code))
                        secondaryCodesAll.Add(code);
                }
            }

            // Filter out codes already present in the subset font
            List<uint> secondaryCodesFiltered = new List<uint>();
            if (subsetFont.Encoding != null)
            {
                foreach (uint code in secondaryCodesAll)
                {
                    // Check if the code is already mapped in the subset font
                    // We need a temporary GlyphId to test; use GetGlyphsForText on the code point string
                    // Simpler: use Encoding.GidToUnicode inverse is not available, so we test by trying to get glyph for the character
                    // We'll use GetGlyphsForText with the character representation
                    string ch = char.ConvertFromUtf32((int)code);
                    GlyphId[] gids = subsetFont.GetGlyphsForText(ch);
                    if (gids == null || gids.Length == 0)
                    {
                        // Not present, keep it
                        secondaryCodesFiltered.Add(code);
                    }
                }
            }
            else
            {
                // If subset has no encoding, keep all secondary codes
                secondaryCodesFiltered.AddRange(secondaryCodesAll);
            }

            // Merge subset (as primary) with secondary (as secondary)
            var mergerFinal = HelpersFactory.GetFontCharactersMerger(subsetFont, secondaryFont);
            TtfFont mergedFont = mergerFinal.MergeFonts(
                primaryCodes.ToArray(),
                secondaryCodesFiltered.ToArray(),
                "MergedFont") as TtfFont;

            if (mergedFont == null)
            {
                Console.Error.WriteLine("Failed to merge fonts.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the merged font
            mergedFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Merged font saved to: {outputPath}");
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
