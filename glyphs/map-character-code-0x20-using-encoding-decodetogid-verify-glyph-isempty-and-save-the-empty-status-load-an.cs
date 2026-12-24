using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/space_glyph_info.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Map character code 0x20 (space) to a glyph id
    GlyphId gid = font.Encoding.DecodeToGid(0x20);

    // Retrieve the glyph and check if it is empty
    Glyph glyph = font.GetGlyphById(gid);
    bool isEmpty = glyph.IsEmpty;

    // Save the empty status to a text file
    string resultText = $"Space glyph empty: {isEmpty}";
    File.WriteAllText(outputPath, resultText);

    // Print summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Space glyph empty: {isEmpty}. Output: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
