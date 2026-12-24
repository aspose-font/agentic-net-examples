using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/vector_output.svg";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load WOFF font
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert and save to SVG
    using (FileStream outStream = File.Create(outputPath))
    {
        font.SaveToFormat(outStream, FontSavingFormats.SVG);
    }

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to SVG at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
