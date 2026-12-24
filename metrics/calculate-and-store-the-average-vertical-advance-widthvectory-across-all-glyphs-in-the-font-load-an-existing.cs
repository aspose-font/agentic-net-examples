using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/average.txt";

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
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    double sumVerticalAdvance = 0;
    int glyphCount = 0;

    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        // WidthVectorY represents the vertical advance of the glyph
        sumVerticalAdvance += glyph.WidthVectorY;
        glyphCount++;
    }

    double averageVerticalAdvance = glyphCount > 0 ? sumVerticalAdvance / glyphCount : 0;

    // Store the average value in the output file
    File.WriteAllText(outputPath, averageVerticalAdvance.ToString("F4"));

    // Print summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Avg vertical advance: {averageVerticalAdvance:F4}. Saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
