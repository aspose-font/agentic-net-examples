using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/advance_widths.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Open the WOFF2 font
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDefinition);

    // Get all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Export advance widths
    using var writer = new StreamWriter(outputPath);
    int exportedCount = 0;
    foreach (GlyphId gid in glyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph == null)
            continue; // skip missing glyphs

        // WidthVectorX holds the advance width for TrueType glyphs
        var width = glyph.WidthVectorX;
        writer.WriteLine($"{gid}:{width}");
        exportedCount++;
    }

    // Summary output
    Console.WriteLine($"Exported {exportedCount} glyph widths from \"{font.FontName}\" to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
