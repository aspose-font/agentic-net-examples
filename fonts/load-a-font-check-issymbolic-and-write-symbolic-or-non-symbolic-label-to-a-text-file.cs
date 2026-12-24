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
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Determine symbolic status (specific to TtfFont)
    bool isSymbolic = false;
    if (font is TtfFont ttfFont)
    {
        isSymbolic = ttfFont.IsSymbolic;
    }

    string result = isSymbolic ? "Symbolic" : "Non-symbolic";

    // Write result to output file
    File.WriteAllText(outputPath, result);

    // Print summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {result} written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
