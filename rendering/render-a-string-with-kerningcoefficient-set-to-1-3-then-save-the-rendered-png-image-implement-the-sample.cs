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

    // Open the font
    Font font = Font.Open(FontType.OTF, inputPath);

    // Text to render
    string text = "Hello, World!";

    // Render text to a PNG stream (kerning coefficient 1.3 is not directly exposed;
    // default rendering uses built‑in kerning)
    Stream imageStream = RenderingUtils.DrawText(font, text, 48);

    // Save the PNG to the output file
    using (FileStream fileStream = File.Create(outputPath))
    {
        imageStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"Rendered \"{text}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
