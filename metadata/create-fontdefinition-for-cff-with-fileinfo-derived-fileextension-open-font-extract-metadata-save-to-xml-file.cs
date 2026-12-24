using System;
using System.IO;
using System.Xml;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metadata.xml";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontFileDefinition from FileInfo (FileExtension derived automatically)
            var fileInfo = new FileInfo(inputPath);
            var fileDef = new FontFileDefinition(fileInfo);

            // Create FontDefinition for CFF font
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            // Open the font
            Font font = Font.Open(fontDef);

            // Extract metadata
            string fontName = font.FontName ?? "(none)";
            string fontFamily = font.FontFamily ?? "(none)";
            string style = font.Style ?? "(none)";
            string fontStyle = font.FontStyle.ToString();
            int glyphCount = font.NumGlyphs;

            // Write metadata to XML
            using (var writer = XmlWriter.Create(outputPath, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("FontMetadata");

                writer.WriteElementString("FontName", fontName);
                writer.WriteElementString("FontFamily", fontFamily);
                writer.WriteElementString("Style", style);
                writer.WriteElementString("FontStyle", fontStyle);
                writer.WriteElementString("GlyphCount", glyphCount.ToString());

                writer.WriteEndElement(); // FontMetadata
                writer.WriteEndDocument();
            }

            // Summary output
            Console.WriteLine($"Loaded CFF font \"{fontName}\" (family: {fontFamily}, style: {style}, glyphs: {glyphCount}).");
            Console.WriteLine($"Metadata saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
