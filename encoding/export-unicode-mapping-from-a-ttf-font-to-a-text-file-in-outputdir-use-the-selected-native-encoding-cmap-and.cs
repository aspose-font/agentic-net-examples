using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/UnicodeMapping.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Prepare mapping output
    var sb = new StringBuilder();

    // Iterate over Unicode BMP range (you can extend if needed)
    for (uint code = 0x20; code <= 0xFFFF; code++)
    {
        // Get glyph id for the Unicode code point
        var gid = font.Encoding.UnicodeToGid(code);
        if (gid != null && gid.ToString() != "0")
        {
            sb.AppendLine($"U+{code:X4} -> {gid}");
        }
    }

    // Write mapping to file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) mapping saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
