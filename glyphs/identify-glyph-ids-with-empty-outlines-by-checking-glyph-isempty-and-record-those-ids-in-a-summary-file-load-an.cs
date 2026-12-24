using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/empty_glyphs.txt";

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
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Get all glyph IDs
    GlyphId[] allGlyphIds = font.GetAllGlyphIds();

    // Identify empty glyphs
    var emptyGlyphIds = new System.Collections.Generic.List<string>();
    foreach (GlyphId gid in allGlyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph.IsEmpty)
        {
            emptyGlyphIds.Add(gid.ToString());
        }
    }

    // Write summary file
    File.WriteAllLines(outputPath, emptyGlyphIds);

    // Print short summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {emptyGlyphIds.Count} empty glyphs written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
