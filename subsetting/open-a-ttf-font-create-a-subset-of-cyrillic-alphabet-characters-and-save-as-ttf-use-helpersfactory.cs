using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Cyrillic.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TTF font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    var ttfFont = (TtfFont)font;

    // Build Cyrillic Unicode code points (U+0400 .. U+04FF)
    var cyrillicCodes = new List<uint>();
    for (uint code = 0x0400; code <= 0x04FF; code++)
    {
        cyrillicCodes.Add(code);
    }

    // Create subset using explicit character set overload
    Font subsetFont = ttfFont.Convert(FontType.TTF, cyrillicCodes);

    // Save the subset font
    subsetFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Subset created: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
