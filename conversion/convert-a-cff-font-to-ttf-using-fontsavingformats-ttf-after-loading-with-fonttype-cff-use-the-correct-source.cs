using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input CFF font (hard‑coded path)
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output TTF font (hard‑coded path)
    string outputPath = "output/Montserrat-Regular_converted.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the CFF font
    FontDefinition fontDefinition = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fontDefinition);

    // Convert and save as TTF
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary
    Console.WriteLine($"Converted '{font.FontName}' ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
