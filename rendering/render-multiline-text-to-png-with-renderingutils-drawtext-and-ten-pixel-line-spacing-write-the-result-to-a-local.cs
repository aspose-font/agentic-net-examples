using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Input font path (must be a font that works with RenderingUtils.DrawText)
    string fontPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(fontPath))
    {
        Console.Error.WriteLine($"File not found: {fontPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Load the font
    var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(fontPath)));
    Font font = Font.Open(fontDef);

    // Text to render (multiline)
    string text = "Hello World!\nThis is a test.\nLine three.";
    double fontSize = 48; // points

    // Render text to a PNG stream (default line spacing)
    Stream renderedStream = RenderingUtils.DrawText(font, text, fontSize);

    // Output image path
    string imagePath = "output/result.png";
    Directory.CreateDirectory(Path.GetDirectoryName(imagePath));
    using (var fileStream = File.Create(imagePath))
    {
        renderedStream.CopyTo(fileStream);
    }

    // Write a simple text report
    string reportPath = "output/report.txt";
    Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
    using (var writer = new StreamWriter(reportPath))
    {
        writer.WriteLine($"Font Name: {font.FontName}");
        writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
        writer.WriteLine($"Rendered Image: {imagePath}");
    }

    // Summary output
    Console.WriteLine($"Rendered text to {imagePath} using font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Report written to {reportPath}.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
