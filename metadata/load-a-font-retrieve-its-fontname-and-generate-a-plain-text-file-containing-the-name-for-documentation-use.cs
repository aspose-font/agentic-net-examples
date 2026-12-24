using System;
using System.IO;
using Aspose.Font;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/fontname.txt";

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
    Font font = Font.Open(FontType.OTF, inputPath);

    // Retrieve font name and glyph count
    string fontName = font.FontName ?? "(no name)";
    int glyphCount = font.NumGlyphs;

    // Prepare content
    string content = $"Font Name: {fontName}{Environment.NewLine}Glyph Count: {glyphCount}{Environment.NewLine}";

    // Write to output file
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"Font '{fontName}' with {glyphCount} glyphs saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
