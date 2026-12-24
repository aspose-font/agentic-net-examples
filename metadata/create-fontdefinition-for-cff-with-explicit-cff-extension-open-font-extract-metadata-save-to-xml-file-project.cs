using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/Montserrat-Regular.xml";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Create FontDefinition for CFF with explicit "cff" extension
    var fontDef = new FontDefinition(Aspose.Font.FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

    // Open the font
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? string.Empty;
    string fontFamily = font.FontFamily ?? string.Empty;
    string style = font.Style ?? string.Empty;
    int numGlyphs = font.NumGlyphs;
    string fontType = font.FontType.ToString();

    // Build XML document
    var doc = new XDocument(
        new XElement("FontMetadata",
            new XElement("FontName", fontName),
            new XElement("FontFamily", fontFamily),
            new XElement("Style", style),
            new XElement("NumGlyphs", numGlyphs),
            new XElement("FontType", fontType)
        )
    );

    // Save XML to file
    doc.Save(outputPath);

    // Summary output
    Console.WriteLine($"Processed font \"{fontName}\" ({numGlyphs} glyphs). Metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
