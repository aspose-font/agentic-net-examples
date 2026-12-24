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
            // Hard‑coded paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/DigitsSubset.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load primary font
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

            // Load secondary font (a separate instance of the same file)
            var fdSecondary = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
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

            // Determine glyphs for digits 0‑9
            string digits = "0123456789";
            var digitGlyphs = new List<GlyphId>();
            var missingDigits = new List<char>();

            foreach (char ch in digits)
            {
                GlyphId[] ids = ttfPrimary.GetGlyphsForText(ch.ToString());
                if (ids != null && ids.Length > 0)
                {
                    digitGlyphs.Add(ids[0]);
                }
                else
                {
                    missingDigits.Add(ch);
                }
            }

            if (missingDigits.Count > 0)
            {
                Console.Error.WriteLine("Missing glyphs for characters: " + string.Join(", ", missingDigits));
                // Continue with the glyphs that are present
            }

            // Create merger and generate subset
            var merger = HelpersFactory.GetFontCharactersMerger(ttfPrimary, ttfSecondary);
            TtfFont subsetFont = merger.MergeFonts(digitGlyphs.ToArray(), new GlyphId[0], "DigitsSubset");

            if (subsetFont == null)
            {
                Console.Error.WriteLine("Failed to create subset font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save subset font
            subsetFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Source font: {ttfPrimary.FontName} ({ttfPrimary.NumGlyphs} glyphs)");
            Console.WriteLine($"Subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
