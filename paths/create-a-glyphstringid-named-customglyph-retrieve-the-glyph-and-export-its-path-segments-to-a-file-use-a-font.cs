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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/customGlyph.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Create a GlyphStringId instance named 'customGlyph' targeting a known glyph name.
            GlyphStringId customGlyph = new GlyphStringId("A");

            Glyph glyph = font.GetGlyphById(customGlyph);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found: {customGlyph.Value}");
                Environment.ExitCode = 1;
                return;
            }

            var lines = new List<string>();
            var path = glyph.Path;
            if (path == null || path.Segments == null || path.Segments.Count == 0)
            {
                lines.Add($"# Glyph '{customGlyph.Value}' has no outline data.");
            }
            else
            {
                foreach (var segment in path.Segments)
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
                            lines.Add($"# Unknown segment type: {segment.GetType().Name}");
                            break;
                    }
                }
            }

            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Font: {font.FontName}, Glyph '{customGlyph.Value}' exported to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
