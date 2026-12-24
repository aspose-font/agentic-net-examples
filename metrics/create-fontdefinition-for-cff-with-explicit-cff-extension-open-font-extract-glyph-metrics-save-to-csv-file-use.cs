using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Cff;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        // Hard‑coded paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/metrics.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Create FontDefinition for CFF with explicit extension
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font baseFont = Font.Open(fontDef);
            var cffFont = (CffFont)baseFont;

            // Characters to process (ensure they exist in the font)
            string characters = "AV";

            // Prepare CSV writer
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Character,GlyphId,Width,KerningWithNext");

                GlyphId[] glyphIds = cffFont.GetGlyphsForText(characters);
                for (int i = 0; i < characters.Length; i++)
                {
                    char ch = characters[i];
                    uint unicode = ch;
                    GlyphId gid = cffFont.Encoding.UnicodeToGid(unicode);

                    // If the glyph is missing, note it and continue
                    if (gid == null)
                    {
                        writer.WriteLine($"{ch},MISSING,,");
                        continue;
                    }

                    double width = cffFont.Metrics.GetGlyphWidth(gid);
                    string kerningStr = "";

                    // Compute kerning with the next character if possible
                    if (i + 1 < characters.Length)
                    {
                        char nextCh = characters[i + 1];
                        uint nextUnicode = nextCh;
                        GlyphId nextGid = cffFont.Encoding.UnicodeToGid(nextUnicode);
                        if (nextGid != null)
                        {
                            double kerning = cffFont.Metrics.GetKerningValue(gid, nextGid);
                            kerningStr = kerning.ToString();
                        }
                    }

                    writer.WriteLine($"{ch},{gid},{width},{kerningStr}");
                }
            }

            Console.WriteLine($"Processed font \"{cffFont.FontName}\" ({cffFont.NumGlyphs} glyphs). CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
