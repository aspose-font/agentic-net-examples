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
    string outputPath = "output/subset.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the original TTF font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font originalFont = Font.Open(fontDef);
    var ttfFont = (TtfFont)originalFont;

    // Prepare character set for subsetting (example text)
    string subsetText = "Hello World";
    var charCodes = new List<uint>();
    foreach (char ch in subsetText)
    {
        charCodes.Add(ch);
    }

    // Create subset font
    Font subsetFont = ttfFont.Convert(FontType.TTF, charCodes);

    // Save subset font
    subsetFont.Save(outputPath);

    // Gather size information
    long originalSize = new FileInfo(inputPath).Length;
    long subsetSize = new FileInfo(outputPath).Length;

    // Print summary
    Console.WriteLine($"Original font: {originalFont.FontName} ({originalFont.NumGlyphs} glyphs, {originalSize} bytes)");
    Console.WriteLine($"Subset font: {subsetFont.FontName} ({subsetFont.NumGlyphs} glyphs, {subsetSize} bytes)");
    Console.WriteLine($"Saved subset to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
