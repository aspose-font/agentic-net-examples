using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/basic_latin_count.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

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
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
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

            // Find the Unicode subtable (platformId = 3, platformSpecificId = 1 or 10)
            var unicodeSubtable = cmapTable.FindUnicodeTable();
            if (unicodeSubtable == null)
            {
                Console.Error.WriteLine("Unicode cmap subtable not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Get all Unicode code points defined in this subtable
            var codes = unicodeSubtable.GetAllCodes();
            if (codes == null)
            {
                Console.Error.WriteLine("Failed to retrieve codes from cmap subtable.");
                Environment.ExitCode = 1;
                return;
            }

            int basicLatinCount = 0;
            foreach (uint code in codes)
            {
                if (code <= 0x7F)
                    basicLatinCount++;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, basicLatinCount.ToString());

            Console.WriteLine($"Font: {font.FontName}");
            Console.WriteLine($"Total glyphs: {font.NumGlyphs}");
            Console.WriteLine($"Basic Latin Unicode entries: {basicLatinCount}");
            Console.WriteLine($"Count saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
