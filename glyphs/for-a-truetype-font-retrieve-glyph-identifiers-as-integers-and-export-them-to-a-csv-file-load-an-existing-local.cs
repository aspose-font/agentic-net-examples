using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/glyphs.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Retrieve all glyph identifiers
    GlyphId[] glyphIds = font.GetAllGlyphIds();

    // Write glyph IDs as integers to CSV
    using (var writer = new StreamWriter(outputPath))
    {
        foreach (GlyphId gid in glyphIds)
        {
            // Convert to integer representation
            string intId = gid.ToGlyphUInt32Id().ToString();
            writer.WriteLine(intId);
        }
    }

    // Summary output
    Console.WriteLine($"Font: {font.FontName}, Glyph count: {font.NumGlyphs}, CSV saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
