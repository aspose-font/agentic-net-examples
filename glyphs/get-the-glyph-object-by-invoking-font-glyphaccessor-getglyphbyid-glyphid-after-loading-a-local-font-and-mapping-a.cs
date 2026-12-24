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
            string outputPath = "output/glyph_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition that matches the file format
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Map character 'A' to its glyph identifier
            GlyphId glyphId = font.Encoding.UnicodeToGid((uint)'A');
            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph ID for character 'A' not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph object via the GlyphAccessor
            var glyph = font.GlyphAccessor.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Glyph for character 'A' could not be retrieved.");
                Environment.ExitCode = 1;
                return;
            }

            // Write a simple text report
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine($"Font Name: {font.FontName}");
            writer.WriteLine($"Number of Glyphs: {font.NumGlyphs}");
            uint gidValue = glyphId.ToGlyphUInt32Id().Value;
            writer.WriteLine($"Glyph ID for 'A': {gidValue}");
            writer.WriteLine($"Glyph State: {glyph.State}");
            writer.WriteLine("Glyph retrieved successfully.");

            // Summary output
            Console.WriteLine($"Report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
