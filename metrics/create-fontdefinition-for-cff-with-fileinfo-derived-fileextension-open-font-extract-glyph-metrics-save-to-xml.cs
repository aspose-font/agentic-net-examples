using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Cff;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/metrics.xml";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fileInfo = new FileInfo(inputPath);
            var fontFileDef = new FontFileDefinition(fileInfo);
            var fontDef = new FontDefinition(FontType.CFF, fontFileDef);

            Font font = Font.Open(fontDef);
            var cffFont = font as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            var characters = new List<char> { 'A', 'V', 'W', 'a', 'v', 'w' };
            var glyphElements = new List<XElement>();

            foreach (char ch in characters)
            {
                uint unicode = ch;
                GlyphId gid = cffFont.Encoding.UnicodeToGid(unicode);
                if (gid == null)
                {
                    continue;
                }

                double width = cffFont.Metrics.GetGlyphWidth(gid);
                var glyphElem = new XElement("Glyph",
                    new XAttribute("Char", ch),
                    new XAttribute("Unicode", unicode),
                    new XAttribute("GlyphId", gid.ToString()),
                    new XAttribute("Width", width));
                glyphElements.Add(glyphElem);
            }

            var kerningPairs = new List<(char left, char right)> { ('A', 'V'), ('A', 'W'), ('V', 'A') };
            var kerningElements = new List<XElement>();

            foreach (var pair in kerningPairs)
            {
                GlyphId leftGid = cffFont.Encoding.UnicodeToGid(pair.left);
                GlyphId rightGid = cffFont.Encoding.UnicodeToGid(pair.right);
                if (leftGid == null || rightGid == null)
                {
                    continue;
                }

                double kerning = cffFont.Metrics.GetKerningValue(leftGid, rightGid);
                var kernElem = new XElement("Kerning",
                    new XAttribute("LeftChar", pair.left),
                    new XAttribute("RightChar", pair.right),
                    new XAttribute("LeftGlyphId", leftGid.ToString()),
                    new XAttribute("RightGlyphId", rightGid.ToString()),
                    new XAttribute("Value", kerning));
                kerningElements.Add(kernElem);
            }

            var doc = new XDocument(
                new XElement("FontMetrics",
                    new XAttribute("FontName", cffFont.FontName),
                    new XAttribute("NumGlyphs", cffFont.NumGlyphs),
                    new XElement("Glyphs", glyphElements),
                    new XElement("Kernings", kerningElements)
                )
            );

            using (var stream = File.Create(outputPath))
            {
                doc.Save(stream);
            }

            Console.WriteLine($"Processed font '{cffFont.FontName}' ({cffFont.NumGlyphs} glyphs). Metrics saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
