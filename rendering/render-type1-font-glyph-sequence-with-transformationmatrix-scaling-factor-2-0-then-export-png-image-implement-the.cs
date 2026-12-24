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

    // Load the Type1 (CFF) font
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Text to render and scaling (font size)
    string text = "Hello, World!";
    double fontSize = 24.0; // scaling factor 2.0 relative to a base size of 12

    // Render the text to a PNG stream
    using Stream imageStream = RenderingUtils.DrawText(font, text, fontSize);

    // Save the PNG to the output file
    using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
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
