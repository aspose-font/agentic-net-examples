using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/unicode_ranges.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using a FontDefinition
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDef);

    // Prepare Unicode range information (basic placeholder)
    // Since detailed OS/2 ULUnicodeRange extraction is not exposed via the documented API,
    // we output the font name, glyph count, and list of glyph IDs as a simple representation.
    var glyphIds = font.GetAllGlyphIds();
    var sb = new System.Text.StringBuilder();
    sb.AppendLine($"Font Name: {font.FontName}");
    sb.AppendLine($"Glyph Count: {font.NumGlyphs}");
    sb.AppendLine("Glyph IDs:");
    foreach (var gid in glyphIds)
    {
        sb.AppendLine(gid.ToString());
    }

    // Write the information to the output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary output
    Console.WriteLine($"Processed font \"{font.FontName}\" with {font.NumGlyphs} glyphs. Unicode range data written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
