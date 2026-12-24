using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/corrupted.txt";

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

    // Collect corrupted glyph IDs
    List<string> corruptedGlyphs = new List<string>();
    GlyphId[] allGlyphIds = font.GetAllGlyphIds();

    foreach (GlyphId gid in allGlyphIds)
    {
        Glyph glyph = font.GetGlyphById(gid);
        // Check glyph state for parsing errors
        if (glyph.State == GlyphState.ParsedWithErrors)
        {
            corruptedGlyphs.Add(gid.ToString());
        }
    }

    // Write results to output file
    using (StreamWriter writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"Font: {font.FontName}");
        writer.WriteLine($"Total Glyphs: {font.NumGlyphs}");
        writer.WriteLine($"Corrupted Glyph Count: {corruptedGlyphs.Count}");
        writer.WriteLine("Corrupted Glyph IDs:");
        foreach (string id in corruptedGlyphs)
        {
            writer.WriteLine(id);
        }
    }

    // Summary to console
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs).");
    Console.WriteLine($"Corrupted glyphs: {corruptedGlyphs.Count}. Details written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
