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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/MissingLatinType1.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var encoding = font.Encoding;
            if (encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain the glyph id used for .notdef (commonly Unicode 0)
            GlyphId notdefId = encoding.UnicodeToGid(0);
            uint notdefNumeric = notdefId?.ToGlyphUInt32Id()?.Value ?? 0;

            List<string> missingChars = new List<string>();

            for (uint code = 0x20; code <= 0x7E; code++)
            {
                GlyphId gid = encoding.UnicodeToGid(code);
                uint gidNumeric = gid?.ToGlyphUInt32Id()?.Value ?? 0;

                if (gidNumeric == notdefNumeric)
                {
                    // Missing glyph for this character
                    string ch = char.ConvertFromUtf32((int)code);
                    missingChars.Add(ch);
                }
            }

            File.WriteAllLines(outputPath, missingChars);

            Console.WriteLine($"Missing {missingChars.Count} basic Latin glyphs. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
