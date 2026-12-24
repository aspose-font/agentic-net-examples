using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/latin_symbols.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    if (font == null)
    {
        Console.Error.WriteLine("Failed to open font.");
        Environment.ExitCode = 1;
        return;
    }

    GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
    var lines = new List<string>();

    foreach (var gid in glyphIds)
    {
        uint unicode = 0;
        if (font.Encoding != null)
        {
            unicode = font.Encoding.GidToUnicode(gid);
        }

        uint glyphNum = gid.ToGlyphUInt32Id().Value;

        if (unicode != 0 && unicode <= 0x00FF)
        {
            lines.Add($"U+{unicode:X4}: glyph {glyphNum}");
        }
        else if (unicode == 0)
        {
            lines.Add($"Notdef: glyph {glyphNum}");
        }
    }

    File.WriteAllLines(outputPath, lines);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin symbols written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
