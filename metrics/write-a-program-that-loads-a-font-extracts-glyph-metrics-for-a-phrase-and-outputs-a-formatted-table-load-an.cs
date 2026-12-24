using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/glyph_metrics.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            var fontDef = new FontDefinition(
                FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string phrase = "Hello, World!";
            var lines = new List<string>();
            lines.Add("Char\tUnicode\tGlyphId\tAdvanceWidth");

            var encoding = font.Encoding;

            foreach (char ch in phrase)
            {
                uint code = ch;
                string unicodeStr = $"U+{code:X4}";
                if (encoding == null)
                {
                    lines.Add($"{ch}\t{unicodeStr}\t-\tMissing glyph (no encoding)");
                    continue;
                }

                GlyphId gid = encoding.UnicodeToGid(code);
                if (gid == null)
                {
                    lines.Add($"{ch}\t{unicodeStr}\t-\tMissing glyph");
                    continue;
                }

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    string gidStr = gid.ToGlyphUInt32Id()?.Value.ToString() ?? "-";
                    lines.Add($"{ch}\t{unicodeStr}\t{gidStr}\tMissing glyph");
                    continue;
                }

                double advance = glyph.WidthVectorX;
                string gidValue = gid.ToGlyphUInt32Id()?.Value.ToString() ?? "-";
                lines.Add($"{ch}\t{unicodeStr}\t{gidValue}\t{advance}");
            }

            File.WriteAllLines(outputPath, lines);
            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine($"Processed {phrase.Length} characters. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
