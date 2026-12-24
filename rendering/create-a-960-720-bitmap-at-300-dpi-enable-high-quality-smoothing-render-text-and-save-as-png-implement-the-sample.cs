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

    // Load the font using the verified loading pattern
    var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Render text to a bitmap stream (PNG) using RenderingUtils
    string textToRender = "Hello, Aspose!";
    double fontSize = 72; // points
    Stream renderedStream = RenderingUtils.DrawText(font, textToRender, fontSize);

    // Save the rendered PNG to the output file
    renderedStream.Position = 0;
    using (FileStream fileOut = File.Create(outputPath))
    {
        renderedStream.CopyTo(fileOut);
    }

    // Print summary
    Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Rendered text saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
