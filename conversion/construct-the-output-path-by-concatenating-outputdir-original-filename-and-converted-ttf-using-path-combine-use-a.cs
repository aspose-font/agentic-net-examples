using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input CFF font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.cff";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Build output path: output/<original filename>_converted.ttf
    string originalFileName = Path.GetFileNameWithoutExtension(inputPath);
    string outputPath = Path.Combine("output", $"{originalFileName}_converted.ttf");

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font cffFont = Font.Open(fontDefinition);

    // Convert to TTF
    Font ttfFont = cffFont.Convert(FontType.TTF);

    // Save converted font as TTF
    using (FileStream outStream = File.Create(outputPath))
    {
        ttfFont.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"Converted \"{cffFont.FontName}\" ({cffFont.NumGlyphs} glyphs) to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
