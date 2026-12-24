using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/symbolic.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load the font using FontDefinition
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Determine symbolic status (cast to TtfFont)
    bool isSymbolic = false;
    if (font is TtfFont ttfFont)
    {
        isSymbolic = ttfFont.IsSymbolic;
    }
    else
    {
        // If not a TtfFont, treat as non‑symbolic
        isSymbolic = false;
    }

    // Prepare CSV content
    string csvHeader = "FontName,IsSymbolic";
    string csvLine = $"{font.FontName},{(isSymbolic ? "Symbolic" : "Non-symbolic")}";
    string csvContent = $"{csvHeader}{Environment.NewLine}{csvLine}";

    // Write CSV file
    File.WriteAllText(outputPath, csvContent);

    // Summary output
    Console.WriteLine($"{font.FontName}: {(isSymbolic ? "Symbolic" : "Non-symbolic")} written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
