using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/Montserrat-Regular-modified.ttf";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

try
{
    // Open the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);

    // Retrieve original FontName
    string originalName = font.FontName ?? string.Empty;

    // Append custom suffix and assign back
    string suffix = "_Custom";
    font.FontName = originalName + suffix;

    // Save the modified font
    font.Save(outputPath);

    // Print summary
    Console.WriteLine($"Original FontName: {originalName}");
    Console.WriteLine($"New FontName: {font.FontName}");
    Console.WriteLine($"Glyph count: {font.NumGlyphs}");
    Console.WriteLine($"Saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
