using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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
            string primaryPath = "samples/Montserrat-Regular.ttf";
            string secondaryPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/subset.ttf";

            // Verify primary input file exists
            if (!File.Exists(primaryPath))
            {
                Console.Error.WriteLine($"File not found: {primaryPath}");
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
            Font primaryBase = Font.Open(FontType.TTF, new FileSystemStreamSource(primaryPath));
            if (primaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open primary font: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            TtfFont primaryFont = primaryBase as TtfFont;
            if (primaryFont == null)
            {
                Console.Error.WriteLine($"Primary font is not a TrueType font: {primaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load secondary font (OTF) and convert to TTF
            Font secondaryBase = Font.Open(FontType.OTF, new FileSystemStreamSource(secondaryPath));
            if (secondaryBase == null)
            {
                Console.Error.WriteLine($"Failed to open secondary font: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }
            Font converted = secondaryBase.Convert(FontType.TTF);
            TtfFont secondaryFont = converted as TtfFont;
            if (secondaryFont == null)
            {
                Console.Error.WriteLine($"Secondary font conversion to TTF failed: {secondaryPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text to subset
            string sampleText = "Hello, World! 123";

            // Get glyph IDs for the sample text from the primary font
            GlyphId[] primaryGlyphs = primaryFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();

            // Convert glyph IDs to Unicode code points, removing duplicates and unmapped entries
            var charCodeSet = new HashSet<uint>();
            if (primaryFont.Encoding != null)
            {
                foreach (var gid in primaryGlyphs)
                {
                    uint code = primaryFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                        charCodeSet.Add(code);
                }
            }

            uint[] primaryCharCodes = charCodeSet.ToArray();

            // Detect missing characters
            var distinctChars = new HashSet<char>(sampleText);
            if (primaryCharCodes.Length < distinctChars.Count)
            {
                Console.Error.WriteLine("Warning: Some characters in the sample text are not present in the source font.");
            }

            // Empty secondary character selection
            uint[] secondaryCharCodes = Array.Empty<uint>();

            // Create merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryFont, secondaryFont);

            // Merge fonts (create subset)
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
            Console.WriteLine($"Subset font created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
