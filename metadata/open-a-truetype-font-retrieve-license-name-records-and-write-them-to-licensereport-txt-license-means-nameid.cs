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
            string outputPath = "output/LicenseReport.txt";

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

            // Cast to TtfFont to access the name table
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the name table
            TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

            // Name IDs for license information (TrueType spec)
            const ushort LicenseDescriptionId = 13; // License Description
            const ushort LicenseInfoUrlId = 14;    // License Info URL

            // Retrieve license description
            string licenseDescription = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)LicenseDescriptionId)?
                .GetEnglishString() ?? "Not present";

            // Retrieve license info URL
            string licenseInfoUrl = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)LicenseInfoUrlId)?
                .GetEnglishString() ?? "Not present";

            // Build report content
            string report = $"Font: {font.FontName}{Environment.NewLine}" +
                            $"License Description: {licenseDescription}{Environment.NewLine}" +
                            $"License Info URL: {licenseInfoUrl}{Environment.NewLine}";

            // Write report to file
            File.WriteAllText(outputPath, report);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
