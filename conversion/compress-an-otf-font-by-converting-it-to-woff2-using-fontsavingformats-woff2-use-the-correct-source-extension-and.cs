using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font;
using System;
using System.IO;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.otf";
    string outputPath = "output/Montserrat-Regular.woff2";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open the OTF font
    var fontDefinition = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert to WOFF2 and save
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.WOFF2);
    }

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
