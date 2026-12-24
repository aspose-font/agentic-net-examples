using System;
using System.IO;
using System.Text;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    // Input and output paths
    string inputPath = "samples/Montserrat-Regular.woff";
    string outputPath = "output/woff_metrics_license.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the WOFF font (opened as TTF)
    var font = Font.Open(FontType.TTF, new FileSystemStreamSource(inputPath));

    // Gather font information
    var sb = new StringBuilder();
    sb.AppendLine($"Font Name: {font.FontName}");
    sb.AppendLine($"Number of Glyphs: {font.NumGlyphs}");
    sb.AppendLine();

    // Metrics
    sb.AppendLine("Metrics:");
    if (font.Metrics != null)
    {
        var metricProps = font.Metrics.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var prop in metricProps)
        {
            try
            {
                var value = prop.GetValue(font.Metrics);
                sb.AppendLine($"{prop.Name}: {value}");
            }
            catch
            {
                // Ignore any property that throws
            }
        }
    }
    else
    {
        sb.AppendLine("No metrics available.");
    }
    sb.AppendLine();

    // Licensing information (TrueType name-table records)
    sb.AppendLine("Licensing Information:");
    // Attempt to locate a name table via reflection (common property names)
    object nameTable = null;
    var possibleNames = new[] { "NamingTable", "NameTable", "NamesTable" };
    foreach (var name in possibleNames)
    {
        var prop = font.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        if (prop != null)
        {
            nameTable = prop.GetValue(font);
            break;
        }
    }

    if (nameTable != null)
    {
        // Try to get records for License Description (ID 13) and License Info URL (ID 14)
        var getRecordMethod = nameTable.GetType().GetMethod("GetRecord", BindingFlags.Public | BindingFlags.Instance);
        if (getRecordMethod != null)
        {
            // License Description
            var descRecord = getRecordMethod.Invoke(nameTable, new object[] { 13 });
            var desc = descRecord?.GetType().GetProperty("String")?.GetValue(descRecord) as string;
            sb.AppendLine($"License Description: {(string.IsNullOrEmpty(desc) ? "(not found)" : desc)}");

            // License Info URL
            var urlRecord = getRecordMethod.Invoke(nameTable, new object[] { 14 });
            var url = urlRecord?.GetType().GetProperty("String")?.GetValue(urlRecord) as string;
            sb.AppendLine($"License Info URL: {(string.IsNullOrEmpty(url) ? "(not found)" : url)}");
        }
        else
        {
            sb.AppendLine("License Description: (not found)");
            sb.AppendLine("License Info URL: (not found)");
        }
    }
    else
    {
        sb.AppendLine("License Description: (not found)");
        sb.AppendLine("License Info URL: (not found)");
    }

    // Write output file
    File.WriteAllText(outputPath, sb.ToString());

    // Summary
    Console.WriteLine($"Processed font \"{font.FontName}\" ({font.NumGlyphs} glyphs). Metrics and licensing info saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
