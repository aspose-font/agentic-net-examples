using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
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
    var fileDef = new FontFileDefinition("otf", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.OTF, fileDef);
    Font font = Font.Open(fontDef);

    // Calculate average WidthVectorX across all glyphs
    GlyphId[] glyphIds = font.GetAllGlyphIds();
    double sumWidth = 0;
    int glyphCount = 0;

    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph == null)
            continue; // handle missing glyphs

        sumWidth += glyph.WidthVectorX;
        glyphCount++;
    }

    double averageWidth = glyphCount > 0 ? sumWidth / glyphCount : 0;

    // Store the result
    File.WriteAllText(outputPath, averageWidth.ToString("R"));

    // Print summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Avg WidthVectorX: {averageWidth:F2}");
    Console.WriteLine($"Result saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
