using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string ttfInputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/merged_final_woff.ttf";

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(ttfInputPath))
            {
                Console.Error.WriteLine($"File not found: {ttfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load WOFF font and convert to TTF
            var woffDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath)));
            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }
            Font convertedWoff = woffFont.Convert(FontType.TTF);
            if (convertedWoff == null)
            {
                Console.Error.WriteLine("Failed to convert WOFF to TTF.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryTtf = convertedWoff as TtfFont;
            if (primaryTtf == null)
            {
                Console.Error.WriteLine("Converted WOFF is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary TTF font
            var ttfDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(ttfInputPath)));
            Font ttfFont = Font.Open(ttfDef);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary TTF font.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont secondaryTtf = ttfFont as TtfFont;
            if (secondaryTtf == null)
            {
                Console.Error.WriteLine("Secondary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather Unicode code points from primary font
            HashSet<uint> primaryCodes = new HashSet<uint>();
            GlyphId[] primaryGlyphIds = primaryTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            if (primaryTtf.Encoding != null)
            {
                foreach (var gid in primaryGlyphIds)
                {
                    uint code = primaryTtf.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        primaryCodes.Add(code);
                }
            }

            // Gather Unicode code points from secondary font, excluding duplicates
            List<uint> secondaryCodes = new List<uint>();
            GlyphId[] secondaryGlyphIds = secondaryTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            if (secondaryTtf.Encoding != null)
            {
                foreach (var gid in secondaryGlyphIds)
                {
                    uint code = secondaryTtf.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code))
                        secondaryCodes.Add(code);
                }
            }

            // Create merger
            IFontCharactersMerger merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge fonts
            TtfFont mergedFont = merger.MergeFonts(
                new List<uint>(primaryCodes).ToArray(),
                secondaryCodes.ToArray(),
                "MergedFont") as TtfFont;

            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save merged font as TTF
            using (FileStream outStream = File.Create(outputPath))
            {
                mergedFont.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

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
