using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input font paths (hard‑coded)
            string inputPath1 = "samples/Montserrat-Regular.woff";
            string inputPath2 = "samples/Montserrat-Regular.woff2";

            // Verify input files exist
            if (!File.Exists(inputPath1))
            {
                Console.Error.WriteLine($"File not found: {inputPath1}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(inputPath2))
            {
                Console.Error.WriteLine($"File not found: {inputPath2}");
                Environment.ExitCode = 1;
                return;
            }

            // Load first WOFF font
            var fd1 = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath1)));
            Font font1 = Font.Open(fd1);
            if (font1 == null)
            {
                Console.Error.WriteLine("Failed to open first font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load second WOFF2 font
            var fd2 = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath2)));
            Font font2 = Font.Open(fd2);
            if (font2 == null)
            {
                Console.Error.WriteLine("Failed to open second font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert both to TTF
            Font ttfFontObj1 = font1.Convert(FontType.TTF);
            Font ttfFontObj2 = font2.Convert(FontType.TTF);
            if (ttfFontObj1 == null || ttfFontObj2 == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont ttfFont1 = ttfFontObj1 as TtfFont;
            TtfFont ttfFont2 = ttfFontObj2 as TtfFont;
            if (ttfFont1 == null || ttfFont2 == null)
            {
                Console.Error.WriteLine("Converted fonts are not TTF fonts.");
                Environment.ExitCode = 1;
                return;
            }

            // Build primary glyph set with unique, non‑zero Unicode codes
            GlyphId[] allPrimaryGlyphs = ttfFont1.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var primaryGlyphsList = new List<GlyphId>();
            var primaryCodes = new HashSet<uint>();
            if (ttfFont1.Encoding != null)
            {
                foreach (var gid in allPrimaryGlyphs)
                {
                    uint code = ttfFont1.Encoding.GidToUnicode(gid);
                    if (code != 0 && primaryCodes.Add(code))
                    {
                        primaryGlyphsList.Add(gid);
                    }
                }
            }
            GlyphId[] primaryGlyphs = primaryGlyphsList.ToArray();

            // Build secondary glyph set (unique, non‑zero, not already in primary)
            GlyphId[] allSecondaryGlyphs = ttfFont2.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var secondaryGlyphsList = new List<GlyphId>();
            if (ttfFont2.Encoding != null)
            {
                foreach (var gid in allSecondaryGlyphs)
                {
                    uint code = ttfFont2.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code) && secondaryGlyphsList.Count == 0)
                    {
                        // Ensure secondary set also has unique codes
                        secondaryGlyphsList.Add(gid);
                        primaryCodes.Add(code); // prevent future duplicates
                    }
                }
            }
            GlyphId[] secondaryGlyphs = secondaryGlyphsList.ToArray();

            // Merge fonts
            IFontCharactersMerger merger = HelpersFactory.GetFontCharactersMerger(ttfFont1, ttfFont2);
            Font mergedFont = merger.MergeFonts(primaryGlyphs, secondaryGlyphs, "MergedFont");

            // Output path
            string outputPath = "output/final_merged_woff.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Save merged TTF
            using (FileStream outStream = File.Create(outputPath))
            {
                mergedFont.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            // Summary
            Console.WriteLine($"Merged font saved to {outputPath}");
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
