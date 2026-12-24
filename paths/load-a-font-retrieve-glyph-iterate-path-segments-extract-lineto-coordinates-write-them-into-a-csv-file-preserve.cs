using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyph_A.csv";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character and obtain its glyph
            char character = 'A';
            GlyphId gid = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for character: {character}");
                Environment.ExitCode = 1;
                return;
            }

            // Write glyph path segments to CSV
            using (var writer = new StreamWriter(outputPath))
            {
                // Header
                writer.WriteLine("Command,X,Y,X1,Y1,X2,Y2,X3,Y3");

                if (!glyph.IsEmpty && glyph.Path != null && glyph.Path.Segments != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo moveTo:
                                writer.WriteLine($"MoveTo,{moveTo.X},{moveTo.Y},,,,,");
                                break;
                            case LineTo lineTo:
                                writer.WriteLine($"LineTo,{lineTo.X},{lineTo.Y},,,,,");
                                break;
                            case CurveTo curveTo:
                                writer.WriteLine($"CurveTo,,,{curveTo.X1},{curveTo.Y1},{curveTo.X2},{curveTo.Y2},{curveTo.X3},{curveTo.Y3}");
                                break;
                            case ClosePath _:
                                writer.WriteLine("ClosePath,,,,,,,");
                                break;
                            default:
                                // Unknown segment type; skip
                                break;
                        }
                    }
                }
                else
                {
                    // Glyph has no outline; write a placeholder line
                    writer.WriteLine("EmptyGlyph,,,,,,,");
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs), Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
