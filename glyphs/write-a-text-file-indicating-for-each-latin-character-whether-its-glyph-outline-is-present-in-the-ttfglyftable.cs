using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/latin-glyphs.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using a FontDefinition with correct extension
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TtfGlyfTable
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var glyfTable = ttfFont.TtfTables.GlyfTable;
            if (glyfTable == null)
            {
                Console.Error.WriteLine("Glyf table not available.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare Latin characters (A-Z, a-z)
            var latinChars = new char[52];
            int idx = 0;
            for (char c = 'A'; c <= 'Z'; c++) latinChars[idx++] = c;
            for (char c = 'a'; c <= 'z'; c++) latinChars[idx++] = c;

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (char ch in latinChars)
                {
                    string text = ch.ToString();
                    GlyphId[] glyphIds = font.GetGlyphsForText(text);
                    bool hasOutline = false;

                    if (glyphIds != null && glyphIds.Length > 0)
                    {
                        GlyphId gid = glyphIds[0];
                        uint glyphUInt = gid.ToGlyphUInt32Id().Value;
                        int glyphIndex = (int)glyphUInt;
                        hasOutline = glyfTable.ContainsGlyph(glyphIndex);
                    }

                    writer.WriteLine($"{ch}: {(hasOutline ? "present" : "missing")}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
