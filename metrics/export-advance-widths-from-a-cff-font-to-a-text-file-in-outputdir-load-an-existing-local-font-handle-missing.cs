using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Input CFF font
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Get all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Output file for advance widths
    string outputPath = "output/advance_widths.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var glyphId in glyphIds)
        {
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                // Skip missing glyphs
                continue;
            }

            // Export the horizontal advance width (WidthVectorX)
            double advanceWidth = glyph.WidthVectorX;
            writer.WriteLine($"{glyphId}\t{advanceWidth}");
        }
    }

    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Advance widths written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
