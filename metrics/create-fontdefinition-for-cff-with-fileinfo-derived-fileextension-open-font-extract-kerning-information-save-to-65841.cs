using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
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

            // Create FontFileDefinition from FileInfo (FileExtension derived automatically)
            var fileDef = new FontFileDefinition(new FileInfo(inputPath));

            // Create FontDefinition for CFF using the file definition
            var fontDef = new FontDefinition(FontType.CFF, fileDef);

            // Open the CFF font
            Font fontBase = Font.Open(fontDef);
            // Cast to CffFont to access Cff‑specific members
            CffFont cffFont = fontBase as CffFont;
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to load CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare a list of character pairs to query kerning for
            var charPairs = new (char first, char second)[]
            {
                ('A', 'V'), ('A', 'W'), ('A', 'Y'), ('T', 'o'), ('L', 'T'), ('F', 'i')
            };

            // Build XML document
            var root = new XElement("Kerning");

            foreach (var (first, second) in charPairs)
            {
                // Get glyph IDs for each character; handle missing glyphs
                GlyphId gidFirst = cffFont.Encoding.UnicodeToGid(first);
                GlyphId gidSecond = cffFont.Encoding.UnicodeToGid(second);

                if (gidFirst == null || gidSecond == null)
                {
                    // Skip pair if either glyph is missing
                    continue;
                }

                // Retrieve kerning value (may be zero or negative)
                double kerningValue = cffFont.Metrics.GetKerningValue(gidFirst, gidSecond);

                // Record the pair and its kerning value
                var pairElement = new XElement("Pair",
                    new XAttribute("first", first),
                    new XAttribute("second", second),
                    new XAttribute("value", kerningValue));

                root.Add(pairElement);
            }

            var doc = new XDocument(root);
            using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(stream);
            }

            // Summary output
            Console.WriteLine($"{cffFont.FontName} ({cffFont.NumGlyphs} glyphs) – kerning data saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
