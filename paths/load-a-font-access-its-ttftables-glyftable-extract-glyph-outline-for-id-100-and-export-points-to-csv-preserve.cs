using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/glyph100.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with the correct extension
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TrueType‑specific tables
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve glyph with ID 100
            Glyph glyph = ttfFont.GetGlyphById(100);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph with ID 100 not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV writer
            using var writer = new StreamWriter(outputPath);
            // Header
            writer.WriteLine("Command,X,Y,X1,Y1,X2,Y2,X3,Y3");

            // If the glyph has no outline, write a single line indicating emptiness
            if (glyph.IsEmpty || glyph.Path == null)
            {
                writer.WriteLine("Empty,,,,,,,");
            }
            else
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            writer.WriteLine($"MoveTo,{move.X},{move.Y},,,,,");
                            break;
                        case LineTo line:
                            writer.WriteLine($"LineTo,{line.X},{line.Y},,,,,");
                            break;
                        case CurveTo curve:
                            writer.WriteLine($"CurveTo,,,{curve.X1},{curve.Y1},{curve.X2},{curve.Y2},{curve.X3},{curve.Y3}");
                            break;
                        case ClosePath:
                            writer.WriteLine("ClosePath,,,,,,,");
                            break;
                        default:
                            // Unknown segment type – skip
                            break;
                    }
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Exported glyph 100 to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
