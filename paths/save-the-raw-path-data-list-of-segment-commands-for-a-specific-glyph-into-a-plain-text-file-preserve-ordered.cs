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
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/glyph_A.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            char character = 'A';
            GlyphId glyphId = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for character '{character}'.");
                Environment.ExitCode = 1;
                return;
            }

            var lines = new List<string>();
            lines.Add($"GlyphId: {glyphId}");
            lines.Add($"IsEmpty: {glyph.IsEmpty}");

            if (glyph.Path != null && glyph.Path.Segments != null && glyph.Path.Segments.Count > 0)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo moveTo:
                            lines.Add($"MoveTo {moveTo.X} {moveTo.Y}");
                            break;
                        case LineTo lineTo:
                            lines.Add($"LineTo {lineTo.X} {lineTo.Y}");
                            break;
                        case CurveTo curveTo:
                            lines.Add($"CurveTo {curveTo.X1} {curveTo.Y1} {curveTo.X2} {curveTo.Y2} {curveTo.X3} {curveTo.Y3}");
                            break;
                        case ClosePath _:
                            lines.Add("ClosePath");
                            break;
                        default:
                            lines.Add($"UnknownSegment {segment.GetType().Name}");
                            break;
                    }
                }
            }
            else
            {
                lines.Add("No path data (empty glyph).");
            }

            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Saved glyph '{character}' path data to {outputPath}. GlyphId={glyphId}, Segments={lines.Count - 2}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
