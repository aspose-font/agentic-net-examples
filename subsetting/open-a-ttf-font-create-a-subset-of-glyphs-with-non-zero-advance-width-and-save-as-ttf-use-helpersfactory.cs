using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/Montserrat-Regular-subset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the source TTF font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font baseFont = Font.Open(fontDef);
            if (baseFont == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont ttfFont = baseFont as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather glyphs with non‑zero advance width and their Unicode code points
            GlyphId[] allGlyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var unicodeCodes = new List<uint>();

            if (ttfFont.Encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null; cannot map glyphs to Unicode.");
                Environment.ExitCode = 1;
                return;
            }

            foreach (GlyphId gid in allGlyphIds)
            {
                double width = ttfFont.Metrics.GetGlyphWidth(gid);
                if (width > 0)
                {
                    uint code = ttfFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                    {
                        unicodeCodes.Add(code);
                    }
                }
            }

            uint[] primaryCodes = unicodeCodes.Distinct().ToArray();
            uint[] secondaryCodes = Array.Empty<uint>();

            // Create a characters merger (primary and secondary are the same font instance)
            var merger = HelpersFactory.GetFontCharactersMerger(ttfFont, ttfFont);
            TtfFont subsetFont = merger.MergeFonts(primaryCodes, secondaryCodes, "SubsetFont");

            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Original font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Subset created with {primaryCodes.Length} characters, saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
