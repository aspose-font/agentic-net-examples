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
            // Hardcoded input and output paths
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/Montserrat-Regular.woff";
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

            // Load primary TrueType font
            var primaryDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(primaryPath)));
            Font primaryBase = Font.Open(primaryDef);
            if (primaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open primary font: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            var primaryFont = primaryBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine($"Primary font is not a TTF font: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary TrueType (WOFF) font
            var secondaryDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(secondaryPath)));
            Font secondaryBase = Font.Open(secondaryDef);
            if (secondaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open secondary font: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            var secondaryFont = secondaryBase as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine($"Secondary font is not a TTF font: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Collect Unicode code points from primary font
            var primaryCodes = new HashSet<uint>();
            if (primaryFont.Encoding != null)
            {
                GlyphId[] primaryGlyphs = primaryFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
                foreach (var gid in primaryGlyphs)
                {
                    uint code = primaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        primaryCodes.Add(code);
                }
            }

            // Collect Unicode code points from secondary font, excluding duplicates
            var secondaryCodes = new List<uint>();
            if (secondaryFont.Encoding != null)
            {
                GlyphId[] secondaryGlyphs = secondaryFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
                foreach (var gid in secondaryGlyphs)
                {
                    uint code = secondaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code))
                        secondaryCodes.Add(code);
                }
            }

            // Merge fonts using HelpersFactory
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            TtfFont mergedFont = merger.MergeFonts(
                primaryCodes.Count > 0 ? new List<uint>(primaryCodes).ToArray() : Array.Empty<uint>(),
                secondaryCodes.Count > 0 ? secondaryCodes.ToArray() : Array.Empty<uint>(),
                "MergedFont");

            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save merged font as TTF
            mergedFont.Save(outputPath);

            // Summary output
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
