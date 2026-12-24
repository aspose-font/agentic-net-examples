using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/NoOutlineGlyphsType1.txt";

        try
        {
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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph IDs (placeholder for "without outlines") to output file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in allGlyphIds)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - IDs written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
