using System;
using System.IO;
using System.Collections.Generic;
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

    // Collect glyph identifiers with empty (null) glyph objects
    GlyphId[] allGlyphIds = font.GetAllGlyphIds();
    var emptyGlyphIds = new List<string>();

    foreach (GlyphId gid in allGlyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        if (glyph == null)
        {
            emptyGlyphIds.Add(gid.ToString());
        }
    }

    // Write the list to the output file
    File.WriteAllLines(outputPath, emptyGlyphIds);

    // Summary output
    Console.WriteLine($"Font: {font.FontName}");
    Console.WriteLine($"Total glyphs: {font.NumGlyphs}");
    Console.WriteLine($"Empty glyphs found: {emptyGlyphIds.Count}");
    Console.WriteLine($"List saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
