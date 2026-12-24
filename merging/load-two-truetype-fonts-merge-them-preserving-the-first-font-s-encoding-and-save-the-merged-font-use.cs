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
            // Hard‑coded paths
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/merged.ttf";

            // Input file existence checks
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

            // Load primary font (TrueType)
            var primaryDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(primaryPath));
            Font primaryBase = Font.Open(primaryDef);
            if (primaryBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            var primaryFont = primaryBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Primary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (OpenType)
            var secondaryDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(secondaryPath));
            Font secondaryBase = Font.Open(secondaryDef);
            if (secondaryBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            var secondaryFont = secondaryBase as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Secondary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] primaryGlyphIds = primaryFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            GlyphId[] secondaryGlyphIds = secondaryFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Build filtered primary glyph list with unique, non‑zero Unicode code points
            var primaryEncoding = primaryFont.Encoding;
            var primaryFiltered = new List<GlyphId>();
            var usedCodes = new HashSet<uint>();
            if (primaryEncoding != null)
            {
                foreach (var gid in primaryGlyphIds)
                {
                    uint code = primaryEncoding.GidToUnicode(gid);
                    if (code == 0) continue; // skip .notdef
                    if (usedCodes.Add(code))
                    {
                        primaryFiltered.Add(gid);
                    }
                }
            }
            else
            {
                // If no encoding, fall back to using all glyphs (unlikely for TTF)
                primaryFiltered.AddRange(primaryGlyphIds);
            }

            // Filter secondary glyphs to avoid duplicate Unicode code points
            var secondaryEncoding = secondaryFont.Encoding;
            var filteredSecondary = new List<GlyphId>();
            if (secondaryEncoding != null)
            {
                foreach (var gid in secondaryGlyphIds)
                {
                    uint code = secondaryEncoding.GidToUnicode(gid);
                    if (code == 0) continue; // skip .notdef
                    if (!usedCodes.Contains(code))
                    {
                        filteredSecondary.Add(gid);
                        usedCodes.Add(code);
                    }
                }
            }
            else
            {
                filteredSecondary.AddRange(secondaryGlyphIds);
            }

            // Merge fonts
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            var mergedFont = merger.MergeFonts(primaryFiltered.ToArray(), filteredSecondary.ToArray(), "MergedFont") as TtfFont;
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save merged font as TTF
            mergedFont.Save(outputPath);

            // Summary output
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
