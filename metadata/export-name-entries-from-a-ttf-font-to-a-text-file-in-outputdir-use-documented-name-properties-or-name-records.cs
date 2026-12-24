using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);

            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var nameTable = ttfFont.TtfTables.NameTable;
            var records = nameTable.GetAllNameRecords();

            string outputPath = "output/name_entries.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var rec in records)
                {
                    var nameIdProp = rec.GetType().GetProperty("NameId");
                    var platformIdProp = rec.GetType().GetProperty("PlatformId");
                    var languageIdProp = rec.GetType().GetProperty("LanguageId");
                    var nameProp = rec.GetType().GetProperty("Name");

                    string nameId = nameIdProp?.GetValue(rec)?.ToString() ?? "N/A";
                    string platformId = platformIdProp?.GetValue(rec)?.ToString() ?? "N/A";
                    string languageId = languageIdProp?.GetValue(rec)?.ToString() ?? "N/A";
                    string name = nameProp?.GetValue(rec)?.ToString() ?? "N/A";

                    writer.WriteLine($"NameId: {nameId}, PlatformId: {platformId}, LanguageId: {languageId}, Name: {name}");
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - name entries exported to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
