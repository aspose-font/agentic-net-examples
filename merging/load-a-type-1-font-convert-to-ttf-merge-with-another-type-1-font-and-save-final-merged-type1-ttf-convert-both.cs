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
            // Input and output paths (hardcoded)
            string primaryPath = "samples/Montserrat-Regular.cff";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/final_merged_type1.ttf";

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

            // Load primary font (CFF used as stand‑in for Type‑1)
            var primaryDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(primaryPath));
            Font primaryFont = Font.Open(primaryDef);
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (OTF used as stand‑in for Type‑1)
            var secondaryDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(secondaryPath));
            Font secondaryFont = Font.Open(secondaryDef);
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert both fonts to TTF
            Font primaryTtfBase = primaryFont.Convert(FontType.TTF);
            Font secondaryTtfBase = secondaryFont.Convert(FontType.TTF);
            if (primaryTtfBase == null || secondaryTtfBase == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            TtfFont primaryTtf = primaryTtfBase as TtfFont;
            TtfFont secondaryTtf = secondaryTtfBase as TtfFont;
            if (primaryTtf == null || secondaryTtf == null)
            {
                Console.Error.WriteLine("Converted fonts are not TTF.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather Unicode code points from primary font
            GlyphId[] primaryGlyphIds = primaryTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            HashSet<uint> primaryCodes = new HashSet<uint>();
            if (primaryTtf.Encoding != null)
            {
                foreach (var gid in primaryGlyphIds)
                {
                    uint code = primaryTtf.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        primaryCodes.Add(code);
                }
            }

            // Gather Unicode code points from secondary font that are not in primary
            GlyphId[] secondaryGlyphIds = secondaryTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            List<uint> secondaryCodes = new List<uint>();
            if (secondaryTtf.Encoding != null)
            {
                foreach (var gid in secondaryGlyphIds)
                {
                    uint code = secondaryTtf.Encoding.GidToUnicode(gid);
                    if (code != 0 && !primaryCodes.Contains(code))
                        secondaryCodes.Add(code);
                }
            }

            // Merge fonts using HelpersFactory
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, secondaryTtf);
            TtfFont mergedFont = merger.MergeFonts(
                primaryCodes.Count > 0 ? new List<uint>(primaryCodes).ToArray() : Array.Empty<uint>(),
                secondaryCodes.ToArray(),
                "MergedFont");

            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save merged font
            using (FileStream outStream = File.Create(outputPath))
            {
                mergedFont.Save(outStream);
            }

            // Summary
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
