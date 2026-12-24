using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/glyph_ids.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            Font font = Font.Open(FontType.TTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get the font encoding
            var encoding = font.Encoding;
            if (encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare TTF encoding parameters (platformId=3, platformSpecificId=1)
            var parameters = new TtfEncodingParameters(3, 1);

            // Text to decode
            string text = "Hello, World!";

            // Collect lines for output
            var lines = new List<string>();
            foreach (char ch in text)
            {
                uint code = ch;
                GlyphId gid = encoding.DecodeToGidParameterized(parameters, code);
                uint numericId = 0;
                if (gid != null)
                {
                    var uintId = gid.ToGlyphUInt32Id();
                    if (uintId != null)
                    {
                        numericId = uintId.Value;
                    }
                }
                lines.Add($"{ch} (U+{code:X4}) => GlyphId: {numericId}");
            }

            // Write results to file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - IDs written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
