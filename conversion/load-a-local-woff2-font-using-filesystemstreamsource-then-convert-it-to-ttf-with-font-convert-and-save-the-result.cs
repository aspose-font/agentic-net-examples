using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using System;
using System.IO;

try
{
    // Input WOFF2 font
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Output TTF font
    string outputPath = "output/Montserrat-Regular.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open WOFF2 font (treated as TTF with "woff2" extension)
    var fontDefinition = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDefinition);

    // Convert to TTF
    Font ttfFont = font.Convert(FontType.TTF);

    // Save converted font using SaveToFormat
    using var outStream = File.Create(outputPath);
    ttfFont.SaveToFormat(outStream, FontSavingFormats.TTF);

    // Summary
    Console.WriteLine($"Converted {font.FontName} ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
