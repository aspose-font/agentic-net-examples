using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/glyph_A.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Decode character code 0x41 ('A') to glyph id
            GlyphId gid = font.Encoding.DecodeToGid(0x41);
            if (gid == null)
            {
                Console.Error.WriteLine("Glyph ID not found for character code 0x41.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph not found for the decoded GlyphId.");
                Environment.ExitCode = 1;
                return;
            }

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"FontName: {font.FontName}");
                writer.WriteLine($"TotalGlyphs: {font.NumGlyphs}");
                writer.WriteLine($"Character: 0x41 ('A')");
                writer.WriteLine($"GlyphId: {gid}");
                writer.WriteLine($"IsEmpty: {glyph.IsEmpty}");
                writer.WriteLine("PathSegments:");

                if (!glyph.IsEmpty && glyph.Path != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                writer.WriteLine($"MoveTo {move.X} {move.Y}");
                                break;
                            case LineTo line:
                                writer.WriteLine($"LineTo {line.X} {line.Y}");
                                break;
                            case CurveTo curve:
                                writer.WriteLine($"CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                                break;
                            case ClosePath:
                                writer.WriteLine("ClosePath");
                                break;
                            default:
                                writer.WriteLine("UnknownSegment");
                                break;
                        }
                    }
                }
                else
                {
                    writer.WriteLine("<<Empty Glyph>>");
                }
            }

            Console.WriteLine($"Processed glyph for 'A' from font {font.FontName} ({font.NumGlyphs} glyphs). Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
