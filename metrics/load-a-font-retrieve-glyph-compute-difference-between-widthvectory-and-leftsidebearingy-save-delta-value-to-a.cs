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
        const string outputPath = "output/delta.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the font
            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve glyph for character 'A'
            GlyphId glyphId = font.Encoding.DecodeToGid('A');
            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph ID for character 'A' not found.");
                Environment.ExitCode = 1;
                return;
            }

            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph for character 'A' is missing.");
                Environment.ExitCode = 1;
                return;
            }

            // Compute delta between WidthVectorY and LeftSidebearingY
            double delta = glyph.WidthVectorY - glyph.LeftSidebearingY;

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save delta value to text file
            File.WriteAllText(outputPath, delta.ToString("G"));

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs) - Delta saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
