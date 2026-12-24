using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/FontCoverageTrueType.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            int totalGlyphs = font.NumGlyphs;

            int basicLatinSupported = 0;
            const int basicLatinStart = 0x20;
            const int basicLatinEnd = 0x7E;
            var encoding = font.Encoding;
            if (encoding != null)
            {
                for (int code = basicLatinStart; code <= basicLatinEnd; code++)
                {
                    var gid = encoding.UnicodeToGid((uint)code);
                    if (gid != null)
                    {
                        // GlyphId may be a struct; treat zero as missing
                        try
                        {
                            var uintId = gid.ToGlyphUInt32Id().Value;
                            if (uintId != 0)
                                basicLatinSupported++;
                        }
                        catch
                        {
                            // If conversion fails, assume not supported
                        }
                    }
                }
            }

            string embeddingModes = "Unknown";

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine($"Total glyphs: {totalGlyphs}");
                writer.WriteLine($"Basic Latin characters supported: {basicLatinSupported} of 95");
                writer.WriteLine($"Allowed embedding modes: {embeddingModes}");
            }

            Console.WriteLine($"{font.FontName} ({totalGlyphs} glyphs) - report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
