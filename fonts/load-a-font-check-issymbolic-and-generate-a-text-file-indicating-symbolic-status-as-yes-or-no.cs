using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/symbolic.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );

    Font font = Font.Open(fontDef);

    // Determine symbolic status (only applicable to TTF fonts)
    bool isSymbolic = false;
    if (font is TtfFont ttfFont)
    {
        isSymbolic = ttfFont.IsSymbolic;
    }

    // Write result to output text file
    File.WriteAllText(outputPath, isSymbolic ? "Yes" : "No");

    // Print summary
    Console.WriteLine($"{font.FontName} symbolic: {(isSymbolic ? "Yes" : "No")}");
    Console.WriteLine($"Result written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
