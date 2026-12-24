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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/pi_glyph.txt";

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

            // Unicode for 'π'
            uint piCode = 'π';

            // Obtain GlyphId
            GlyphId gid = null;
            if (font.Encoding != null)
            {
                gid = font.Encoding.UnicodeToGid(piCode);
            }
            else
            {
                GlyphId[] gids = font.GetGlyphsForText("π");
                if (gids != null && gids.Length > 0)
                    gid = gids[0];
            }

            if (gid == null)
            {
                Console.Error.WriteLine("Glyph for character 'π' not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Write segment list to file
            using (var writer = new StreamWriter(outputPath))
            {
                if (glyph.IsEmpty || glyph.Path == null)
                {
                    writer.WriteLine("Empty glyph (no outline).");
                }
                else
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
                            case ClosePath _:
                                writer.WriteLine("ClosePath");
                                break;
                            default:
                                writer.WriteLine("Unknown segment");
                                break;
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyph ID: {gid}, Segments written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
