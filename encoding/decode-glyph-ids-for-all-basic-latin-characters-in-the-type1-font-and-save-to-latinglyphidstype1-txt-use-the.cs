using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/LatinGlyphIdsType1.txt";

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
    var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Prepare to write results
    using var writer = new StreamWriter(outputPath);

    // Basic Latin range: U+0020 to U+007E
    for (uint code = 0x20; code <= 0x7E; code++)
    {
        char ch = (char)code;
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        string gidStr = gid == null ? "notdef" : gid.ToString();
        writer.WriteLine($"U+{code:X4} '{ch}' -> {gidStr}");
    }

    writer.Flush();

    // Summary output
    Console.WriteLine($"Processed Basic Latin characters for font \"{font.FontName}\".");
    Console.WriteLine($"Glyph IDs written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
