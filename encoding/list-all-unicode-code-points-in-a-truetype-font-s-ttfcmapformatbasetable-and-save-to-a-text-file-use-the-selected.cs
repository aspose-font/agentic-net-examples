using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/unicode-list.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds();
            var unicodeSet = new SortedSet<uint>();
            var notdefList = new List<GlyphId>();

            foreach (GlyphId gid in glyphIds)
            {
                uint unicode = font.Encoding.GidToUnicode(gid);
                if (unicode != 0)
                {
                    unicodeSet.Add(unicode);
                }
                else
                {
                    notdefList.Add(gid);
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (uint code in unicodeSet)
                {
                    writer.WriteLine($"U+{code:X4}");
                }

                foreach (var gid in notdefList)
                {
                    writer.WriteLine($"U+0000 (notdef) GlyphId: {gid}");
                }
            }

            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Unicode code points written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
