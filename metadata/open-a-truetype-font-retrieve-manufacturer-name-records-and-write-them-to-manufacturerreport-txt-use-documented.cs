using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/ManufacturerReport.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var nameTable = ttfFont.TtfTables.NameTable;
            var manufacturerMls = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)8);
            string manufacturer = manufacturerMls?.GetEnglishString() ?? "Not found";

            File.WriteAllText(outputPath, $"Manufacturer: {manufacturer}");

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Manufacturer report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
