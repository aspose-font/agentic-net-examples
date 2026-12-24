using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/delta.txt";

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
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve glyph for character 'A'
    GlyphId gid = font.Encoding.DecodeToGid('A');
    Glyph glyph = font.GetGlyphById(gid);

    if (glyph == null || glyph.IsEmpty)
    {
        Console.Error.WriteLine("Glyph for character 'A' is missing or empty.");
        Environment.ExitCode = 1;
        return;
    }

    // Compute delta between WidthVectorX and LeftSidebearingX
    double delta = glyph.WidthVectorX - glyph.LeftSidebearingX;

    // Write delta to output file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine(delta);
    }

    // Summary output
    Console.WriteLine($"Font: {font.FontName}, Glyph 'A' delta: {delta}, written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
