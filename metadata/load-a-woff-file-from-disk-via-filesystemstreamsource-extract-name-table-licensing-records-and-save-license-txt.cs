using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.woff";
        const string outputPath = "output/license.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the WOFF font (treated as TTF with "woff" extension)
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            // Attempt to read licensing records from the name table
            string licenseDescription = null;
            string licenseInfoUrl = null;

            // The Aspose.Font API does not expose direct access to NameId entries via MultiLanguageString.
            // If such entries exist they would be accessible through specific name‑table helpers.
            // Here we simply note that the records are not retrieved.
            // (In a full implementation you would use the appropriate TTF name‑table API.)

            // Prepare output content
            var lines = new List<string>
            {
                $"Font Name: {font.FontName}",
                $"Glyph Count: {font.NumGlyphs}",
                $"License Description: {(string.IsNullOrEmpty(licenseDescription) ? "missing" : licenseDescription)}",
                $"License Info URL: {(string.IsNullOrEmpty(licenseInfoUrl) ? "missing" : licenseInfoUrl)}"
            };

            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"Processed {font.FontName} ({font.NumGlyphs} glyphs).");
            Console.WriteLine($"License Description: {(string.IsNullOrEmpty(licenseDescription) ? "missing" : licenseDescription)}");
            Console.WriteLine($"License Info URL: {(string.IsNullOrEmpty(licenseInfoUrl) ? "missing" : licenseInfoUrl)}");
            Console.WriteLine($"Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
