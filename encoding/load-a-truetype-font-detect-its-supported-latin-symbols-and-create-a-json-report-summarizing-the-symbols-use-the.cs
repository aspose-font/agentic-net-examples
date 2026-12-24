using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/latin_symbols.json";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Detect supported Latin symbols (Unicode U+0000 to U+007F)
    var encoding = font.Encoding;
    var symbols = new List<object>();

    for (int cp = 0; cp <= 0x7F; cp++)
    {
        uint unicode = (uint)cp;
        GlyphId gid = encoding.UnicodeToGid(unicode);

        // Treat null or glyph ID "0" as missing/notdef
        string glyphIdStr = (gid == null || gid.ToString() == "0") ? null : gid.ToString();

        string character = char.IsControl((char)cp) ? null : ((char)cp).ToString();

        symbols.Add(new
        {
            codePoint = $"U+{cp:X4}",
            character,
            glyphId = glyphIdStr
        });
    }

    // Serialize report to JSON
    var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(symbols, jsonOptions);
    File.WriteAllText(outputPath, json);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin symbols report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
