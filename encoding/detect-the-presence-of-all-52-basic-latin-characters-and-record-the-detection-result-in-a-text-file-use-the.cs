using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/LatinDetection.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            Font font = Font.Open(Aspose.Font.FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var sb = new StringBuilder();

            for (char c = 'A'; c <= 'Z'; c++)
            {
                uint code = c;
                var gid = font.Encoding?.UnicodeToGid(code);
                bool present = gid != null;
                sb.AppendLine($"{c}: {(present ? "present" : "missing")}");
            }

            for (char c = 'a'; c <= 'z'; c++)
            {
                uint code = c;
                var gid = font.Encoding?.UnicodeToGid(code);
                bool present = gid != null;
                sb.AppendLine($"{c}: {(present ? "present" : "missing")}");
            }

            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) detection written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
