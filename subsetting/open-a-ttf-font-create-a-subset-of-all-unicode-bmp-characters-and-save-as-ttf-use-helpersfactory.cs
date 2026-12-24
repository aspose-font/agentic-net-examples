using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/MontserratSubset.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the source TrueType font
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font baseFont = Font.Open(fontDef);
            if (baseFont == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            if (baseFont is not TtfFont primaryTtf)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect all Unicode BMP code points that the font maps to
            GlyphId[] allGlyphIds = primaryTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var bmpCodes = new List<uint>();
            var encoding = primaryTtf.Encoding;
            if (encoding != null)
            {
                foreach (var gid in allGlyphIds)
                {
                    uint unicode = encoding.GidToUnicode(gid);
                    if (unicode != 0 && unicode <= 0xFFFF)
                    {
                        bmpCodes.Add(unicode);
                    }
                }
            }

            // Prepare merger
            var merger = HelpersFactory.GetFontCharactersMerger(primaryTtf, primaryTtf);
            if (merger == null)
            {
                Console.Error.WriteLine("Failed to obtain font characters merger.");
                Environment.ExitCode = 1;
                return;
            }

            // Merge with empty secondary set
            TtfFont subsetFont = merger.MergeFonts(bmpCodes.ToArray(), Array.Empty<uint>(), "MontserratSubset");
            if (subsetFont == null)
            {
                Console.Error.WriteLine("Font merging failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Save the subset font
            subsetFont.Save(outputPath);

            // Summary
            Console.WriteLine($"Created subset font '{subsetFont.FontName}' with {subsetFont.NumGlyphs} glyphs. Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
