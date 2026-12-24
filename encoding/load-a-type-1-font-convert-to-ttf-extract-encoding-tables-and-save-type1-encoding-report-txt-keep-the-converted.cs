using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/type1_encoding_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF (treated as Type‑1 for this task) font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font sourceFont = Font.Open(fontDef);
            if (sourceFont == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = sourceFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Font conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Build encoding report
            var reportLines = new System.Text.StringBuilder();
            reportLines.AppendLine($"Encoding report for font \"{sourceFont.FontName}\" (converted to TTF)");
            reportLines.AppendLine($"Number of glyphs: {ttfFont.NumGlyphs}");
            reportLines.AppendLine("GlyphId\tUnicode");
            foreach (GlyphId gid in ttfFont.GetAllGlyphIds())
            {
                // Numeric glyph identifier
                uint glyphNumber = gid.ToGlyphUInt32Id().Value;

                // Unicode code point (0 means missing/notdef)
                uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                string unicodeStr = unicode == 0 ? "notdef" : $"U+{unicode:X4}";
                reportLines.AppendLine($"{glyphNumber}\t{unicodeStr}");
            }

            // Write report to file
            File.WriteAllText(outputPath, reportLines.ToString());

            // Summary output
            Console.WriteLine($"Converted \"{sourceFont.FontName}\" to TTF ({ttfFont.NumGlyphs} glyphs).");
            Console.WriteLine($"Encoding report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
