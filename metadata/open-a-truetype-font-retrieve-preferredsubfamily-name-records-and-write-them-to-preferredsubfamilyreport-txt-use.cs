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
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/PreferredSubfamilyReport.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access name table via TtfTables
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve Preferred Subfamily (Name ID 2)
            var nameTable = ttfFont.TtfTables.NameTable;
            var prefSubfamilyMulti = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)2);
            string prefSubfamily = prefSubfamilyMulti?.GetEnglishString() ?? "(not found)";

            // Write report
            string reportContent = $"Font Name: {font.FontName}{Environment.NewLine}Preferred Subfamily: {prefSubfamily}{Environment.NewLine}";
            File.WriteAllText(outputPath, reportContent);

            // Summary output
            Console.WriteLine($"Processed font \"{font.FontName}\". Preferred Subfamily: {prefSubfamily}. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
