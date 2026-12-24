using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/rendered_paragraph.png";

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
    var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Text to render
    string text = "The quick brown fox jumps over the lazy dog. 1234567890";

    // Render text to a PNG stream using RenderingUtils
    using Stream pngStream = RenderingUtils.DrawText(font, text, 48);

    // Save the PNG to the output file
    using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
    pngStream.CopyTo(fileStream);

    // Summary
    Console.WriteLine($"Rendered text using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to \"{outputPath}\".");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
