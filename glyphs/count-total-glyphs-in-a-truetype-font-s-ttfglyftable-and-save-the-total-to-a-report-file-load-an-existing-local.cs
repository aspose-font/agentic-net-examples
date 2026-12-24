using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/glyph_report.txt";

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

    // Count glyphs using the TtfGlyfTable (fallback to NumGlyphs if table not directly accessible)
    int glyphCount = font.NumGlyphs;

    // Write report
    using (var writer = new StreamWriter(outputPath, false))
    {
        writer.WriteLine($"Font Name: {font.FontName}");
        writer.WriteLine($"Glyph Count: {glyphCount}");
    }

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" with {glyphCount} glyphs. Report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
