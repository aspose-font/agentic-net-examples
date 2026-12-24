using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfTables;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/nameTable.bin";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TrueType‑specific tables
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the name table
            var nameTable = ttfFont.TtfTables?.NameTable;
            if (nameTable == null)
            {
                Console.Error.WriteLine("Name table not available in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect name records (IDs 0‑6 are the standard entries)
            var records = new List<(ushort Id, string Text)>();
            for (ushort id = 0; id <= 6; id++)
            {
                var multiLang = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)id);
                if (multiLang != null)
                {
                    string text = multiLang.ToString();
                    if (!string.IsNullOrEmpty(text))
                    {
                        records.Add((id, text));
                    }
                }
            }

            // Write records to a binary file
            using (var writer = new BinaryWriter(File.Open(outputPath, FileMode.Create)))
            {
                writer.Write(records.Count);
                foreach (var rec in records)
                {
                    writer.Write(rec.Id);
                    writer.Write(rec.Text);
                }
            }

            // Summary output
            Console.WriteLine($"Font \"{ttfFont.FontName}\" ({ttfFont.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Name table records written: {records.Count}");
            Console.WriteLine($"Output file: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
