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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/S_glyph.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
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

            // Obtain GlyphId for character 'S'
            GlyphId glyphId = null;
            if (font.Encoding != null)
            {
                glyphId = font.Encoding.DecodeToGid('S');
            }
            else
            {
                GlyphId[] ids = font.GetGlyphsForText("S");
                if (ids != null && ids.Length > 0)
                    glyphId = ids[0];
            }

            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph 'S' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get the glyph
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph 'S'.");
                Environment.ExitCode = 1;
                return;
            }

            using (var writer = new StreamWriter(outputPath))
            {
                if (glyph.Path == null || glyph.IsEmpty)
                {
                    writer.WriteLine("Empty glyph path.");
                }
                else
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo moveTo:
                                {
                                    int x = (int)Math.Round(moveTo.X);
                                    int y = (int)Math.Round(moveTo.Y);
                                    writer.WriteLine($"MoveTo {x} {y}");
                                    break;
                                }
                            case LineTo lineTo:
                                {
                                    int x = (int)Math.Round(lineTo.X);
                                    int y = (int)Math.Round(lineTo.Y);
                                    writer.WriteLine($"LineTo {x} {y}");
                                    break;
                                }
                            case CurveTo curveTo:
                                {
                                    int x1 = (int)Math.Round(curveTo.X1);
                                    int y1 = (int)Math.Round(curveTo.Y1);
                                    int x2 = (int)Math.Round(curveTo.X2);
                                    int y2 = (int)Math.Round(curveTo.Y2);
                                    int x3 = (int)Math.Round(curveTo.X3);
                                    int y3 = (int)Math.Round(curveTo.Y3);
                                    writer.WriteLine($"CurveTo {x1} {y1} {x2} {y2} {x3} {y3}");
                                    break;
                                }
                            case ClosePath:
                                {
                                    writer.WriteLine("ClosePath");
                                    break;
                                }
                            default:
                                {
                                    // Unknown segment type; ignore or note
                                    writer.WriteLine("UnknownSegment");
                                    break;
                                }
                        }
                    }
                }
            }

            Console.WriteLine($"Font: {font.FontName}, Glyph 'S' processed, output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
