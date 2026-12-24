using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        string inputPath = "samples/Montserrat-Regular.woff";
        string outputPath = "output/woff_encoding_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the WOFF font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = font.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Font conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract encoding information
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds();
            var lines = new List<string>
            {
                $"Font Name: {ttfFont.FontName}",
                $"Glyph Count: {ttfFont.NumGlyphs}",
                "GlyphId -> Unicode (hex) or .notdef"
            };

            foreach (GlyphId gid in glyphIds)
            {
                uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                string line;
                if (unicode == 0)
                {
                    line = $"{gid} -> .notdef";
                }
                else
                {
                    line = $"{gid} -> U+{unicode:X4}";
                }
                lines.Add(line);
            }

            // Write report
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Converted WOFF to TTF. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
