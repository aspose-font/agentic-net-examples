using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

try
{
    // Input font (must be one of the safe samples)
    string inputPath = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output directory for glyph ID files
    string outputDir = "output";
    Directory.CreateDirectory(outputDir);

    // Open the font
    Font font = Font.Open(FontType.OTF, inputPath);

    // Summary of the loaded font
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");

    // Decode glyph IDs for uppercase A-Z and write each to a separate text file
    for (char ch = 'A'; ch <= 'Z'; ch++)
    {
        uint unicode = ch;
        GlyphId glyphId = font.Encoding.UnicodeToGid(unicode);

        string outPath = Path.Combine(outputDir, $"{ch}.txt");
        // Ensure the directory exists (unconditional as required)
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));

        File.WriteAllText(outPath, glyphId.ToString());
    }

    Console.WriteLine($"Decoded glyph IDs for A-Z written to folder: {outputDir}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
