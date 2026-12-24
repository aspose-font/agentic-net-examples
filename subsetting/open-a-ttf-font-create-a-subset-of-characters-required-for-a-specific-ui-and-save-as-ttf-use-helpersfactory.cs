using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/subset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font twice (two distinct instances)
            Font primaryFont = Font.Open(FontType.TTF, new FileSystemStreamSource(inputPath));
            Font secondaryFont = Font.Open(FontType.TTF, new FileSystemStreamSource(inputPath));

            if (primaryFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (secondaryFont == null)
            {
                Console.Error.WriteLine($"Failed to open secondary font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont for the merger
            TtfFont ttfPrimary = primaryFont as TtfFont;
            TtfFont ttfSecondary = secondaryFont as TtfFont;

            if (ttfPrimary == null || ttfSecondary == null)
            {
                Console.Error.WriteLine("Loaded fonts are not TrueType fonts.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters required for the UI (explicit literal)
            string uiText = "Hello, World! 2023";

            // Determine which Unicode code points are actually present in the primary font
            GlyphId[] glyphIds = ttfPrimary.GetGlyphsForText(uiText);
            var presentCodes = new HashSet<uint>();

            if (ttfPrimary.Encoding != null)
            {
                foreach (var gid in glyphIds)
                {
                    uint code = ttfPrimary.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        presentCodes.Add(code);
                }
            }

            uint[] primaryCharCodes = presentCodes.ToArray();
            uint[] secondaryCharCodes = Array.Empty<uint>();

            // Create the merger and produce the subset font
            var merger = HelpersFactory.GetFontCharactersMerger(ttfPrimary, ttfSecondary);
            TtfFont subsetFont = merger.MergeFonts(primaryCharCodes, secondaryCharCodes, "SubsetFont");

            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font saved: {outputPath}");
            Console.WriteLine($"Font name: {subsetFont.FontName}");
            Console.WriteLine($"Glyph count: {subsetFont.NumGlyphs}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
