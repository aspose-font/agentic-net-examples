using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Cff;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/Montserrat-Regular-converted.ttf";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load CFF font from stream
    var fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));
    var fontDef = new FontDefinition(FontType.CFF, fileDef);
    Font cffFont = Font.Open(fontDef);

    // Convert to TrueType (TTF)
    Font convertedFont = cffFont.Convert(FontType.TTF);
    TtfFont ttfFont = convertedFont as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Conversion did not produce a TTF font.");
        Environment.ExitCode = 1;
        return;
    }

    // Save the converted TTF font
    ttfFont.Save(outputPath);

    // Summary output
    Console.WriteLine($"Converted '{cffFont.FontName}' ({cffFont.NumGlyphs} glyphs) to TTF.");
    Console.WriteLine($"Saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
