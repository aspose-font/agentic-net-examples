using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/fontinfo.csv";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load font via FileInfo and create FontFileDefinition with explicit "ttf" extension
    FileInfo fileInfo = new FileInfo(inputPath);
    FontFileDefinition fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(fileInfo.FullName));

    // Create FontDefinition and open the font
    FontDefinition fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);

    // Gather information
    string fontName = font.FontName;
    int glyphCount = font.NumGlyphs;
    string fileExtension = fileDef.FileExtension;

    // Write CSV
    using (var writer = new StreamWriter(outputPath, false))
    {
        writer.WriteLine("FontName,NumGlyphs,FileExtension");
        writer.WriteLine($"{fontName},{glyphCount},{fileExtension}");
    }

    // Summary output
    Console.WriteLine($"Processed {fontName} ({glyphCount} glyphs). CSV saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
