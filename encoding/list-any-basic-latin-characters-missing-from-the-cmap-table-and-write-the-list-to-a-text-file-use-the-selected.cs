using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/missing.txt";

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
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Determine the .notdef glyph id (Unicode 0)
    GlyphId notdefId = font.Encoding.UnicodeToGid(0);

    // Collect missing basic Latin characters (U+0020 to U+007E)
    List<string> missingLines = new List<string>();
    for (uint code = 0x20; code <= 0x7E; code++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        if (gid.Equals(notdefId))
        {
            string charRepresentation = code == 0x20 ? "space" : ((char)code).ToString();
            missingLines.Add($"U+{code:X4} ({charRepresentation})");
        }
    }

    // Write missing characters to the output file
    File.WriteAllLines(outputPath, missingLines);

    // Summary output
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Missing basic Latin characters: {missingLines.Count}");
    Console.WriteLine($"List written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
