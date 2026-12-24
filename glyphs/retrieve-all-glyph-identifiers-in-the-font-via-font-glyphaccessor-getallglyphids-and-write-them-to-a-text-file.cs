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
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve all glyph identifiers
    GlyphId[] glyphIds = font.GlyphAccessor.GetAllGlyphIds();

    // Write glyph identifiers to the output text file
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (var gid in glyphIds)
        {
            writer.WriteLine(gid.ToString());
        }
    }

    // Print summary
    Console.WriteLine($"Font: {font.FontName}");
    Console.WriteLine($"Glyph count: {glyphIds.Length}");
    Console.WriteLine($"Glyph IDs written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
