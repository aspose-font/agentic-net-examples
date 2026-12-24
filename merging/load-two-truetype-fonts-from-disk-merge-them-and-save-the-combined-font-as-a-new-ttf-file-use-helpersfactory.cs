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
            // Hardcoded paths
            string inputPath1 = "samples/Montserrat-Regular.ttf";
            string inputPath2 = "samples/Montserrat-Bold.ttf";
            string outputPath = "output/merged.ttf";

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

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load first TrueType font
            var fd1 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath1)));
            Font font1 = Font.Open(fd1);
            if (font1 == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath1}");
                Environment.ExitCode = 1;
                return;
            }
            var ttf1 = font1 as TtfFont;
            if (ttf1 == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath1}");
                Environment.ExitCode = 1;
                return;
            }

            // Load second TrueType font
            var fd2 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath2)));
            Font font2 = Font.Open(fd2);
            if (font2 == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath2}");
                Environment.ExitCode = 1;
                return;
            }
            var ttf2 = font2 as TtfFont;
            if (ttf2 == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath2}");
                Environment.ExitCode = 1;
                return;
            }

            // Gather primary glyph IDs with non‑zero Unicode codes
            GlyphId[] primaryAllGlyphIds = ttf1.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var primaryFiltered = new List<GlyphId>();
            var primaryCodes = new HashSet<uint>();
            if (ttf1.Encoding != null)
            {
                foreach (var gid in primaryAllGlyphIds)
                {
                    uint code = ttf1.Encoding.GidToUnicode(gid);
                    if (code != 0)
                    {
                        primaryFiltered.Add(gid);
                        primaryCodes.Add(code);
                    }
                }
            }

            // Gather secondary glyph IDs, filter out duplicates and unmapped glyphs
            GlyphId[] secondaryAllGlyphIds = ttf2.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var filteredSecondary = new List<GlyphId>();
            if (ttf2.Encoding != null)
            {
                foreach (var gid in secondaryAllGlyphIds)
                {
                    uint code = ttf2.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code))
                    {
                        filteredSecondary.Add(gid);
                    }
                }
            }

            // Create merger and merge fonts
            var merger = HelpersFactory.GetFontCharactersMerger(ttf1, ttf2);
            Font mergedFontBase = merger.MergeFonts(primaryFiltered.ToArray(), filteredSecondary.ToArray(), "MergedFont");
            if (mergedFontBase == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }
            var mergedFont = mergedFontBase as TtfFont;
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Merged font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save merged font
            mergedFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Merged font saved to: {outputPath}");
            Console.WriteLine($"{mergedFont.FontName} ({mergedFont.NumGlyphs} glyphs)");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
