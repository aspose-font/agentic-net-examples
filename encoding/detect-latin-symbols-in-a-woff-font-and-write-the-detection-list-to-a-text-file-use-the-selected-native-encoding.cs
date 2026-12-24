using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

string inputPath = "samples/Montserrat-Regular.woff";
string outputPath = "output/latin_symbols.txt";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

try
{
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    IFontEncoding encoding = font.Encoding;

    var lines = new List<string>();
    for (int code = 0; code <= 0x00FF; code++)
    {
        GlyphId gid = encoding.DecodeToGid((uint)code);
        if (gid != null && gid.ToString() != "0")
        {
            lines.Add($"U+{code:X4}: {gid}");
        }
    }

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
    File.WriteAllLines(outputPath, lines);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). Latin symbols written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
