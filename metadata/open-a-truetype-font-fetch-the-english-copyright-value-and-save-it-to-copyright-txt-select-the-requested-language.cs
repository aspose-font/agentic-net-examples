using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/Copyright.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            // Summary info
            string fontName = font.FontName;
            int glyphCount = font.NumGlyphs;

            // Access the name table (TrueType specific)
            if (font is TtfFont ttfFont)
            {
                TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

                // Name ID 0 = Copyright (per TrueType spec)
                const ushort copyrightNameId = 0;
                var mlString = nameTable.GetMultiLanguageNameById(copyrightNameId);
                string copyrightText = mlString?.GetEnglishString();

                if (string.IsNullOrEmpty(copyrightText))
                {
                    Console.Error.WriteLine("English copyright entry not found in the font.");
                    copyrightText = "Missing copyright information.";
                }

                // Write to output file
                File.WriteAllText(outputPath, copyrightText);
            }
            else
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Print summary
            Console.WriteLine($"{fontName} ({glyphCount} glyphs)");
            Console.WriteLine($"Copyright saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
