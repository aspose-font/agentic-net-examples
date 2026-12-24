using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/glyphs.txt";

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
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Text to decode
    string text = "Hello";

    // Decode each character to a glyph ID using the font's native encoding
    var lines = new string[text.Length];
    for (int i = 0; i < text.Length; i++)
    {
        uint unicode = text[i];
        GlyphId gid = font.Encoding.UnicodeToGid(unicode);
        string line = gid != null
            ? $"{text[i]} -> {gid}"
            : $"{text[i]} -> notdef";
        lines[i] = line;
    }

    // Write glyph ID sequence to the output file
    File.WriteAllLines(outputPath, lines);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - decoded \"{text}\"; results saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
