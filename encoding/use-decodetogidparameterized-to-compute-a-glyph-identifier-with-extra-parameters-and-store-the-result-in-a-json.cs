using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.woff2";
        const string outputPath = "output/result.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        try
        {
            // Open the font
            Font font = Font.Open(FontType.TTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure encoding is available
            var encoding = font.Encoding;
            if (encoding == null)
            {
                Console.Error.WriteLine("Font encoding is null.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare encoding parameters (Windows platform, Unicode BMP)
            var parameters = new TtfEncodingParameters(platformId: 3, platformSpecificId: 1);

            // Character to map
            const char character = 'A';
            uint unicode = character;

            // Decode to glyph ID using parameters
            GlyphId glyphId = encoding.DecodeToGidParameterized(parameters, unicode);
            if (glyphId == null)
            {
                Console.Error.WriteLine($"No glyph ID found for character '{character}'.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract numeric glyph identifier
            uint glyphNumericId = glyphId.ToGlyphUInt32Id().Value;

            // Prepare JSON output
            var result = new
            {
                character = character.ToString(),
                unicode = (int)unicode,
                glyphId = glyphNumericId
            };

            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Character '{character}' => Glyph ID {glyphNumericId}");
            Console.WriteLine($"Result written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
