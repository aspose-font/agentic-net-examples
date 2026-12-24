using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs; // baseline namespace
using Aspose.Font.TtfHelpers; // baseline namespace

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/UpdatedSubfamily.txt";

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
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            // Cast to TtfFont to access the name table via TtfTables
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the Font Subfamily (Name ID 2) from the name table
            const ushort subfamilyNameId = 2; // TrueType spec: 2 = Font Subfamily
            var nameTable = ttfFont.TtfTables.NameTable;
            var multiLangString = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)subfamilyNameId);
            string subfamilyText;

            if (multiLangString == null || multiLangString.IsEmpty)
            {
                subfamilyText = "Subfamily name not found.";
            }
            else
            {
                string english = multiLangString.GetEnglishString();
                if (string.IsNullOrEmpty(english))
                {
                    subfamilyText = "English subfamily name missing.";
                }
                else
                {
                    subfamilyText = english;
                }
            }

            // Write the result to the output file
            File.WriteAllText(outputPath, subfamilyText);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Subfamily written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
