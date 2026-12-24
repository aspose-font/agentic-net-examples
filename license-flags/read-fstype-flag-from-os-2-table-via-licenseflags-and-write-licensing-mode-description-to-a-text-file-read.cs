using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/license.txt";

            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var os2Table = ttfFont.TtfTables.Os2Table;
            if (os2Table == null)
            {
                Console.Error.WriteLine("OS/2 table not found.");
                Environment.ExitCode = 1;
                return;
            }

            var flags = os2Table.GetLicenseFlags();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Font: {font.FontName}");
            sb.AppendLine($"Glyph count: {font.NumGlyphs}");
            sb.AppendLine($"FSType raw value: 0x{flags.FSType:X4}");
            sb.AppendLine($"FSTypeAbsent: {flags.FSTypeAbsent}");
            sb.AppendLine("Embedding permissions:");
            sb.AppendLine($"  Installable Embedding: {flags.IsInstallableEmbedding}");
            sb.AppendLine($"  Editable Embedding: {flags.IsEditableEmbedding}");
            sb.AppendLine($"  Preview and Print Embedding: {flags.IsPreviewAndPrintEmbedding}");
            sb.AppendLine($"  No Subsetting Embedding: {flags.IsNoSubsettingEmbedding}");
            sb.AppendLine($"  Bitmap Only Embedding: {flags.IsBitmapOnlyEmbedding}");
            sb.AppendLine($"  Restricted License Embedding: {flags.IsRestrictedLicenseEmbedding}");
            sb.AppendLine($"  Reserved Type: {flags.IsReservedType}");

            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Processed font {font.FontName} ({font.NumGlyphs} glyphs). License info written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
