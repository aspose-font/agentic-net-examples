using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/latin_symbols.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare to collect Latin symbol mappings
    using var writer = new StreamWriter(outputPath);
    // Basic Latin (U+0020‑U+007F) and Latin‑1 Supplement (U+00A0‑U+00FF)
    for (int code = 0x0020; code <= 0x00FF; code++)
    {
        // Skip control characters in the range 0x007F‑0x009F
        if (code >= 0x007F && code <= 0x009F) continue;

        GlyphId gid = font.Encoding.UnicodeToGid((uint)code);
        string line;
        // Glyph ID 0 is typically the .notdef glyph
        if (gid == null || gid.ToString() == "0")
        {
            line = $"U+{code:X4}: .notdef";
        }
        else
        {
            line = $"U+{code:X4}: {gid}";
        }
        writer.WriteLine(line);
    }

    writer.Flush();

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin symbols written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
