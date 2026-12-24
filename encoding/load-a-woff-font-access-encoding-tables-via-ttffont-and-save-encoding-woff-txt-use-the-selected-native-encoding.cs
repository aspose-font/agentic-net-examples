using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.woff";
        const string outputPath = "output/encoding_woff.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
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
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var encoding = ttfFont.Encoding;
            var sb = new StringBuilder();

            for (uint code = 0x20; code <= 0x7E; code++)
            {
                var gid = encoding.UnicodeToGid(code);
                if (gid == null)
                {
                    sb.AppendLine($"U+{code:X4} -> .notdef");
                }
                else
                {
                    sb.AppendLine($"U+{code:X4} -> {gid}");
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"{ttfFont.FontName} ({ttfFont.NumGlyphs} glyphs) - encoding saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
