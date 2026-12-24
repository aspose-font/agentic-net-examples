using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.cff";
    string outputPath = "output/font_metadata.xml";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load CFF font from byte array
    byte[] fontBytes = File.ReadAllBytes(inputPath);
    ByteContentStreamSource streamSource = new ByteContentStreamSource(fontBytes);
    FontDefinition fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);
    Font font = Font.Open(fontDef);

    // Extract metadata
    string fontName = font.FontName ?? "N/A";
    string fontFamily = font.FontFamily ?? "N/A";
    string style = font.Style ?? "N/A";
    int glyphCount = font.NumGlyphs;

    // Create XML document with metadata
    XDocument doc = new XDocument(
        new XElement("FontMetadata",
            new XElement("FontName", fontName),
            new XElement("FontFamily", fontFamily),
            new XElement("Style", style),
            new XElement("NumGlyphs", glyphCount)
        )
    );

    // Save XML to output file
    doc.Save(outputPath);

    // Summary output
    Console.WriteLine($"Loaded CFF font: {fontName}, {glyphCount} glyphs. Metadata saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
