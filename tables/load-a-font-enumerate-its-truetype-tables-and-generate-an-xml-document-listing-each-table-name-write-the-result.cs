using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/tables.xml";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    // Load the font using Aspose.Font
    var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Parse TrueType table directory from the font file
    var tables = new List<string>();
    using (var stream = File.OpenRead(inputPath))
    {
        byte[] buffer = new byte[4];

        // sfnt version (4 bytes)
        stream.Read(buffer, 0, 4);

        // numTables (2 bytes, big-endian)
        stream.Read(buffer, 0, 2);
        ushort numTables = (ushort)((buffer[0] << 8) | buffer[1]);

        // skip searchRange, entrySelector, rangeShift (6 bytes)
        stream.Seek(6, SeekOrigin.Current);

        for (int i = 0; i < numTables; i++)
        {
            // tag (4 bytes)
            byte[] tagBytes = new byte[4];
            stream.Read(tagBytes, 0, 4);
            string tag = System.Text.Encoding.ASCII.GetString(tagBytes);
            tables.Add(tag);

            // skip checksum, offset, length (12 bytes)
            stream.Seek(12, SeekOrigin.Current);
        }
    }

    // Generate XML document listing table names
    var doc = new XDocument(
        new XElement("Tables",
            tables.Select(t => new XElement("Table", new XAttribute("name", t)))
        )
    );

    doc.Save(outputPath);

    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - {tables.Count} tables saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
