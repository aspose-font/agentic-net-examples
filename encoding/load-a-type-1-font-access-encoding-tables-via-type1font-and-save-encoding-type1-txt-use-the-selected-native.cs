using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Type1;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/encoding_type1.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font (CFF sample used because no Type1 sample is available)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Check if the loaded font is a Type1 font
            if (font is not Type1Font type1Font)
            {
                // No genuine Type1 font in the provided samples; write a placeholder file.
                using (var writer = new StreamWriter(outputPath))
                {
                    writer.WriteLine("Type1 font demonstration not possible: no .pfa or .pfb file in samples.");
                }
                Console.WriteLine($"No Type1 font available. Placeholder written to {outputPath}");
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = type1Font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write encoding information
            using (var writer = new StreamWriter(outputPath))
            {
                var encoding = type1Font.Encoding;
                foreach (var gid in glyphIds)
                {
                    string line;
                    if (encoding != null)
                    {
                        uint unicode = encoding.GidToUnicode(gid);
                        if (unicode != 0)
                        {
                            string unicodeStr = char.ConvertFromUtf32((int)unicode);
                            line = $"{gid} -> U+{unicode:X4} ({unicodeStr})";
                        }
                        else
                        {
                            line = $"{gid} -> notdef";
                        }
                    }
                    else
                    {
                        line = $"{gid} -> encoding unavailable";
                    }
                    writer.WriteLine(line);
                }
            }

            // Summary output
            Console.WriteLine($"Processed {glyphIds.Length} glyphs. Encoding information saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
