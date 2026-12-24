using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        // Hardcoded paths
        string primaryFontPath = "samples/Montserrat-Regular.cff";
        string secondaryFontPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/kerning.xml";

        try
        {
            // Input validation
            if (!File.Exists(primaryFontPath))
            {
                Console.Error.WriteLine($"File not found: {primaryFontPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(secondaryFontPath))
            {
                Console.Error.WriteLine($"File not found: {secondaryFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load primary CFF font using FileInfo
            var primaryFileInfo = new FileInfo(primaryFontPath);
            var primaryFileDef = new FontFileDefinition(primaryFileInfo);
            var primaryFontDef = new FontDefinition(FontType.CFF, primaryFileDef);
            Font primaryFont = Font.Open(primaryFontDef);

            // Load secondary font (any supported format) to demonstrate handling missing glyphs
            Font secondaryFont = Font.Open(FontType.OTF, secondaryFontPath);

            // Define character pairs to query kerning for
            var characterPairs = new (char first, char second)[]
            {
                ('A', 'V'),
                ('T', 'o'),
                ('W', 'A')
            };

            // Build XML document
            var root = new XElement("KerningInfo");
            foreach (var (firstChar, secondChar) in characterPairs)
            {
                // Get glyph IDs from primary font
                GlyphId gidFirst = primaryFont.Encoding.UnicodeToGid(firstChar);
                GlyphId gidSecond = primaryFont.Encoding.UnicodeToGid(secondChar);

                // Verify glyphs exist in the primary font
                var glyphFirst = primaryFont.GlyphAccessor.GetGlyphById(gidFirst);
                var glyphSecond = primaryFont.GlyphAccessor.GetGlyphById(gidSecond);
                if (glyphFirst == null || glyphSecond == null)
                {
                    // Skip pair if any glyph is missing
                    continue;
                }

                // Retrieve kerning value (may be zero or negative)
                double kerningValue = primaryFont.Metrics.GetKerningValue(gidFirst, gidSecond);

                // Add to XML
                var pairElement = new XElement("Pair",
                    new XAttribute("first", firstChar),
                    new XAttribute("second", secondChar),
                    new XAttribute("value", kerningValue));
                root.Add(pairElement);
            }

            var doc = new XDocument(root);
            doc.Save(outputPath);

            // Summary output
            Console.WriteLine($"{primaryFont.FontName} ({primaryFont.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Kerning information saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
