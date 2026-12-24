using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input CFF font
    string inputPath = "samples/Montserrat-Regular.cff";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output WOFF font
    string outputPath = "output/CffToWoff_out.woff";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

    // Load CFF font
    var fontDefinition = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert and save to WOFF
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.WOFF);
    }

    // Summary
    Console.WriteLine($"Converted \"{font.FontName}\" ({font.NumGlyphs} glyphs) to WOFF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
