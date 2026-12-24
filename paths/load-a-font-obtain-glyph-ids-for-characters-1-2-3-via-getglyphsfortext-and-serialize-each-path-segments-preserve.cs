using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main(string[] args)
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/glyph_report.txt";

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
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare report
            var sb = new StringBuilder();
            sb.AppendLine($"Font: {font.FontName}");
            sb.AppendLine($"Glyph count: {font.NumGlyphs}");
            sb.AppendLine();

            // Get glyph IDs for characters '1', '2', '3'
            string text = "123";
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                GlyphId gid = i < glyphIds.Length ? glyphIds[i] : null;
                sb.AppendLine($"Character '{ch}':");
                if (gid == null)
                {
                    sb.AppendLine("  Glyph not found.");
                    continue;
                }

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    sb.AppendLine("  Glyph object is null.");
                    continue;
                }

                var path = glyph.Path;
                if (path == null || path.Segments == null || path.Segments.Count == 0)
                {
                    sb.AppendLine("  Empty path.");
                    continue;
                }

                sb.AppendLine("  Path segments:");
                foreach (var segment in path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            sb.AppendLine($"    MoveTo {move.X} {move.Y}");
                            break;
                        case LineTo line:
                            sb.AppendLine($"    LineTo {line.X} {line.Y}");
                            break;
                        case CurveTo curve:
                            sb.AppendLine($"    CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                            break;
                        case ClosePath:
                            sb.AppendLine("    ClosePath");
                            break;
                        default:
                            sb.AppendLine("    Unknown segment type");
                            break;
                    }
                }
                sb.AppendLine();
            }

            // Write report to file
            File.WriteAllText(outputPath, sb.ToString());

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Report written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
