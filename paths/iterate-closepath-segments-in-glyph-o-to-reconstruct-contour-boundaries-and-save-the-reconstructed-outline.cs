using System;
using System.IO;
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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/O_glyph_outline.txt";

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
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get glyph ID for character 'O'
            GlyphId[] glyphIds = font.GetGlyphsForText("O");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph for character 'O' not found.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId gid = glyphIds[0];
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Write outline data
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine($"Glyph ID: {gid}");
                writer.WriteLine($"IsEmpty: {glyph.IsEmpty}");
                writer.WriteLine();

                if (glyph.Path == null || glyph.IsEmpty)
                {
                    writer.WriteLine("The glyph has no path data.");
                }
                else
                {
                    var segments = glyph.Path.Segments;
                    int contourIndex = 0;
                    writer.WriteLine($"Total Segments: {segments.Count}");
                    writer.WriteLine();

                    foreach (var segment in segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                writer.WriteLine($"Contour {contourIndex}:");
                                writer.WriteLine($"  MoveTo {move.X} {move.Y}");
                                break;
                            case LineTo line:
                                writer.WriteLine($"  LineTo {line.X} {line.Y}");
                                break;
                            case CurveTo curve:
                                writer.WriteLine($"  CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                                break;
                            case ClosePath _:
                                writer.WriteLine($"  ClosePath");
                                writer.WriteLine();
                                contourIndex++;
                                break;
                            default:
                                writer.WriteLine($"  Unknown segment type: {segment.GetType().Name}");
                                break;
                        }
                    }
                }
            }

            Console.WriteLine($"Processed glyph 'O' from font '{font.FontName}'. Outline saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
