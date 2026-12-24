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
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/FixedFont.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font is TtfFont ttfFont)
            {
                var nameTable = ttfFont.TtfTables.NameTable;

                // Add or update the Description name record (Name ID 13) for Microsoft platform, Unicode BMP (platformSpecificId = 1), English (languageId = 0x0409)
                nameTable.AddName(
                    TtfNameTable.NameId.Description,
                    TtfNameTable.PlatformId.Microsoft,
                    1,
                    0x0409,
                    "Added description by Aspose.Font example");

                ttfFont.Save(outputPath);
            }
            else
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
