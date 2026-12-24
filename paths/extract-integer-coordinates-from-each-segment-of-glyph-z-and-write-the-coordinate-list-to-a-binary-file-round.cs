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
        const string outputPath = "output/Z_glyph.bin";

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

            GlyphId[] glyphIds = font.GetGlyphsForText("Z");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph 'Z' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId gid = glyphIds[0];
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Unable to retrieve glyph 'Z'.");
                Environment.ExitCode = 1;
                return;
            }

            var path = glyph.Path;
            if (path == null || path.Segments == null)
            {
                Console.Error.WriteLine("Glyph 'Z' has no path data.");
                Environment.ExitCode = 1;
                return;
            }

            int segmentCount = 0;
            using (var writer = new BinaryWriter(File.Open(outputPath, FileMode.Create)))
            {
                foreach (var segment in path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo moveTo:
                            writer.Write((byte)0);
                            writer.Write((int)Math.Round(moveTo.X));
                            writer.Write((int)Math.Round(moveTo.Y));
                            segmentCount++;
                            break;
                        case LineTo lineTo:
                            writer.Write((byte)1);
                            writer.Write((int)Math.Round(lineTo.X));
                            writer.Write((int)Math.Round(lineTo.Y));
                            segmentCount++;
                            break;
                        case CurveTo curveTo:
                            writer.Write((byte)2);
                            writer.Write((int)Math.Round(curveTo.X1));
                            writer.Write((int)Math.Round(curveTo.Y1));
                            writer.Write((int)Math.Round(curveTo.X2));
                            writer.Write((int)Math.Round(curveTo.Y2));
                            writer.Write((int)Math.Round(curveTo.X3));
                            writer.Write((int)Math.Round(curveTo.Y3));
                            segmentCount++;
                            break;
                        case ClosePath:
                            writer.Write((byte)3);
                            segmentCount++;
                            break;
                        default:
                            // Unknown segment type; ignore.
                            break;
                    }
                }
            }

            Console.WriteLine($"Processed glyph 'Z' from font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
            Console.WriteLine($"Wrote {segmentCount} segments to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
