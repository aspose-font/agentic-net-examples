using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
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

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph ID and advance width to the output file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (GlyphId gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Skip missing glyphs
                        continue;
                    }

                    // Advance width (horizontal metric)
                    double advanceWidth = glyph.WidthVectorX;

                    writer.WriteLine($"{gid} {advanceWidth}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Glyph list written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
