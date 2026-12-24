using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyphs.bin";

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
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Prepare binary writer for the report
    using var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
    using var writer = new BinaryWriter(stream);

    // Write header: number of entries
    const int latinLetterCount = 52; // A-Z and a-z
    writer.Write(latinLetterCount);

    // Encode Latin letters (A-Z, a-z) to glyph IDs
    for (char ch = 'A'; ch <= 'Z'; ch++)
    {
        GlyphId glyphId = font.Encoding.UnicodeToGid((uint)ch);
        string gidString = glyphId?.ToString() ?? "null";
        writer.Write(ch);
        writer.Write(gidString);
    }
    for (char ch = 'a'; ch <= 'z'; ch++)
    {
        GlyphId glyphId = font.Encoding.UnicodeToGid((uint)ch);
        string gidString = glyphId?.ToString() ?? "null";
        writer.Write(ch);
        writer.Write(gidString);
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin glyph IDs saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
