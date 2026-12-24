using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/mapping.csv";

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
    var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Prepare CSV writer
    using var writer = new StreamWriter(outputPath);
    writer.WriteLine("Character,Unicode,GlyphId");

    // Uppercase A-Z
    for (char ch = 'A'; ch <= 'Z'; ch++)
    {
        uint code = ch;
        GlyphId? gid = font.Encoding.UnicodeToGid(code);
        string glyphIdStr = gid?.ToString() ?? "notdef";
        writer.WriteLine($"{ch},{code:X4},{glyphIdStr}");
    }

    // Lowercase a-z
    for (char ch = 'a'; ch <= 'z'; ch++)
    {
        uint code = ch;
        GlyphId? gid = font.Encoding.UnicodeToGid(code);
        string glyphIdStr = gid?.ToString() ?? "notdef";
        writer.WriteLine($"{ch},{code:X4},{glyphIdStr}");
    }

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - mapping saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
