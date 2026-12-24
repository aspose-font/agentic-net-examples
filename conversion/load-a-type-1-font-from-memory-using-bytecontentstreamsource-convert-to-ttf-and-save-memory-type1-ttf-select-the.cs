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
            // Input font (CFF) loaded from file into memory
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            byte[] fontData = File.ReadAllBytes(inputPath);
            var streamSource = new ByteContentStreamSource(fontData);
            var fontDef = new FontDefinition(FontType.CFF, "cff", streamSource);

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font from memory.");
                Environment.ExitCode = 1;
                return;
            }

            // Output path
            string outputPath = "output/memory_type1.ttf";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream outStream = File.Create(outputPath))
            {
                font.SaveToFormat(outStream, FontSavingFormats.TTF);
            }

            // Summary
            Console.WriteLine($"Converted font \"{font.FontName}\" ({font.NumGlyphs} glyphs) to TTF. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
