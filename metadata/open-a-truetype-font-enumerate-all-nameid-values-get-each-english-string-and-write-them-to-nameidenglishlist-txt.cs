using System;
using System.IO;
using System.Collections.Generic;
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
        const string outputPath = "output/NameIdEnglishList.txt";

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

            // Load the font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            // Cast to TtfFont to access TTF specific tables
            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the name table
            TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

            var lines = new List<string>();

            // Enumerate standard NameId values (0‑20)
            for (ushort id = 0; id <= 20; id++)
            {
                MultiLanguageString mlString = null;
                try
                {
                    var nameIdEnum = (TtfNameTable.NameId)id;
                    mlString = nameTable.GetMultiLanguageNameById(nameIdEnum);
                }
                catch
                {
                    // Treat any exception as missing entry
                }

                string english = mlString?.GetEnglishString();

                if (string.IsNullOrEmpty(english))
                {
                    lines.Add($"NameId {id}: <missing>");
                }
                else
                {
                    lines.Add($"NameId {id}: {english}");
                }
            }

            // Write results to file
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"Processed {lines.Count} name IDs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
