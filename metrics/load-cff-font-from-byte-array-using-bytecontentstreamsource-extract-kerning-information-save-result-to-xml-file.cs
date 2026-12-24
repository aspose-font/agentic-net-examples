using System;
using System.IO;
using System.Xml.Linq;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/kerning.xml";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load CFF font from byte array using ByteContentStreamSource
            byte[] fontData = File.ReadAllBytes(inputPath);
            var byteSource = new ByteContentStreamSource(fontData);
            var fontDef = new FontDefinition(FontType.CFF, "cff", byteSource);
            Font font = Font.Open(fontDef);

            // Prepare character pairs to query kerning for
            var pairs = new List<string>
            {
                "AV",
                "To",
                "WA",
                "AA"
            };

            var kerningElements = new List<XElement>();

            foreach (var pair in pairs)
            {
                if (pair.Length != 2) continue;

                char firstChar = pair[0];
                char secondChar = pair[1];

                // Obtain glyph IDs using the font's encoding
                GlyphId gidFirst = font.Encoding.UnicodeToGid(firstChar);
                GlyphId gidSecond = font.Encoding.UnicodeToGid(secondChar);

                // Skip if either glyph ID is default (missing)
                if (gidFirst.Equals(default(GlyphId)) || gidSecond.Equals(default(GlyphId)))
                {
                    continue;
                }

                // Retrieve kerning value (may be zero or negative)
                double kerningValue = font.Metrics.GetKerningValue(gidFirst, gidSecond);

                var element = new XElement("Pair",
                    new XAttribute("first", firstChar),
                    new XAttribute("second", secondChar),
                    new XAttribute("value", kerningValue));

                kerningElements.Add(element);
            }

            // Build XML document
            var doc = new XDocument(
                new XElement("Kerning", kerningElements)
            );

            // Save XML to output file
            using (var stream = File.Create(outputPath))
            {
                doc.Save(stream);
            }

            // Summary output
            Console.WriteLine($"Processed {kerningElements.Count} kerning pairs from '{font.FontName}'. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
