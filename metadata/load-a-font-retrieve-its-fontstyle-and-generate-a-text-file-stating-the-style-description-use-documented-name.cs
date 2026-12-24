using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/SourceCodePro-Regular.otf";
if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

string outputPath = "output/fontstyle.txt";

try
{
    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(
        FontType.OTF,
        new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Retrieve the font style
    var style = font.FontStyle;

    // Prepare content
    string content = $"Font Name: {font.FontName}{Environment.NewLine}Style: {style}";

    // Write to output file
    File.WriteAllText(outputPath, content);

    // Summary
    Console.WriteLine($"Processed font '{font.FontName}' with style '{style}'. Output saved to '{outputPath}'.");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
