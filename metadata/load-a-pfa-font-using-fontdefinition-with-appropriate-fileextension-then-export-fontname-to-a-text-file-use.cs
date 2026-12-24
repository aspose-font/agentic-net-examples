using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Input font path (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output text file path (hard‑coded)
    string outputPath = "output/fontname.txt";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create a stream source for the font file
    var streamSource = new FileSystemStreamSource(inputPath);

    // Create a FontFileDefinition with the correct extension for a TrueType font
    var fileDef = new FontFileDefinition("ttf", streamSource);

    // Build a FontDefinition for a TrueType font
    var fontDef = new FontDefinition(FontType.TTF, fileDef);

    // Open the font using the definition
    Font font = Font.Open(fontDef);

    // Retrieve the font name
    string fontName = font.FontName ?? "<no name>";

    // Write the font name to the output file
    File.WriteAllText(outputPath, fontName);

    // Summary output
    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs)");
    Console.WriteLine($"Font name written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
