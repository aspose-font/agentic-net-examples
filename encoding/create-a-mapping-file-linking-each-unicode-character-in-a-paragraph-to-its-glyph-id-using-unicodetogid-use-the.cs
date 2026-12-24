using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/mapping.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Paragraph to map
    string paragraph = "The quick brown fox jumps over 123 lazy dogs.";

    // Build mapping lines
    var lines = new List<string>();
    foreach (char ch in paragraph)
    {
        uint code = ch;
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        lines.Add($"U+{code:X4} -> {gid}");
    }

    // Write mapping to file
    File.WriteAllLines(outputPath, lines);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) mapping written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
