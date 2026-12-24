using System;
using System.IO;
using System.Collections.Generic;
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
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/B_glyph_segments.txt";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph for character 'B'
            GlyphId gid = font.Encoding.DecodeToGid('B');
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph 'B' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect path segment information
            var lines = new List<string>();
            if (glyph.Path != null && !glyph.IsEmpty)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            lines.Add($"MoveTo {move.X} {move.Y}");
                            break;
                        case LineTo line:
                            lines.Add($"LineTo {line.X} {line.Y}");
                            break;
                        case CurveTo curve:
                            lines.Add($"CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                            break;
                        case ClosePath:
                            lines.Add("ClosePath");
                            break;
                        default:
                            // Unknown segment type; ignore
                            break;
                    }
                }
            }
            else
            {
                lines.Add("No outline data for glyph 'B'.");
            }

            // Write the collected data to the output file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"Processed glyph 'B' from font '{font.FontName}' ({font.NumGlyphs} glyphs).");
            Console.WriteLine($"Wrote {lines.Count} lines to {outputPath}.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
