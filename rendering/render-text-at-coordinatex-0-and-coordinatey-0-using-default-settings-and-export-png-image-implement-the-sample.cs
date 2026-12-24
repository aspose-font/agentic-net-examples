using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Renderers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/result.png";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the font
    Font font = Font.Open(FontType.OTF, inputPath);

    // Render text to a PNG stream
    string text = "Hello, World!";
    double fontSize = 48.0;
    using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);

    // Save the PNG to the output file
    using (FileStream fileStream = File.Create(outputPath))
    {
        imageStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
