using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/vertical_metrics.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds();

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId,WidthVectorY,LeftSidebearingY");

                foreach (var gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Skip missing glyphs
                        continue;
                    }

                    double widthY = glyph.WidthVectorY;
                    double lsbY = glyph.LeftSidebearingY;

                    writer.WriteLine($"{gid},{widthY},{lsbY}");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. CSV written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
