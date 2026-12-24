using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Input font path (CFF sample used because no Type1 sample is available)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Read font bytes
            byte[] fontData = File.ReadAllBytes(inputPath);
            var byteSource = new ByteContentStreamSource(fontData);
            var fileDef = new FontFileDefinition("cff", byteSource);
            var fontDef = new FontDefinition(FontType.CFF, fileDef);
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output path
            string outputPath = Path.Combine("output", "byte_type1.ttf");
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Save the font as TTF using SaveToFormat
            using (var outStream = File.Create(outputPath))
            {
                font.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            // Print summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
