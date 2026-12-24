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
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/UniqueIDReport.txt";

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

            // Cast to TtfFont to access the name table
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the Unique Font Identifier (Name ID 3)
            var nameTable = ttfFont.TtfTables.NameTable;
            var mlString = nameTable.GetMultiLanguageNameById(TtfNameTable.NameId.UniqueFontId);
            string identifier = mlString?.GetEnglishString() ?? "Unique Font Identifier not found";

            // Write the result to the report file
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("Unique Font Identifier:");
                writer.WriteLine(identifier);
            }

            // Summary output
            Console.WriteLine($"Font: {ttfFont.FontName}");
            Console.WriteLine($"Unique Font Identifier written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
