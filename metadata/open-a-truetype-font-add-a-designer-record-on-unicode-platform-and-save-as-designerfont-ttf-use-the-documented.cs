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
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/DesignerFont.ttf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            var ttfFont = (TtfFont)font;
            var nameTable = ttfFont.TtfTables.NameTable;

            // Designer name ID = 10 (per TrueType spec)
            var designerNameId = (TtfNameTable.NameId)10;
            var platformId = TtfNameTable.PlatformId.Unicode;
            int platformSpecificId = 0; // Unicode BMP
            int languageId = 0; // Default language (English)
            string designerName = "John Doe";

            nameTable.AddName(designerNameId, platformId, platformSpecificId, languageId, designerName);

            font.Save(outputPath);

            Console.WriteLine($"Added Designer name \"{designerName}\" to font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
