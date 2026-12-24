using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs; // baseline_namespace
using Aspose.Font.TtfHelpers; // baseline_namespace
using Aspose.Font.Renderers;
using Aspose.Font.Rendering;

try
{
    // Hardcoded paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputImagePath = "output/rendered.png";
    string outputReportPath = "output/report.txt";

    // Input file existence check
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directories exist
    Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));
    Directory.CreateDirectory(Path.GetDirectoryName(outputReportPath));

    // Load the font
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Prepare text to render
    string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

    // Render text to a PNG stream (automatic word wrapping assumed)
    // Using RenderingUtils.DrawText as per API reference
    Stream imageStream = RenderingUtils.DrawText(font, text, 48);

    // Save the PNG image
    using (FileStream fileOut = new FileStream(outputImagePath, FileMode.Create, FileAccess.Write))
    {
        imageStream.CopyTo(fileOut);
    }

    // Write a short report
    using (StreamWriter writer = new StreamWriter(outputReportPath))
    {
        writer.WriteLine($"Font Name: {font.FontName}");
        writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
        writer.WriteLine($"Rendered Image: {outputImagePath}");
    }

    // Summary to console
    Console.WriteLine($"Rendered text using font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to \"{outputImagePath}\".");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
