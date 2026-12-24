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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontFileDef = new FontFileDefinition("otf", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.OTF, fontFileDef);
    Font font = Font.Open(fontDef);

    // Text to render
    string text = "Hello, Aspose!";
    double fontSize = 72; // points

    // Render text to a bitmap stream (PNG)
    using Stream bitmapStream = RenderingUtils.DrawText(font, text, fontSize);

    // Save the bitmap to the output file
    using (FileStream fileStream = File.Create(outputPath))
    {
        bitmapStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
