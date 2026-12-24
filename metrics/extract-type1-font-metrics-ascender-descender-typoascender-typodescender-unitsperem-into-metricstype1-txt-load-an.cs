using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/MetricsType1.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF (Type1‑like) font
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Extract metrics
            var metrics = font.Metrics;

            var sb = new StringBuilder();
            sb.AppendLine($"Font Name: {font.FontName}");
            sb.AppendLine($"Glyph Count: {font.NumGlyphs}");
            sb.AppendLine($"Ascender: {metrics.Ascender}");
            sb.AppendLine($"Descender: {metrics.Descender}");
            sb.AppendLine($"TypoAscender: {metrics.TypoAscender}");
            sb.AppendLine($"TypoDescender: {metrics.TypoDescender}");
            sb.AppendLine($"UnitsPerEM: {metrics.UnitsPerEM}");

            // Simple glyph presence check for sample text
            string sampleText = "ABC";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            int missingGlyphs = 0;
            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    missingGlyphs++;
                }
            }
            sb.AppendLine($"Missing glyphs in sample text \"{sampleText}\": {missingGlyphs}");

            // Write report
            File.WriteAllText(outputPath, sb.ToString());

            // Summary
            Console.WriteLine($"Processed font '{font.FontName}' ({font.NumGlyphs} glyphs). Metrics written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
