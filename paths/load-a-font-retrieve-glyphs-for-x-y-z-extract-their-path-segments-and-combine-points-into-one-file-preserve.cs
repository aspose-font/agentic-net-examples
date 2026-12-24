using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;
using Aspose.Font.Renderers;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyphs.txt";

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
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to process
            string chars = "xyz";

            // Get glyph identifiers for the characters
            GlyphId[] glyphIds = font.GetGlyphsForText(chars);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            using (var writer = new StreamWriter(outputPath))
            {
                for (int i = 0; i < chars.Length; i++)
                {
                    char ch = chars[i];
                    GlyphId gid = i < glyphIds.Length ? glyphIds[i] : null;

                    writer.WriteLine($"Glyph '{ch}':");
                    if (gid == null)
                    {
                        writer.WriteLine("  (missing glyph)");
                        continue;
                    }

                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        writer.WriteLine("  (glyph could not be retrieved)");
                        continue;
                    }

                    if (glyph.IsEmpty || glyph.Path == null)
                    {
                        writer.WriteLine("  (empty path)");
                        continue;
                    }

                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                writer.WriteLine($"  MoveTo {move.X} {move.Y}");
                                break;
                            case LineTo line:
                                writer.WriteLine($"  LineTo {line.X} {line.Y}");
                                break;
                            case CurveTo curve:
                                writer.WriteLine($"  CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                                break;
                            case ClosePath:
                                writer.WriteLine("  ClosePath");
                                break;
                            default:
                                writer.WriteLine("  (unknown segment)");
                                break;
                        }
                    }

                    writer.WriteLine(); // Blank line between glyphs
                }
            }

            Console.WriteLine($"Processed glyphs for characters: {chars}. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
