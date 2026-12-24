using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/LatinGlyphMap.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            using var writer = new StreamWriter(outputPath);
            int processed = 0;
            for (int cp = 0x0000; cp <= 0x024F; cp++)
            {
                string text = char.ConvertFromUtf32(cp);
                GlyphId[] glyphIds = font.GetGlyphsForText(text);
                string glyphInfo;
                if (glyphIds == null || glyphIds.Length == 0)
                {
                    glyphInfo = "notdef";
                }
                else
                {
                    GlyphId gid = glyphIds[0];
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    glyphInfo = numericId.ToString();
                }

                writer.WriteLine($"U+{cp:X4}\t{glyphInfo}");
                processed++;
            }

            writer.Flush();
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed {processed} Latin code points. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
