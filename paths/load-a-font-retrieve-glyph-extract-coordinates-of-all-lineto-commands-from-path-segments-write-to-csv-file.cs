using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyph_line_to.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character to obtain a glyph (e.g., 'A')
            string sampleText = "A";
            GlyphId[] glyphIds = font.GetGlyphsForText(sampleText);
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine($"No glyphs found for text \"{sampleText}\".");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId glyphId = glyphIds[0];
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for ID {glyphId}.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV writer
            using (var writer = new StreamWriter(outputPath))
            {
                // Header
                writer.WriteLine("SegmentType,X1,Y1,X2,Y2,X3,Y3");

                // Guard against null or empty path
                var segmentPath = glyph.Path;
                if (segmentPath != null && segmentPath.Segments != null)
                {
                    foreach (var segment in segmentPath.Segments)
                    {
                        if (segment is MoveTo move)
                        {
                            writer.WriteLine($"MoveTo,{move.X},{move.Y},,,");
                        }
                        else if (segment is LineTo line)
                        {
                            writer.WriteLine($"LineTo,{line.X},{line.Y},,,");
                        }
                        else if (segment is CurveTo curve)
                        {
                            writer.WriteLine($"CurveTo,{curve.X1},{curve.Y1},{curve.X2},{curve.Y2},{curve.X3},{curve.Y3}");
                        }
                        else if (segment is ClosePath)
                        {
                            writer.WriteLine("ClosePath,,,,,,");
                        }
                        else
                        {
                            // Unknown segment type – write placeholder
                            writer.WriteLine("Unknown,,,,,,");
                        }
                    }
                }
                else
                {
                    // No path data – write a comment line
                    writer.WriteLine("# Glyph has no outline data");
                }
            }

            // Summary output
            Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) – processed glyph ID {glyphId} to \"{outputPath}\"");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
