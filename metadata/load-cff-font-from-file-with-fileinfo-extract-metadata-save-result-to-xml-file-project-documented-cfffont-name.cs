using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/font-metadata.xml";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            string fontName = font.FontName ?? "N/A";
            string fontFamily = font.FontFamily ?? "N/A";
            string style = font.Style ?? "N/A";
            string postscriptNames = font.PostscriptNames?.ToString() ?? "N/A";
            string fontNames = font.FontNames?.ToString() ?? "N/A";
            int numGlyphs = font.NumGlyphs;

            var doc = new XDocument(
                new XElement("FontMetadata",
                    new XElement("FontName", fontName),
                    new XElement("FontFamily", fontFamily),
                    new XElement("Style", style),
                    new XElement("PostscriptNames", postscriptNames),
                    new XElement("FontNames", fontNames),
                    new XElement("NumGlyphs", numGlyphs)
                )
            );

            doc.Save(outputPath);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) metadata saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
