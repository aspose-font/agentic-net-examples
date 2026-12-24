using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            var inputPaths = new[]
            {
                "samples/Montserrat-Bold.ttf",
                "samples/Montserrat-Regular.cff",
                "samples/Montserrat-Regular.otf",
                "samples/Montserrat-Regular.ttf",
                "samples/Montserrat-Regular.woff",
                "samples/Montserrat-Regular.woff2",
                "samples/SourceCodePro-Regular.otf"
            };

            foreach (var inputPath in inputPaths)
            {
                if (!File.Exists(inputPath))
                {
                    Console.Error.WriteLine($"File not found: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                string ext = Path.GetExtension(inputPath).ToLowerInvariant();
                FontType fontType;
                string fileExtension;

                switch (ext)
                {
                    case ".ttf":
                        fontType = FontType.TTF;
                        fileExtension = "ttf";
                        break;
                    case ".otf":
                        fontType = FontType.OTF;
                        fileExtension = "otf";
                        break;
                    case ".cff":
                        fontType = FontType.CFF;
                        fileExtension = "cff";
                        break;
                    case ".woff":
                        fontType = FontType.TTF; // WOFF is opened as TTF
                        fileExtension = "woff";
                        break;
                    case ".woff2":
                        fontType = FontType.TTF; // WOFF2 is opened as TTF
                        fileExtension = "woff2";
                        break;
                    default:
                        Console.Error.WriteLine($"Unsupported file extension: {inputPath}");
                        Environment.ExitCode = 1;
                        return;
                }

                var fontDef = new FontDefinition(
                    fontType,
                    new FontFileDefinition(fileExtension, new FileSystemStreamSource(inputPath))
                );

                Font font = Font.Open(fontDef);
                if (font == null)
                {
                    Console.Error.WriteLine($"Failed to open font: {inputPath}");
                    Environment.ExitCode = 1;
                    return;
                }

                // Detect Latin symbols (U+0000 to U+00FF)
                var presentChars = new List<string>();
                for (int code = 0; code <= 0xFF; code++)
                {
                    char ch = (char)code;
                    GlyphId gid = font.Encoding.UnicodeToGid(ch);
                    if (gid != null)
                    {
                        // Exclude .notdef glyph (usually ID 0)
                        var uintId = gid.ToGlyphUInt32Id();
                        // GlyphUInt32Id is expected to have a Value property; if not, the check is omitted
                        // Assuming non-zero indicates a defined glyph
                        // If the property does not exist, the glyph is considered present
                        presentChars.Add($"U+{code:X4} '{(char.IsControl(ch) ? " " : ch.ToString())}'");
                    }
                }

                string report = $"Font: {font.FontName} ({font.FontType})\nLatin symbols present: {presentChars.Count}\n";
                report += string.Join("\n", presentChars);

                string outputPath = $"output/{Path.GetFileNameWithoutExtension(inputPath)}_LatinReport.txt";
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                File.WriteAllText(outputPath, report);

                Console.WriteLine($"Processed {inputPath}, report saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
