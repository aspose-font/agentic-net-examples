using System;
using System.IO;
using System.Reflection;
using System.Xml;
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/hhea.xml";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

    // Load the TrueType font
    Font font = Font.Open(FontType.TTF, inputPath);
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
        Environment.ExitCode = 1;
        return;
    }

    // Access the Hhea table (may be null)
    var hheaTable = ttfFont.TtfTables?.HheaTable;

    // Write Hhea table data to XML
    using (XmlWriter writer = XmlWriter.Create(outputPath, new XmlWriterSettings { Indent = true }))
    {
        writer.WriteStartDocument();
        writer.WriteStartElement("HheaTable");

        if (hheaTable != null)
        {
            PropertyInfo[] properties = hheaTable.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in properties)
            {
                if (!prop.CanRead) continue;
                object? value;
                try
                {
                    value = prop.GetValue(hheaTable);
                }
                catch
                {
                    value = null;
                }
                writer.WriteElementString(prop.Name, value?.ToString() ?? string.Empty);
            }
        }

        writer.WriteEndElement(); // HheaTable
        writer.WriteEndDocument();
    }

    // Summary output
    Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - Hhea saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
