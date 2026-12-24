using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Renderers;

try
{
    // Input font path (must be a font that works with RenderingUtils.DrawText)
    string inputPath = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output paths
    string pngOutputPath = "output/rendered.png";
    string reportOutputPath = "output/report.txt";

    // Ensure output directories exist
    Directory.CreateDirectory(Path.GetDirectoryName(pngOutputPath));
    Directory.CreateDirectory(Path.GetDirectoryName(reportOutputPath));

    // Load the font
    Font font = Font.Open(FontType.OTF, inputPath);

    // Text to render
    string text = "Hello, Aspose Font!";
    double fontSize = 48.0;
    var lineSpacingType = RenderingUtils.LineSpacingType.Pixels;
    int lineSpacingValue = 0;
    int maxWidth = 800;

    // Render text to a PNG stream
    using Stream imageStream = RenderingUtils.DrawText(
        font,
        text,
        fontSize,
        lineSpacingType,
        lineSpacingValue,
        maxWidth);

    // Save PNG file
    using (FileStream fileStream = new FileStream(pngOutputPath, FileMode.Create, FileAccess.Write))
    {
        imageStream.CopyTo(fileStream);
    }

    // Write a simple text report
    using (StreamWriter writer = new StreamWriter(reportOutputPath))
    {
        writer.WriteLine($"Font Name: {font.FontName}");
        writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
        writer.WriteLine($"Rendered Text: \"{text}\"");
        writer.WriteLine($"Output PNG: {pngOutputPath}");
    }

    // Summary to console
    Console.WriteLine($"Rendered \"{text}\" to {pngOutputPath} using font {font.FontName} ({font.NumGlyphs} glyphs).");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
