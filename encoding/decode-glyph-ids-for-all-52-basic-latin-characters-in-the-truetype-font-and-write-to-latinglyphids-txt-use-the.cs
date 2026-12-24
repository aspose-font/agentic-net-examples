using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/LatinGlyphIds.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare output
    var sb = new StringBuilder();

    // Uppercase A-Z (U+0041 to U+005A)
    for (uint code = 0x0041; code <= 0x005A; code++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        sb.AppendLine($"U+{code:X4}: {gid}");
    }

    // Lowercase a-z (U+0061 to U+007A)
    for (uint code = 0x0061; code <= 0x007A; code++)
    {
        GlyphId gid = font.Encoding.UnicodeToGid(code);
        sb.AppendLine($"U+{code:X4}: {gid}");
    }

    // Write results to file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Latin glyph IDs written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
