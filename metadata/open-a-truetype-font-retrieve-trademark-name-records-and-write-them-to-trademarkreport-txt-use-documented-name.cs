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
            string outputPath = "output/TrademarkReport.txt";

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

            // Cast to TtfFont to access name table
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Failed to cast loaded font to TtfFont.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the Trademark name record (Name ID 7)
            const ushort trademarkNameId = 7;
            var nameTable = ttfFont.TtfTables.NameTable;
            var mlString = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)trademarkNameId);
            string trademarkText = mlString?.GetEnglishString() ?? "Trademark name not found.";

            // Write the result to the report file
            File.WriteAllText(outputPath, trademarkText);

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Trademark name written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
