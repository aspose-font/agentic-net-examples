using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/Montserrat-Regular_cmap_count.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The opened font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable == null)
            {
                Console.Error.WriteLine("CMap table not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            var unicodeSubTable = cmapTable.FindUnicodeTable();
            if (unicodeSubTable == null)
            {
                Console.Error.WriteLine("Unicode CMap subtable not found.");
                Environment.ExitCode = 1;
                return;
            }

            var codes = unicodeSubTable.GetAllCodes();
            int cmapEntryCount = codes?.Count ?? 0;

            File.WriteAllText(outputPath, cmapEntryCount.ToString());

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - CMap entries: {cmapEntryCount}, written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
