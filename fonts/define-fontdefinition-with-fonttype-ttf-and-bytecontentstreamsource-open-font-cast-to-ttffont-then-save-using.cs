using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Montserrat-Regular-converted.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load font using ByteContentStreamSource
    byte[] fontData = File.ReadAllBytes(inputPath);
    FontDefinition fontDef = new FontDefinition(FontType.TTF, "ttf", new ByteContentStreamSource(fontData));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont
    var ttfFont = font as Aspose.Font.Ttf.TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Loaded font is not a TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Save the font
    ttfFont.Save(outputPath);

    // Summary
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
