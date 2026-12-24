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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/Glyph_G.txt";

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

            // Get glyph ID(s) for character 'G'
            GlyphId[] glyphIds = font.GetGlyphsForText("G");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph for character 'G' not found.");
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

            // Prepare output lines
            var lines = new List<string>();
            lines.Add($"GlyphId: {gid}");

            if (glyph.Path != null && glyph.Path.Segments != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    if (segment == null) continue;

                    switch (segment)
                    {
                        case MoveTo m:
                            lines.Add($"MoveTo {m.X} {m.Y}");
                            break;
                        case LineTo l:
                            lines.Add($"LineTo {l.X} {l.Y}");
                            break;
                        case CurveTo c:
                            lines.Add($"CurveTo {c.X1} {c.Y1} {c.X2} {c.Y2} {c.X3} {c.Y3}");
                            break;
                        case ClosePath _:
                            lines.Add("ClosePath");
                            break;
                        default:
                            lines.Add("UnknownSegment");
                            break;
                    }
                }
            }
            else
            {
                lines.Add("No outline data (empty path).");
            }

            // Write to output file
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - processed glyph 'G', output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
