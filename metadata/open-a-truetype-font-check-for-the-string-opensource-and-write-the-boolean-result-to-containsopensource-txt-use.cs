using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/ContainsOpenSource.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    var fontDef = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDef);

    // Check for the string "OpenSource" in the font's name properties
    bool containsOpenSource = false;
    if (!string.IsNullOrEmpty(font.FontName) && font.FontName.Contains("OpenSource", StringComparison.OrdinalIgnoreCase))
        containsOpenSource = true;
    else if (font.FontFamily != null && font.FontFamily.Contains("OpenSource", StringComparison.OrdinalIgnoreCase))
        containsOpenSource = true;
    else if (font.FontNames != null)
    {
        // Fallback: inspect MultiLanguageString via its string representation if available
        string namesString = font.FontNames.ToString();
        if (!string.IsNullOrEmpty(namesString) && namesString.Contains("OpenSource", StringComparison.OrdinalIgnoreCase))
            containsOpenSource = true;
    }

    // Write result to output file
    File.WriteAllText(outputPath, containsOpenSource.ToString());

    // Summary output
    Console.WriteLine($"Font: {font.FontName}");
    Console.WriteLine($"Contains \"OpenSource\": {containsOpenSource}");
    Console.WriteLine($"Result written to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
