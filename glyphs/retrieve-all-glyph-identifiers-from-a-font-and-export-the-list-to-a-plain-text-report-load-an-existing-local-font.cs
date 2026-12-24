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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Open the font
    Font font = Font.Open(FontType.CFF, inputPath);

    // Retrieve all glyph identifiers
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Write glyph identifiers to the report file
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var gid in glyphIds)
        {
            writer.WriteLine(gid.ToString());
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
