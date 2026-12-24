using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Input WOFF2 font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Read file bytes and create ByteContentStreamSource
    byte[] fileBytes = File.ReadAllBytes(inputPath);
    var byteSource = new ByteContentStreamSource(fileBytes);

    // Create FontDefinition for WOFF2 (treated as TTF with "woff2" extension)
    var fontDef = new FontDefinition(FontType.TTF, "woff2", byteSource);

    // Open the font
    Font font = Font.Open(fontDef);

    // Output TTF path (hardcoded)
    string outputPath = "output/Montserrat-Regular.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the font as TTF using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
