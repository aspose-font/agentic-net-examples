using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-Regular-subset.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the source TTF font
    var fontDef = new FontDefinition(FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);
    TtfFont ttfFont = (TtfFont)font;

    // Define characters to keep in the subset
    string subsetText = "Hello World 123";
    ICollection<uint> charCodes = subsetText.Select(ch => (uint)ch).ToArray();

    // Create subset using the limiting character set
    Font subsetFont = ttfFont.Convert(FontType.TTF, charCodes);

    // Save the subset font
    subsetFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Original font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
    Console.WriteLine($"Subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs)");
    Console.WriteLine($"Subset saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
