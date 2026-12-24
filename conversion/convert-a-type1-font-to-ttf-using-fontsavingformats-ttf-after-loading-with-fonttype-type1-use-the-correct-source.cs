using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/MontserratCffToTtf.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load CFF (Type1-like) font
    FontDefinition fontDefinition = new FontDefinition(
        FontType.CFF,
        new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
    );
    Font sourceFont = Font.Open(fontDefinition);

    // Convert to TTF
    Font ttfFont = sourceFont.Convert(FontType.TTF);

    // Save converted font using SaveToFormat
    using (FileStream outStream = File.Create(outputPath))
    {
        ttfFont.SaveToFormat(outStream, FontSavingFormats.TTF);
    }

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
