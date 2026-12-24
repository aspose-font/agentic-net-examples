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
        // Hard‑coded paths
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/subset.ttf";

        // Input file existence check
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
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

            // Collect glyphs for Unicode range U+1F600‑U+1F64F that actually exist in the font
            var glyphIds = new List<GlyphId>();
            for (uint code = 0x1F600; code <= 0x1F64F; code++)
            {
                string ch = char.ConvertFromUtf32((int)code);
                GlyphId[] ids = ttfPrimary.GetGlyphsForText(ch);
                if (ids != null && ids.Length > 0)
                {
                    foreach (var gid in ids)
                    {
                        if (!glyphIds.Contains(gid))
                            glyphIds.Add(gid);
                    }
                }
            }

            if (glyphIds.Count == 0)
            {
                Console.Error.WriteLine("No glyphs found in the specified Unicode range.");
                Environment.ExitCode = 1;
                return;
            }

            // Create merger and produce subset font
            var merger = HelpersFactory.GetFontCharactersMerger(ttfPrimary, ttfSecondary);
            TtfFont subsetFont = merger.MergeFonts(glyphIds.ToArray(), new GlyphId[0], "SubsetFont");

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
