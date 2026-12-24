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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font baseFont = Font.Open(fontDef);
    if (baseFont is not TtfFont ttfFont)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Define characters to keep in the subset
    string textToKeep = "Hello, World! 123";
    var charSet = new HashSet<uint>();
    foreach (char ch in textToKeep)
        charSet.Add(ch);

    // Create subset using Convert overload
    Font subsetFont = ttfFont.Convert(FontType.TTF, charSet);

    // Save the subset
    using (var outStream = File.Create(outputPath))
    {
        subsetFont.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"Original font: {ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs)");
    Console.WriteLine($"Subset font saved to: {outputPath} ({subsetFont.NumGlyphs} glyphs)");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
