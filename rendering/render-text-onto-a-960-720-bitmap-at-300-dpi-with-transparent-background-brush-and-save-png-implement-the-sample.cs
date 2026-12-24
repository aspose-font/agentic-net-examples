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

    // Open the font
    Font font = Font.Open(Aspose.Font.FontType.OTF, inputPath);

    // Render text to a stream (PNG)
    string textToRender = "Hello, Aspose!";
    double fontSize = 72; // points
    using Stream imageStream = RenderingUtils.DrawText(font, textToRender, fontSize);

    // Save the PNG to the output file
    using (FileStream fileStream = File.Create(outputPath))
    {
        imageStream.CopyTo(fileStream);
    }

    // Summary output
    Console.WriteLine($"Rendered \"{textToRender}\" using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
