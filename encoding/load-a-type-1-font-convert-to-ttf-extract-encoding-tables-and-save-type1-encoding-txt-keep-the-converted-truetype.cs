using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/type1_encoding.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the Type-1 (CFF) font
            Font sourceFont = Font.Open(FontType.CFF, new FileSystemStreamSource(inputPath));
            if (sourceFont == null)
            {
                Console.Error.WriteLine("Failed to load the source font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = sourceFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Font conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output directory
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Extract encoding table and write to file
            using (var writer = new StreamWriter(outputPath))
            {
                GlyphId[] glyphIds = ttfFont.GetAllGlyphIds();
                foreach (GlyphId gid in glyphIds)
                {
                    uint unicode = ttfFont.Encoding.GidToUnicode(gid);
                    string line;
                    if (unicode == 0)
                    {
                        line = $"GlyphId {gid} -> notdef";
                    }
                    else
                    {
                        line = $"GlyphId {gid} -> U+{unicode:X4}";
                    }
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"{sourceFont.FontName} converted to TTF ({ttfFont.NumGlyphs} glyphs). Encoding saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
