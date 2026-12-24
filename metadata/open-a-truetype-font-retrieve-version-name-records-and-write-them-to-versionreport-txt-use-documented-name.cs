using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/VersionReport.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the TrueType font
            var fileDef = new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath));
            var fontDef = new FontDefinition(FontType.TTF, fileDef);
            Font font = Font.Open(fontDef);

            // Cast to TtfFont to access name table
            var ttfFont = font as TtfFont;
            string versionString = "Not found";

            if (ttfFont != null)
            {
                var nameTable = ttfFont.TtfTables.NameTable;
                // Name ID 5 corresponds to the Version string in the 'name' table
                var versionRecord = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)5);
                if (versionRecord != null)
                {
                    // Retrieve the English version string if available
                    versionString = versionRecord.GetEnglishString() ?? "Not found";
                }
            }

            // Write report
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Glyph Count: {font.NumGlyphs}");
                writer.WriteLine($"Version Record: {versionString}");
            }

            Console.WriteLine($"Processed {font.FontName} ({font.NumGlyphs} glyphs). Version written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
