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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/vertical_advances.csv";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Gather vertical advance (WidthVectorY) for all glyphs
            GlyphId[] glyphIds = font.GetAllGlyphIds();

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("GlyphId,WidthVectorY");
                foreach (GlyphId gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Skip missing glyphs
                        continue;
                    }

                    double widthY = glyph.WidthVectorY;
                    writer.WriteLine($"{gid},{widthY}");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) vertical data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
