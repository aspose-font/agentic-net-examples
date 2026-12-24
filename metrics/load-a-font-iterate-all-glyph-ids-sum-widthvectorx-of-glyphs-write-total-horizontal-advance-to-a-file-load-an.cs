using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Default input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/total_advance.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Iterate all glyph IDs and sum WidthVectorX, skipping empty glyphs
    double totalAdvance = 0;
    GlyphId[] glyphIds = font.GetAllGlyphIds();
    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph == null || glyph.IsEmpty)
            continue;

        totalAdvance += glyph.WidthVectorX;
    }

    // Write the total horizontal advance to the output file
    File.WriteAllText(outputPath, totalAdvance.ToString());

    // Print a short summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) total advance: {totalAdvance} written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
