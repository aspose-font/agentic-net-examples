using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/ArabicSubset.ttf";

            // Verify primary input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Verify secondary input file exists
            if (!File.Exists(secondaryPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load primary TrueType font
            var fdPrimary = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font fontPrimary = Font.Open(fdPrimary);
            if (fontPrimary == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfPrimary = fontPrimary as TtfFont;
            if (ttfPrimary == null)
            {
                Console.Error.WriteLine("Primary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (must be distinct)
            var fdSecondary = new FontDefinition(FontType.TTF, "otf", new FileSystemStreamSource(secondaryPath));
            Font fontSecondary = Font.Open(fdSecondary);
            if (fontSecondary == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            var ttfSecondary = fontSecondary as TtfFont;
            if (ttfSecondary == null)
            {
                Console.Error.WriteLine("Secondary font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Build a string with Arabic Unicode block characters (U+0600..U+06FF)
            var sb = new StringBuilder();
            for (int cp = 0x0600; cp <= 0x06FF; cp++)
            {
                sb.Append(char.ConvertFromUtf32(cp));
            }
            string arabicChars = sb.ToString();

            // Get glyph IDs for Arabic characters present in the primary font
            GlyphId[] glyphIds = ttfPrimary.GetGlyphsForText(arabicChars) ?? Array.Empty<GlyphId>();

            // Convert glyph IDs to Unicode code points, filtering out unmapped glyphs and duplicates
            var unicodeSet = new HashSet<uint>();
            foreach (var gid in glyphIds)
            {
                if (ttfPrimary.Encoding != null)
                {
                    uint code = ttfPrimary.Encoding.GidToUnicode(gid);
                    if (code != 0)
                    {
                        unicodeSet.Add(code);
                    }
                }
            }
            uint[] arabicCharCodes = new uint[unicodeSet.Count];
            unicodeSet.CopyTo(arabicCharCodes);

            // Empty secondary character set
            uint[] emptyCharCodes = Array.Empty<uint>();

            // Create merger and generate subset font
            var merger = HelpersFactory.GetFontCharactersMerger(ttfPrimary, ttfSecondary);
            Font subsetBase = merger.MergeFonts(arabicCharCodes, emptyCharCodes, "ArabicSubset");
            var subsetFont = subsetBase as TtfFont;
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font as TTF
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Subset font created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
