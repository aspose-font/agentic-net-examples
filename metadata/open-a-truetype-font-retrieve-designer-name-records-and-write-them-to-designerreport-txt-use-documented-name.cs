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
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/DesignerReport.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));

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

            var nameTable = ttfFont.TtfTables?.NameTable;
            if (nameTable == null)
            {
                Console.Error.WriteLine("Name table not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Designer name ID is 10 according to the TrueType spec
            var designerId = (TtfNameTable.NameId)10;
            var mlString = nameTable.GetMultiLanguageNameById(designerId);
            string designer = mlString?.GetEnglishString() ?? "Not found";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllText(outputPath, $"Designer: {designer}");

            Console.WriteLine($"Font: {font.FontName}, Designer: {designer}");
            Console.WriteLine($"Report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
