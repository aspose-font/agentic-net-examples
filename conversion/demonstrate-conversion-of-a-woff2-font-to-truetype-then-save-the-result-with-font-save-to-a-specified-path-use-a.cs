using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/Montserrat-Regular.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the WOFF2 font (treated as TTF type)
    var fontDefinition = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath))
    );
    Font woff2Font = Font.Open(fontDefinition);

    // Convert to TrueType (TTF)
    Font ttfFont = woff2Font.Convert(FontType.TTF);

    // Save the converted TTF font
    ttfFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
    Console.WriteLine($"Font name: {ttfFont.FontName}");
    Console.WriteLine($"Glyph count: {ttfFont.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
