using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath1 = "samples/Montserrat-Regular.ttf";
    string inputPath2 = "samples/Montserrat-Bold.ttf";
    string outputPath = "output/merged.ttf";

    // Verify input files exist
    if (!File.Exists(inputPath1))
    {
        Console.Error.WriteLine($"File not found: {inputPath1}");
        Environment.ExitCode = 1;
        return;
    }
    if (!File.Exists(inputPath2))
    {
        Console.Error.WriteLine($"File not found: {inputPath2}");
        Environment.ExitCode = 1;
        return;
    }

    // Load first font
    var fd1 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath1)));
    Font font1 = Font.Open(fd1);

    // Load second font
    var fd2 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath2)));
    Font font2 = Font.Open(fd2);

    // Merge fonts by creating a new FontDefinition with both file definitions
    var mergedDef = new FontDefinition(FontType.TTF, new FontFileDefinition[] { fd1.FileDefinitions[0], fd2.FileDefinitions[0] });
    Font mergedFont = Font.Open(mergedDef);

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save merged font
    mergedFont.Save(outputPath);

    // Report
    Console.WriteLine($"Merged font saved to: {outputPath}");
    Console.WriteLine($"{font1.FontName}: {font1.NumGlyphs} glyphs");
    Console.WriteLine($"{font2.FontName}: {font2.NumGlyphs} glyphs");
    Console.WriteLine($"Merged font glyph count: {mergedFont.NumGlyphs}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
