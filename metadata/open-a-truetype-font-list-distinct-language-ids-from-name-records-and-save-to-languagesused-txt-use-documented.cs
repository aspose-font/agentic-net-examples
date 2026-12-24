using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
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
        const string outputPath = "output/LanguagesUsed.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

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

            var nameTable = ttfFont.TtfTables.NameTable;
            var languageIds = new HashSet<ushort>();

            foreach (TtfNameTable.NameId nameId in Enum.GetValues(typeof(TtfNameTable.NameId)))
            {
                var records = nameTable.GetNameRecordsByNameId(nameId);
                if (records != null)
                {
                    foreach (var rec in records)
                    {
                        languageIds.Add(rec.LanguageId);
                    }
                }
            }

            var distinctLangIds = languageIds.OrderBy(id => id).ToArray();

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var id in distinctLangIds)
                {
                    writer.WriteLine(id);
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Distinct language IDs: {string.Join(", ", distinctLangIds)}");
            Console.WriteLine($"Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
