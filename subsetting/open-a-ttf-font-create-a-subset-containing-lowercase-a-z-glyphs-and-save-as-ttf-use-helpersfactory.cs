using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/MontserratSubset.ttf";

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
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font baseFont = Font.Open(fontDef);
    if (baseFont is not TtfFont sourceTtf)
    {
        Console.Error.WriteLine("The loaded font is not a TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Prepare Unicode code points for lowercase a‑z
    string chars = "abcdefghijklmnopqrstuvwxyz";
    ICollection<uint> unicodeSet = chars.Select(c => (uint)c).ToList();

    // Create subset using the Convert overload with limiting character set
    Font subsetFont = sourceTtf.Convert(FontType.TTF, unicodeSet);
    if (subsetFont is not TtfFont subsetTtf)
    {
        Console.Error.WriteLine("Failed to create subset TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Save the subset font
    subsetTtf.Save(outputPath);

    // Summary output
    Console.WriteLine($"Original font: {sourceTtf.FontName} ({sourceTtf.NumGlyphs} glyphs)");
    Console.WriteLine($"Subset font saved to: {outputPath}");
    Console.WriteLine($"Subset glyph count: {subsetTtf.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
