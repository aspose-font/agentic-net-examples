using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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

            // Load primary font
            var primaryDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font primaryFontBase = Font.Open(primaryDef);
            if (primaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open primary font.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryFont = primaryFontBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine("Primary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (a separate instance of the same file)
            var secondaryDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font secondaryFontBase = Font.Open(secondaryDef);
            if (secondaryFontBase == null)
            {
                Console.Error.WriteLine("Failed to open secondary font.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont secondaryFont = secondaryFontBase as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine("Secondary font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // First subsetting: select characters "Hello 123"
            string firstText = "Hello 123";
            GlyphId[] firstGlyphIds = primaryFont.GetGlyphsForText(firstText);
            List<uint> firstCharCodes = new List<uint>();
            if (primaryFont.Encoding != null)
            {
                foreach (var gid in firstGlyphIds)
                {
                    uint code = primaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        firstCharCodes.Add(code);
                }
            }
            else
            {
                foreach (char c in firstText)
                    firstCharCodes.Add(c);
            }
            uint[] primaryCharCodes = firstCharCodes.Distinct().ToArray();
            uint[] secondaryCharCodes = new uint[0];

            // Merge (subset) using HelpersFactory
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);
            Font mergedBase = merger.MergeFonts(primaryCharCodes, secondaryCharCodes, "SubsetFont");
            if (mergedBase == null)
            {
                Console.Error.WriteLine("Merging fonts failed.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont mergedFont = mergedBase as TtfFont;
            if (mergedFont == null)
            {
                Console.Error.WriteLine("Merged font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Second subsetting: keep only characters "ABC"
            uint[] secondCharCodes = new uint[] { (uint)'A', (uint)'B', (uint)'C' };
            Font finalBase = mergedFont.Convert(FontType.TTF, secondCharCodes);
            if (finalBase == null)
            {
                Console.Error.WriteLine("Second subsetting (Convert) failed.");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont finalFont = finalBase as TtfFont;
            if (finalFont == null)
            {
                Console.Error.WriteLine("Final font is not a TTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the final subset font
            finalFont.Save(outputPath);

            // Summary output
            Console.WriteLine($"Created subset font: {finalFont.FontName} ({finalFont.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
