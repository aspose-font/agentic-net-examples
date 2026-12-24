using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/dot_path.txt";

        try
        {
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

            // Obtain the glyph for the '.' character (commonly named "dot")
            GlyphId[] glyphIds = font.GetGlyphsForText(".");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph for '.' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId targetId = glyphIds[0];
            Glyph glyph = font.GetGlyphById(targetId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve the glyph object.");
                Environment.ExitCode = 1;
                return;
            }

            bool isEmpty = glyph.IsEmpty;
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"GlyphId: {targetId}");
                writer.WriteLine($"IsEmpty: {isEmpty}");
                if (!isEmpty && glyph.Path != null && glyph.Path.Segments != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        if (segment == null) continue;

                        switch (segment)
                        {
                            case Aspose.Font.RenderingPath.MoveTo moveTo:
                                writer.WriteLine($"MoveTo {moveTo.X} {moveTo.Y}");
                                break;
                            case Aspose.Font.RenderingPath.LineTo lineTo:
                                writer.WriteLine($"LineTo {lineTo.X} {lineTo.Y}");
                                break;
                            case Aspose.Font.RenderingPath.CurveTo curveTo:
                                writer.WriteLine($"CurveTo {curveTo.X1} {curveTo.Y1} {curveTo.X2} {curveTo.Y2} {curveTo.X3} {curveTo.Y3}");
                                break;
                            case Aspose.Font.RenderingPath.ClosePath:
                                writer.WriteLine("ClosePath");
                                break;
                            default:
                                // Unknown segment type; ignore
                                break;
                        }
                    }
                }
                else
                {
                    writer.WriteLine("No outline data.");
                }
            }

            Console.WriteLine($"Processed glyph '.' (dot). Empty: {isEmpty}. Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
