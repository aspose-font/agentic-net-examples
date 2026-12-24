using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/C_glyph_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with correct extension
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get GlyphId for character 'C'
            GlyphId gid = font.Encoding.DecodeToGid('C');
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph for character 'C' not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Check glyph parsing state (treat ParsedWithErrors as failure)
            if (glyph.State == GlyphState.ParsedWithErrors)
            {
                Console.Error.WriteLine("Glyph 'C' could not be parsed successfully (ParsedWithErrors).");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare report lines
            var reportLines = new List<string>();
            reportLines.Add($"Glyph 'C' (GlyphId: {gid})");
            reportLines.Add($"State: {glyph.State}");
            reportLines.Add($"IsEmpty: {glyph.IsEmpty}");
            reportLines.Add($"Number of Path Segments: {(glyph.Path?.Segments?.Count ?? 0)}");
            reportLines.Add("Segments:");

            if (glyph.Path != null && !glyph.IsEmpty && glyph.Path.Segments != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo moveTo:
                            reportLines.Add($"  MoveTo ({moveTo.X}, {moveTo.Y})");
                            break;
                        case LineTo lineTo:
                            reportLines.Add($"  LineTo ({lineTo.X}, {lineTo.Y})");
                            break;
                        case CurveTo curveTo:
                            reportLines.Add($"  CurveTo ({curveTo.X1}, {curveTo.Y1}) ({curveTo.X2}, {curveTo.Y2}) ({curveTo.X3}, {curveTo.Y3})");
                            break;
                        case ClosePath:
                            reportLines.Add("  ClosePath");
                            break;
                        default:
                            reportLines.Add("  Unknown segment type");
                            break;
                    }
                }
            }
            else
            {
                reportLines.Add("  (No path data available for this glyph)");
            }

            // Write report to file
            File.WriteAllLines(outputPath, reportLines);

            // Summary output
            Console.WriteLine($"Processed glyph 'C' from '{inputPath}'. Report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
