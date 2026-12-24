using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Default paths (hard‑coded)
        string inputPath = "samples/Montserrat-Regular.ttf";
        string outputPath = "output/glyph-id.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the font
            var fd = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare TTF encoding parameters (platform ID 3 = Microsoft, specific ID 1 = Unicode BMP)
            var encodingParams = new TtfEncodingParameters(3, 1);

            // Character to look up (e.g., 'A')
            uint charCode = (uint)'A';

            // Obtain glyph ID using custom encoding parameters
            GlyphId glyphId = font.Encoding.DecodeToGidParameterized(encodingParams, charCode);
            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph ID not found for the specified character.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to numeric glyph identifier
            uint gidValue = glyphId.ToGlyphUInt32Id().Value;

            // Save the glyph ID to a text file
            File.WriteAllText(outputPath, gidValue.ToString());

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Character 'A' maps to Glyph ID: {gidValue}");
            Console.WriteLine($"Glyph ID saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
