using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/MontserratConverted.ttf";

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
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font sourceFont = Font.Open(fontDefinition);

    // Convert to TrueType
    Font ttfFont = sourceFont.Convert(FontType.TTF);

    // Rename the font
    ttfFont.FontName = "MontserratConverted";

    // Save the converted font
    ttfFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Converted '{sourceFont.FontName}' ({sourceFont.NumGlyphs} glyphs) to TTF as '{ttfFont.FontName}'. Saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
