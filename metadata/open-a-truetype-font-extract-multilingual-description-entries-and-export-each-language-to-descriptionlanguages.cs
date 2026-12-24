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
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/DescriptionLanguages.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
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

            // Access the name table
            var nameTable = ttfFont.TtfTables?.NameTable;
            if (nameTable == null)
            {
                Console.Error.WriteLine("Name table not available.");
                Environment.ExitCode = 1;
                return;
            }

            // Name ID 10 corresponds to Description
            const ushort descriptionNameId = 10;
            var description = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)descriptionNameId);

            using (var writer = new StreamWriter(outputPath))
            {
                if (description == null || description.IsEmpty)
                {
                    writer.WriteLine("No description records found.");
                }
                else
                {
                    int[] languageIds = description.GetAllLanguageIds();
                    foreach (int langId in languageIds)
                    {
                        string text = description.GetStringForLanguageId(langId);
                        if (string.IsNullOrEmpty(text))
                        {
                            writer.WriteLine($"Language ID {langId}: <Missing>");
                        }
                        else
                        {
                            writer.WriteLine($"Language ID {langId}: {text}");
                        }
                    }
                }
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Description exported to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
