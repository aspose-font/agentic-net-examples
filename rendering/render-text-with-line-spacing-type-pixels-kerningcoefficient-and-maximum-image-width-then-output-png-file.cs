using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/rendered.png";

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
    var fd = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Text rendering parameters
    string text = "Hello, Aspose!";
    double fontSize = 48.0;
    RenderingUtils.LineSpacingType lineSpacingType = RenderingUtils.LineSpacingType.Pixels;
    int lineSpacingValue = 0;          // No extra line spacing
    int maxWidth = 800;                // Maximum image width in pixels

    // Render text to a PNG stream
    using Stream pngStream = RenderingUtils.DrawText(font, text, fontSize, lineSpacingType, lineSpacingValue, maxWidth);

    // Save the PNG to the output file
    using FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
    pngStream.CopyTo(fileStream);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
