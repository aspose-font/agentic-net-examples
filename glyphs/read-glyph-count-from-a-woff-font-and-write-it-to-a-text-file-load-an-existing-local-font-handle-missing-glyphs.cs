using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input WOFF font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output text file path (hardcoded)
    string outputPath = "output/glyphcount.txt";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the WOFF font (opened as TTF with "woff" extension)
    var fontDef = new FontDefinition(FontType.TTF, "woff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Retrieve font name and glyph count
    string fontName = font.FontName ?? "Unnamed";
    int glyphCount = font.NumGlyphs;

    // Write plain values to the output file
    string content = $"Font: {fontName}{Environment.NewLine}Glyph count: {glyphCount}";
    File.WriteAllText(outputPath, content);

    // Summary output
    Console.WriteLine($"Processed \"{fontName}\" with {glyphCount} glyphs. Result saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
