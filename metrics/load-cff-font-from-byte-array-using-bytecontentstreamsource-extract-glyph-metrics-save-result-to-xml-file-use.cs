using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.xml";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load CFF font from a byte array
            byte[] fontBytes = File.ReadAllBytes(inputPath);
            var fileDef = new FontFileDefinition("cff", new ByteContentStreamSource(fontBytes));
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font genericFont = Font.Open(fontDef);
            var cffFont = (CffFont)genericFont;

            // Characters to examine (choose a set that exists in the font)
            string characters = "AVW";

            // Obtain glyph IDs for the characters
            GlyphId[] glyphIds = cffFont.GetGlyphsForText(characters);

            // Prepare XML document
            var doc = new XDocument(
                new XElement("FontMetrics",
                    new XAttribute("FontName", cffFont.FontName ?? string.Empty),
                    new XAttribute("NumGlyphs", cffFont.NumGlyphs)));

            var glyphsElement = new XElement("Glyphs");
            foreach (var gid in glyphIds)
            {
                uint unicode = cffFont.Encoding.GidToUnicode(gid);
                string unicodeStr = unicode == 0 ? "N/A" : char.ConvertFromUtf32((int)unicode);
                double width = cffFont.Metrics.GetGlyphWidth(gid);

                var glyphElem = new XElement("Glyph",
                    new XAttribute("GlyphId", gid.ToString()),
                    new XAttribute("Unicode", unicodeStr),
                    new XAttribute("Width", width));

                glyphsElement.Add(glyphElem);
            }

            var kerningElement = new XElement("KerningPairs");
            for (int i = 0; i < glyphIds.Length; i++)
            {
                for (int j = i + 1; j < glyphIds.Length; j++)
                {
                    double kerning = cffFont.Metrics.GetKerningValue(glyphIds[i], glyphIds[j]);
                    var pairElem = new XElement("Pair",
                        new XAttribute("FirstGlyphId", glyphIds[i].ToString()),
                        new XAttribute("SecondGlyphId", glyphIds[j].ToString()),
                        new XAttribute("Kerning", kerning));
                    kerningElement.Add(pairElem);
                }
            }

            doc.Root?.Add(glyphsElement);
            doc.Root?.Add(kerningElement);

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save XML
            doc.Save(outputPath);

            // Summary output
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) processed. Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
