using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/Montserrat-LatinSubset.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Cast to TtfFont (required for subset conversion)
    if (font is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("Loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Build a set of Unicode code points for basic Latin characters (U+0020 to U+007E)
    ICollection<uint> latinCodes = new List<uint>();
    for (uint code = 0x20; code <= 0x7E; code++)
    {
        latinCodes.Add(code);
    }

    // Create a subset font containing only the selected characters
    Font subsetFont = ttfFont.Convert(FontType.TTF, latinCodes);

    // Save the subset font
    subsetFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Subset created: {outputPath}");
    Console.WriteLine($"Original glyph count: {ttfFont.NumGlyphs}");
    Console.WriteLine($"Subset glyph count: {subsetFont.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
