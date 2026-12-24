using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/glyphs.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            var sb = new StringBuilder();
            sb.AppendLine("GlyphId,Command,X,Y,X1,Y1,X2,Y2,X3,Y3");

            foreach (var gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                    continue;

                var path = glyph.Path;
                if (path == null || path.Segments == null)
                    continue;

                foreach (var segment in path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            sb.AppendLine($"{gid},MoveTo,{move.X},{move.Y},,,,,");
                            break;
                        case LineTo line:
                            sb.AppendLine($"{gid},LineTo,{line.X},{line.Y},,,,,");
                            break;
                        case CurveTo curve:
                            sb.AppendLine($"{gid},CurveTo,,,,{curve.X1},{curve.Y1},{curve.X2},{curve.Y2},{curve.X3},{curve.Y3}");
                            break;
                        case ClosePath _:
                            sb.AppendLine($"{gid},ClosePath,,,,,,,,");
                            break;
                        default:
                            // Unknown segment type; ignore.
                            break;
                    }
                }
            }

            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Processed {glyphIds.Length} glyphs from \"{font.FontName}\", output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
