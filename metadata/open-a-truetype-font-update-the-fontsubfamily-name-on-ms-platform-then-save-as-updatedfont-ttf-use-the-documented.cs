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
            string outputPath = "output/UpdatedFont.ttf";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            var ttfFont = (TtfFont)font;

            // Update FontSubfamily name on Microsoft platform (platformSpecificId=1, languageId=1033)
            ttfFont.TtfTables.NameTable.AddName(
                TtfNameTable.NameId.FontSubfamily,
                TtfNameTable.PlatformId.Microsoft,
                1,
                1033,
                "UpdatedSubfamily");

            ttfFont.Save(outputPath);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) updated and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
