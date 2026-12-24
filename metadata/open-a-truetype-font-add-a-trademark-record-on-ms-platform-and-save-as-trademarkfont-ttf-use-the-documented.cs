using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/TrademarkFont.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );
            Font font = Font.Open(fontDef);

            // Cast to TtfFont to access TTF specific tables
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the name table and add a Trademark record (Name ID 7) on Microsoft platform
            var nameTable = ttfFont.TtfTables.NameTable;
            const ushort trademarkNameId = 7; // Trademark per TrueType spec
            const int languageId = 1033;      // English (United States)
            const int platformSpecificId = 1; // Microsoft Unicode BMP
            nameTable.AddName(
                (TtfNameTable.NameId)trademarkNameId,
                TtfNameTable.PlatformId.Microsoft,
                platformSpecificId,
                languageId,
                "MyTrademark"
            );

            // Save the modified font
            font.Save(outputPath);

            // Summary output
            Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) updated with Trademark record.");
            Console.WriteLine($"Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
