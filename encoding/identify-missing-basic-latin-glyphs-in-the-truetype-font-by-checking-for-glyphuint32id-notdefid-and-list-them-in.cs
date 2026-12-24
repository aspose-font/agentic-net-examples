using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/MissingLatinTrueType.txt";

    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    var missingGlyphs = new List<string>();
    for (uint codePoint = 0x20; codePoint <= 0x7E; codePoint++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(codePoint);
        if (gid.Equals(GlyphUInt32Id.NotDefId))
        {
            missingGlyphs.Add($"U+{codePoint:X4}");
        }
    }

    File.WriteAllLines(outputPath, missingGlyphs);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). Missing Latin glyphs: {missingGlyphs.Count}. Report: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
