using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs; // GlyphId and related types are defined here
using Aspose.Font.TtfHelpers; // HelpersFactory is defined in this namespace

class Program
{
    static void Main()
    {
        try
        {
            string[] inputPaths = new string[]
            {
                "samples/Montserrat-Bold.ttf",
                "samples/Montserrat-Regular.cff",
                "samples/Montserrat-Regular.otf",
                "samples/Montserrat-Regular.ttf",
                "samples/Montserrat-Regular.woff",
                "samples/Montserrat-Regular.woff2",
                "samples/SourceCodePro-Regular.otf"
            };

            string outputRoot = "output";
            Directory.CreateDirectory(outputRoot);

            foreach (string inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                string ext = Path.GetExtension(inputPath).TrimStart('.').ToLowerInvariant();

                FontType fontType;
                switch (ext)
                {
                    case "ttf":
                    case "woff":
                    case "woff2":
                        fontType = FontType.TTF;
                        break;
                    case "otf":
                        fontType = FontType.OTF;
                        break;
                    case "cff":
                        fontType = FontType.CFF;
                        break;
                    default:
                        Console.Error.WriteLine($"Unsupported font extension: {ext}");
                        Environment.ExitCode = 1;
                        return;
                }

                var fontDef = new FontDefinition(fontType, new FontFileDefinition(ext, new FileSystemStreamSource(inputPath)));
                Font font = Font.Open(fontDef);

                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".woff2";
                string outputPath = Path.Combine(outputRoot, outputFileName);

                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                using (FileStream outStream = File.Create(outputPath))
                {
                    font.SaveToFormat(outStream, FontSavingFormats.WOFF2);
                }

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
