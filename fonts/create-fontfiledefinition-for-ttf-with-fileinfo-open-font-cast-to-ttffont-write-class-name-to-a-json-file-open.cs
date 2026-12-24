using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

namespace FontInfoApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Hardcoded input and output paths
                string inputPath = "samples/Montserrat-Regular.ttf";
                string outputPath = "output/fontInfo.json";

                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Create FontFileDefinition using FileInfo
                var fileInfo = new FileInfo(inputPath);
                var fontFileDef = new FontFileDefinition(fileInfo);

                // Retain FileExtension
                string fileExtension = fontFileDef.FileExtension;

                // Create FontDefinition for TTF
                var fontDef = new FontDefinition(FontType.TTF, fontFileDef);

                // Open font via FontDefinition
                Font font = Font.Open(fontDef);
                if (font == null)
                {
                    Console.Error.WriteLine("Failed to open font.");
                    Environment.ExitCode = 1;
                    return;
                }

                // Cast to TtfFont
                var ttfFont = font as TtfFont;
                if (ttfFont == null)
                {
                    Console.Error.WriteLine("Opened font is not a TTF font.");
                    Environment.ExitCode = 1;
                    return;
                }

                // Gather info
                string fontName = ttfFont.FontName;
                int glyphCount = ttfFont.NumGlyphs;

                // Prepare JSON content
                string json = $"{{\"ClassName\":\"{ttfFont.GetType().Name}\",\"FontName\":\"{fontName}\",\"GlyphCount\":{glyphCount},\"FileExtension\":\"{fileExtension}\"}}";

                // Write JSON to output file
                File.WriteAllText(outputPath, json);

                // Print summary
                Console.WriteLine($"Font '{fontName}' ({glyphCount} glyphs) opened. Extension: {fileExtension}. JSON saved to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
    }
}
