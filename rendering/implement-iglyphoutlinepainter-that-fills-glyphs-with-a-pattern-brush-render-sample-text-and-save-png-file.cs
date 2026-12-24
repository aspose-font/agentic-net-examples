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
    var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Print basic font information
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

    // Render sample text to a bitmap stream
    string sampleText = "Hello, Aspose!";
    double fontSize = 48;
    using Stream bitmapStream = RenderingUtils.DrawText(font, sampleText, fontSize);

    // Save the bitmap stream to a PNG file
    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    {
        bitmapStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"Rendered text saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
