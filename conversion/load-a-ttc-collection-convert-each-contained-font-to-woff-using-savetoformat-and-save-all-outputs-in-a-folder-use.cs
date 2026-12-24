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
            // Define input fonts and their corresponding FontType and file extension
            var fonts = new (string inputPath, FontType fontType, string fileExtension)[]
            {
                ("samples/Montserrat-Bold.ttf", FontType.TTF, "ttf"),
                ("samples/Montserrat-Regular.cff", FontType.CFF, "cff"),
                ("samples/Montserrat-Regular.otf", FontType.OTF, "otf"),
                ("samples/Montserrat-Regular.ttf", FontType.TTF, "ttf"),
                ("samples/Montserrat-Regular.woff", FontType.TTF, "woff"),
                ("samples/Montserrat-Regular.woff2", FontType.TTF, "woff2"),
                ("samples/SourceCodePro-Regular.otf", FontType.OTF, "otf")
            };

            foreach (var (inputPath, fontType, fileExtension) in fonts)
            {
                // Verify input file exists
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Prepare output path
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".woff";
                string outputPath = Path.Combine("output", outputFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Load the font
                var fontFileDef = new FontFileDefinition(fileExtension, new FileSystemStreamSource(inputPath));
                var fontDef = new FontDefinition(fontType, fontFileDef);
                Font font = Font.Open(fontDef);
                if (font == null)
                {
                    Console.Error.WriteLine($"Failed to open font: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Convert and save to WOFF
                using (FileStream outStream = File.Create(outputPath))
                {
                    font.SaveToFormat(outStream, FontSavingFormats.WOFF);
                }

                // Summary
                Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) -> {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
