using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Input and output paths (hard‑coded)
    string inputPath = "samples/Montserrat-Regular.woff2";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputPath = "output/Converted.ttf";
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Open WOFF2 font with a custom offset (0 in this case)
    var streamSource = new FileSystemStreamSource(inputPath);
    var fileDef = new FontFileDefinition("woff2", streamSource, 0);
    var fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Convert to TTF
    Font ttfFont = font.Convert(FontType.TTF);

    // Save the converted font using SaveToFormat
    using var outStream = File.Create(outputPath);
    ttfFont.SaveToFormat(outStream, FontSavingFormats.TTF);

    // Summary
    Console.WriteLine($"Converted \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF at {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
