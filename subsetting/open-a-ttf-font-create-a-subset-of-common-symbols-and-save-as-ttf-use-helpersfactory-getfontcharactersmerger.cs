using System;
using System.IO;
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
            // Hard‑coded paths
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/subset.ttf";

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

            // Load primary TTF font
            var primaryDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(primaryPath)));
            Font primaryFontBase = Font.Open(primaryDef);
            if (primaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var primaryTtf = primaryFontBase as TtfFont;
            if (primaryTtf == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary OTF font and convert to TTF
            var secondaryDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(secondaryPath)));
            Font secondaryFontBase = Font.Open(secondaryDef);
            if (secondaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            Font secondaryConverted = secondaryFontBase.Convert(FontType.TTF);
            var secondaryTtf = secondaryConverted as TtfFont;
            if (secondaryTtf == null)
            {
                Console.Error.WriteLine("Secondary font conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to keep in the subset
            string subsetChars = "@#$%";
            GlyphId[] primaryGlyphs = primaryTtf.GetGlyphsForText(subsetChars);

            // Detect missing characters
            var missing = new System.Collections.Generic.List<char>();
            foreach (char ch in subsetChars)
            {
                GlyphId[] g = primaryTtf.GetGlyphsForText(ch.ToString());
                if (g == null || g.Length == 0)
                    missing.Add(ch);
            }
            if (missing.Count > 0)
            {
                Console.Error.WriteLine($"Warning: missing glyphs for characters: {string.Join(", ", missing)}");
            }

            // Create merger and build subset font
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            var subsetFont = merger.MergeFonts(primaryGlyphs, new GlyphId[0], "SubsetFont");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Subset font saved to: {outputPath}");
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
