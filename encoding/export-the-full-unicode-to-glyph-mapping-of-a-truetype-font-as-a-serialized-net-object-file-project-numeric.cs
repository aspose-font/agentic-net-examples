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

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var mapping = new Dictionary<uint, uint>();

            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable != null && font.Encoding != null)
            {
                var unicodeSubTable = cmapTable.FindUnicodeTable();
                if (unicodeSubTable != null)
                {
                    var codes = unicodeSubTable.GetAllCodes();
                    if (codes != null)
                    {
                        foreach (var code in codes)
                        {
                            if (!mapping.ContainsKey(code))
                            {
                                GlyphId gid = font.Encoding.UnicodeToGid(code);
                                uint glyphId = gid?.ToGlyphUInt32Id().Value ?? 0;
                                mapping[code] = glyphId;
                            }
                        }
                    }
                }
            }

            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                JsonSerializer.Serialize(fs, mapping);
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) mapping saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
