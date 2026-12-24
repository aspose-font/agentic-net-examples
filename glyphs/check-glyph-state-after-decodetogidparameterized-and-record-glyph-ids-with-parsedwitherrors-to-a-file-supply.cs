using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/parsed_glyphs.txt";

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
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare encoding parameters (Windows platform, Unicode BMP)
    var encodingParams = new TtfEncodingParameters(3, 1);

    // Text to examine (plain literal)
    string text = "The quick brown fox jumps over 13 lazy dogs.";

    var problematicGlyphIds = new List<string>();

    foreach (char ch in text)
    {
        uint charCode = ch;
        GlyphId gid = font.Encoding.DecodeToGidParameterized(encodingParams, charCode);
        if (gid == null)
            continue;

        Glyph glyph = font.GetGlyphById(gid);
        if (glyph != null && glyph.State == GlyphState.ParsedWithErrors)
        {
            problematicGlyphIds.Add(gid.ToString());
        }
    }

    // Write problematic glyph IDs to output file
    File.WriteAllLines(outputPath, problematicGlyphIds);

    // Summary
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"ParsedWithErrors glyphs: {problematicGlyphIds.Count}");
    Console.WriteLine($"Output written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
