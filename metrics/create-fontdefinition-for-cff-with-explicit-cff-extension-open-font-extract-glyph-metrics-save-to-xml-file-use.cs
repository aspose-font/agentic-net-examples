using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.xml";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontDefinition for CFF
            FontDefinition fd = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font fontBase = Font.Open(fd);
            if (fontBase == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to CffFont to access CFF‑specific members if needed
            CffFont font = fontBase as CffFont;
            if (font == null)
            {
                Console.Error.WriteLine("The opened font is not a CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to process
            string characters = "AVC"; // example set
            var glyphElements = new XElement("Glyphs");
            foreach (char ch in characters)
            {
                uint unicode = ch;
                GlyphId gid = font.Encoding.UnicodeToGid(unicode);
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Missing glyph, skip
                    continue;
                }

                double width = font.Metrics.GetGlyphWidth(gid);
                var glyphElem = new XElement("Glyph",
                    new XAttribute("char", ch),
                    new XAttribute("gid", gid.ToString()),
                    new XAttribute("width", width));
                glyphElements.Add(glyphElem);
            }

            // Kerning pairs to query
            var kerningPairs = new (char left, char right)[]
            {
                ('A','V'), ('A','C'), ('V','A')
            };
            var kerningElements = new XElement("KerningPairs");
            foreach (var (left, right) in kerningPairs)
            {
                uint leftUnicode = left;
                uint rightUnicode = right;
                GlyphId leftGid = font.Encoding.UnicodeToGid(leftUnicode);
                GlyphId rightGid = font.Encoding.UnicodeToGid(rightUnicode);

                // Ensure both glyphs exist
                if (font.GetGlyphById(leftGid) == null || font.GetGlyphById(rightGid) == null)
                {
                    continue;
                }

                double kerning = font.Metrics.GetKerningValue(leftGid, rightGid);
                var pairElem = new XElement("Pair",
                    new XAttribute("left", left),
                    new XAttribute("right", right),
                    new XAttribute("value", kerning));
                kerningElements.Add(pairElem);
            }

            // Build XML document
            var doc = new XDocument(
                new XElement("FontMetrics",
                    new XAttribute("name", font.FontName),
                    new XAttribute("glyphCount", font.NumGlyphs),
                    glyphElements,
                    kerningElements));

            // Save XML
            doc.Save(outputPath);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
