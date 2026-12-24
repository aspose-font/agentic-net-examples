using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve basic font information
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;

    // Attempt to read UnderlinePosition from TTF Post table
    short? underlinePosition = null;
    try
    {
        var ttfTables = ((dynamic)font).TtfTables;
        var postTable = ttfTables?.PostTable;
        underlinePosition = (short?)postTable?.UnderlinePosition;
    }
    catch
    {
        // If any part is unavailable, leave underlinePosition as null
    }

    // Prepare output file
    string outputPath = "output/summary.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine($"Font Name: {fontName}");
        writer.WriteLine($"Glyph Count: {glyphCount}");
        writer.WriteLine($"Underline Position: {(underlinePosition.HasValue ? underlinePosition.Value.ToString() : "N/A")}");
    }

    // Print short summary to console
    Console.WriteLine($"Processed font '{fontName}' ({glyphCount} glyphs). Underline Position: {(underlinePosition.HasValue ? underlinePosition.Value.ToString() : "N/A")}. Summary saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
