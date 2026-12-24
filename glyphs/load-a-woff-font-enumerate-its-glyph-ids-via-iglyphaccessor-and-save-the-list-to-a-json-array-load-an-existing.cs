using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Input and output paths
    string woffInputPath = "samples/Montserrat-Regular.woff";
    string woffJsonOutput = "output/woff_glyphs.json";

    string otherFontInputPath = "samples/SourceCodePro-Regular.otf";
    string otherFontJsonOutput = "output/other_font_glyphs.json";

    // Verify WOFF input file exists
    if (!File.Exists(woffInputPath))
    {
        Console.Error.WriteLine($"File not found: {woffInputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load WOFF font (treated as TTF)
    var woffFontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath)));
    Font woffFont = Font.Open(woffFontDef);

    // Enumerate glyph IDs
    GlyphId[] woffGlyphIds = woffFont.GetAllGlyphIds();
    List<string> woffGlyphIdStrings = woffGlyphIds.Select(g => g.ToString()).ToList();

    // Save glyph ID list to JSON
    Directory.CreateDirectory(Path.GetDirectoryName(woffJsonOutput));
    File.WriteAllText(woffJsonOutput, JsonSerializer.Serialize(woffGlyphIdStrings));

    Console.WriteLine($"WOFF font \"{woffFont.FontName}\" ({woffGlyphIds.Length} glyphs) saved to {woffJsonOutput}");

    // Verify other font input file exists
    if (!File.Exists(otherFontInputPath))
    {
        Console.Error.WriteLine($"File not found: {otherFontInputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load other font (OTF)
    var otherFontDef = new FontDefinition(FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(otherFontInputPath)));
    Font otherFont = Font.Open(otherFontDef);

    // Enumerate glyph IDs and project plain values
    GlyphId[] otherGlyphIds = otherFont.GetAllGlyphIds();
    var projectedGlyphs = new List<object>();
    foreach (var gid in otherGlyphIds)
    {
        Glyph glyph = otherFont.GetGlyphById(gid);
        if (glyph == null)
        {
            // Missing glyph, skip
            continue;
        }
        projectedGlyphs.Add(new { Id = gid.ToString() });
    }

    // Save projected glyph data to JSON
    Directory.CreateDirectory(Path.GetDirectoryName(otherFontJsonOutput));
    File.WriteAllText(otherFontJsonOutput, JsonSerializer.Serialize(projectedGlyphs));

    Console.WriteLine($"Font \"{otherFont.FontName}\" ({otherGlyphIds.Length} glyphs) projected data saved to {otherFontJsonOutput}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
