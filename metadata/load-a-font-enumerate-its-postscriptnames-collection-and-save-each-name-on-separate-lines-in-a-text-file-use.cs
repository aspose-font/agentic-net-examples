using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/postscript_names.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the font
    var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDef);

    // Retrieve PostscriptNames
    MultiLanguageString postscriptNames = font.PostscriptNames;
    string[] strings = postscriptNames.GetAllStrings();
    int[] languageIds = postscriptNames.GetAllLanguageIds();

    // Prepare lines for output
    string[] lines;
    if (strings.Length == 0)
    {
        lines = new[] { "No Postscript names found." };
    }
    else
    {
        lines = new string[strings.Length];
        for (int i = 0; i < strings.Length; i++)
        {
            lines[i] = $"{languageIds[i]}: {strings[i]}";
        }
    }

    // Write to output file
    File.WriteAllLines(outputPath, lines);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – Postscript names saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
