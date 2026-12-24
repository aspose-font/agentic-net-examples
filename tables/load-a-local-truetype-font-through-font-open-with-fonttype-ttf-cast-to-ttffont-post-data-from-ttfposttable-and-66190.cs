using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/postTable.json";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            if (font is not TtfFont ttfFont)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var postTable = ttfFont.TtfTables?.PostTable;
            if (postTable == null)
            {
                Console.Error.WriteLine("Post table not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            };
            string json = JsonSerializer.Serialize(postTable, jsonOptions);
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Font: {ttfFont.FontName}, Glyphs: {ttfFont.NumGlyphs}, Post table saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
