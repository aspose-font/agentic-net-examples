using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/unicode_to_glyph.json";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The selected font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable == null)
            {
                Console.Error.WriteLine("CMap table not found.");
                Environment.ExitCode = 1;
                return;
            }

            var unicodeSubTable = cmapTable.FindUnicodeTable();
            if (unicodeSubTable == null)
            {
                Console.Error.WriteLine("Unicode CMap sub‑table not found.");
                Environment.ExitCode = 1;
                return;
            }

            var allCodes = new HashSet<uint>(unicodeSubTable.GetAllCodes());

            var mapping = new Dictionary<string, uint?>();
            foreach (var code in allCodes)
            {
                GlyphId gid = font.Encoding.UnicodeToGid(code);
                uint? gidValue = null;
                if (gid != null)
                {
                    var uintId = gid.ToGlyphUInt32Id();
                    if (uintId != null)
                    {
                        gidValue = uintId.Value;
                    }
                }

                string key = char.ConvertFromUtf32((int)code);
                mapping[key] = gidValue;
            }

            string json = JsonSerializer.Serialize(mapping, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – mapping written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
