using System;
using System.IO;
using System.Xml;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font_names.xml";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast the loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve font name and postscript names
    string fontName = ttfFont.FontName ?? string.Empty;
    string postscriptNames = ttfFont.PostscriptNames?.ToString() ?? string.Empty;

    // Serialize to XML
    using (XmlWriter writer = XmlWriter.Create(outputPath, new XmlWriterSettings { Indent = true }))
    {
        writer.WriteStartDocument();
        writer.WriteStartElement("FontInfo");

        writer.WriteElementString("FontName", fontName);

        writer.WriteStartElement("PostscriptNames");
        writer.WriteString(postscriptNames);
        writer.WriteEndElement(); // PostscriptNames

        writer.WriteEndElement(); // FontInfo
        writer.WriteEndDocument();
    }

    // Summary output
    Console.WriteLine($"Font \"{fontName}\" processed. XML saved to \"{outputPath}\".");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
