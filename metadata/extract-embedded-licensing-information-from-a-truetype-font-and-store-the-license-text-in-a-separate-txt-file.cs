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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/license.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font using FontDefinition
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

            // Cast to TtfFont to access the name table via TtfTables
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the license description (Name ID 13) from the name table
            ushort licenseNameId = 13; // License Description per TrueType spec
            var nameTable = ttfFont.TtfTables?.NameTable;
            MultiLanguageString licenseMls = null;
            if (nameTable != null)
            {
                licenseMls = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)licenseNameId);
            }

            string licenseText = licenseMls?.GetEnglishString();

            if (string.IsNullOrEmpty(licenseText))
            {
                licenseText = "License description not found.";
            }

            // Write the license text to the output file
            File.WriteAllText(outputPath, licenseText);

            // Print summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
