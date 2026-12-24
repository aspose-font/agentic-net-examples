using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/glyph_names.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve all glyph identifiers and convert to string IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();
    var glyphNames = new List<string>();

    foreach (GlyphId gid in glyphIds)
    {
        GlyphStringId stringId = gid.ToGlyphStringId();
        if (stringId != null && stringId != GlyphStringId.NotDefId)
        {
            glyphNames.Add(stringId.Value);
        }
    }

    // Export the glyph names
    File.WriteAllLines(outputPath, glyphNames);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) exported {glyphNames.Count} glyph names to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
