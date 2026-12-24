using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/CapHeight.xml";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    int capHeight = 0;
    try
    {
        var ttfTables = ((dynamic)font).TtfTables;
        if (ttfTables != null)
        {
            var os2Table = ttfTables.Os2Table;
            if (os2Table != null)
            {
                capHeight = os2Table.SCapHeight;
            }
        }
    }
    catch
    {
        // If any part of the table chain is unavailable, keep capHeight as 0
    }

    var xml = new XElement("CapHeight", capHeight);
    var doc = new XDocument(xml);
    using (var stream = File.Create(outputPath))
    {
        doc.Save(stream);
    }

    Console.WriteLine($"Loaded font: {font.FontName} ({font.NumGlyphs} glyphs). CapHeight={capHeight}. Saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
