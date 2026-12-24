using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Hardcoded paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/rendered.png";

    // Input file existence check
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
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);
    if (font == null)
    {
        Console.Error.WriteLine("Failed to open font.");
        Environment.ExitCode = 1;
        return;
    }

    // Text to render
    string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. " +
                  "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

    // Rendering parameters
    double fontSize = 24.0; // points
    int lineSpacingPoints = (int)Math.Round(10 * 72.0 / 96.0); // 10 pixels -> points (assuming 96 DPI)
    int maxWidth = 800; // pixels

    // Render text to a PNG stream with line spacing
    Stream pngStream = RenderingUtils.DrawText(
        font,
        text,
        fontSize,
        default(RenderingUtils.LineSpacingType),
        lineSpacingPoints,
        maxWidth
    );

    // Save the PNG stream to file
    pngStream.Position = 0;
    using (var fileStream = File.Create(outputPath))
    {
        pngStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"Rendered text using font '{font.FontName}' ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
