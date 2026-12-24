using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Input CFF font path (used as a Type-1 equivalent for this demo)
            string inputPath = "samples/Montserrat-Regular.cff";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font using the correct FontDefinition constructor
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font cffFont = Font.Open(fontDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = cffFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract glyph identifiers
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            var reportLines = new List<string>();
            reportLines.Add($"Font Name: {ttfFont.FontName}");
            reportLines.Add($"Glyph Count: {ttfFont.NumGlyphs}");
            reportLines.Add("GlyphId\tUnicode");

            foreach (var gid in glyphIds)
            {
                string unicodeStr = "(unmapped)";
                if (ttfFont.Encoding != null)
                {
                    uint code = ttfFont.Encoding.GidToUnicode(gid);
                    if (code != 0)
                    {
                        try
                        {
                            unicodeStr = char.ConvertFromUtf32((int)code);
                        }
                        catch
                        {
                            unicodeStr = $"U+{code:X4}";
                        }
                    }
                }
                reportLines.Add($"{gid}\t{unicodeStr}");
            }

            // Prepare output path
            string outputPath = "output/type1_glyph_names_report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Write report
            File.WriteAllLines(outputPath, reportLines);

            // Summary
            Console.WriteLine($"Converted '{inputPath}' to TTF and wrote glyph report to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
