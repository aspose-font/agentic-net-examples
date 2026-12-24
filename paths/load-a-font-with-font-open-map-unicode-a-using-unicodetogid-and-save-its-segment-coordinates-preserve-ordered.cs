using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;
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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/A_glyph.txt";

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
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Map Unicode 'A' to a glyph ID
            uint unicodeA = 'A';
            GlyphId gid = font.Encoding?.UnicodeToGid(unicodeA);
            if (gid == null)
            {
                Console.Error.WriteLine("Glyph for character 'A' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph for ID.");
                Environment.ExitCode = 1;
                return;
            }

            // Write segment data
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Glyph ID: {gid}");
                writer.WriteLine($"IsEmpty: {glyph.IsEmpty}");
                if (glyph.Path == null || glyph.Path.Segments.Count == 0)
                {
                    writer.WriteLine("No path data (empty glyph).");
                }
                else
                {
                    var segments = glyph.Path.Segments;
                    writer.WriteLine($"Segment count: {segments.Count}");
                    foreach (var segment in segments)
                    {
                        switch (segment)
                        {
                            case MoveTo moveTo:
                                writer.WriteLine($"MoveTo {moveTo.X} {moveTo.Y}");
                                break;
                            case LineTo lineTo:
                                writer.WriteLine($"LineTo {lineTo.X} {lineTo.Y}");
                                break;
                            case CurveTo curveTo:
                                writer.WriteLine($"CurveTo {curveTo.X1} {curveTo.Y1} {curveTo.X2} {curveTo.Y2} {curveTo.X3} {curveTo.Y3}");
                                break;
                            case ClosePath _:
                                writer.WriteLine("ClosePath");
                                break;
                            default:
                                writer.WriteLine("Unknown segment type");
                                break;
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Glyph 'A' ID: {gid}");
            Console.WriteLine($"Segment data written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
