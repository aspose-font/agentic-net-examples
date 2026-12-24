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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/glyphs.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] allIds = font.GetAllGlyphIds();
            if (allIds == null)
                allIds = Array.Empty<GlyphId>();

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in allIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    writer.WriteLine($"Glyph {gid}:");

                    if (glyph == null || glyph.Path == null || glyph.Path.Segments == null || glyph.Path.Segments.Count == 0)
                    {
                        writer.WriteLine("  Empty");
                        continue;
                    }

                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                writer.WriteLine($"  M {move.X} {move.Y}");
                                break;
                            case LineTo line:
                                writer.WriteLine($"  L {line.X} {line.Y}");
                                break;
                            case CurveTo curve:
                                writer.WriteLine($"  C {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                                break;
                            case ClosePath:
                                writer.WriteLine("  Z");
                                break;
                            default:
                                // Unknown segment type; ignore or note
                                writer.WriteLine("  ?");
                                break;
                        }
                    }
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
