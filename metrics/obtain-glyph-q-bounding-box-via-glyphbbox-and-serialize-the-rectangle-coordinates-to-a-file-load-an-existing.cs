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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/Q_bbox.txt";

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
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain GlyphId for character 'Q'
            GlyphId gid = font.Encoding.DecodeToGid('Q');
            if (gid == null)
            {
                Console.Error.WriteLine("Glyph 'Q' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Unable to retrieve glyph for 'Q'.");
                Environment.ExitCode = 1;
                return;
            }

            // Get bounding box (GlyphBBox) and serialize coordinates
            var bbox = glyph.GlyphBBox;
            string content = $"XMin: {bbox.XMin}, YMin: {bbox.YMin}, XMax: {bbox.XMax}, YMax: {bbox.YMax}";
            File.WriteAllText(outputPath, content);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Q bbox saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
