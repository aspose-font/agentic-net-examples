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
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/AllStringsReport.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access the name table via TtfTables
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
                Console.Error.WriteLine("Name table not available in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Write all name records (language strings) to the report
            using (var writer = new StreamWriter(outputPath))
            {
                for (ushort id = 0; id <= 20; id++)
                {
                    var mlString = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)id);
                    if (mlString == null || mlString.IsEmpty)
                    {
                        writer.WriteLine($"NameId {id}: (no entry)");
                    }
                    else
                    {
                        int[] languageIds = mlString.GetAllLanguageIds();
                        string[] strings = mlString.GetAllStrings();

                        for (int i = 0; i < strings.Length; i++)
                        {
                            int langId = (i < languageIds.Length) ? languageIds[i] : -1;
                            writer.WriteLine($"NameId {id}, LanguageId {langId}: {strings[i]}");
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. Report written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
