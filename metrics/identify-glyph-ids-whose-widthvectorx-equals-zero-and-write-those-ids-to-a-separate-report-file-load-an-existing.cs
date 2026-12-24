using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths (hardcoded)
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/zero-width-glyphs.txt";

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

    var zeroWidthIds = new System.Collections.Generic.List<string>();

    foreach (GlyphId gid in allGlyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        // WidthVectorX may be zero; compare directly
        if (glyph.WidthVectorX == 0)
        {
            zeroWidthIds.Add(gid.ToString());
        }
    }

    // Write report
    File.WriteAllLines(outputPath, zeroWidthIds);

    // Summary
    Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) processed.");
    Console.WriteLine($"Zero-width glyphs found: {zeroWidthIds.Count}");
    Console.WriteLine($"Report saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
