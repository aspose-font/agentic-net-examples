using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/rendered.png";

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
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Text to render and font size
    string text = "Hello, Aspose!";
    double fontSize = 48.0;

    // Render text to a PNG stream
    using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);
    using FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
    imageStream.CopyTo(fileStream);

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
