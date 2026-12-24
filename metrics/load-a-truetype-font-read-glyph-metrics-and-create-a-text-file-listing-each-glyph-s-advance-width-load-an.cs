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
        const string outputPath = "output/glyph_widths.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Missing glyph, write placeholder
                        uint missingId = gid.ToGlyphUInt32Id().Value;
                        writer.WriteLine($"{missingId}: missing");
                        continue;
                    }

                    uint idValue = gid.ToGlyphUInt32Id().Value;
                    double advanceWidth = glyph.WidthVectorX;
                    writer.WriteLine($"{idValue}: {advanceWidth}");
                }
            }

            Console.WriteLine($"Processed {glyphIds.Length} glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
