using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input WOFF2 font path (hardcoded)
    string inputPath = "samples/Montserrat-Regular.woff2";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Open the WOFF2 font (read as TTF with "woff2" extension)
    var fontDefinition = new FontDefinition(FontType.TTF, "woff2", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fontDefinition);

    // Output TTF path (hardcoded)
    string outputPath = "output/Converted.ttf";

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Save the font as TTF using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
