using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Sources;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/cmap.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font
    var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Prepare list for mapping lines
    var lines = new List<string>();
    lines.Add($"# Unicode to Glyph ID mapping for {font.FontName}");
    lines.Add($"# Font Type: {font.FontType}, Glyph Count: {font.NumGlyphs}");
    lines.Add("# Format: U+XXXX -> GID (0 = .notdef)");

    // Attempt to retrieve cmap tables via reflection (TtfCMapFormatBaseTable)
    var fontType = font.GetType();
    var cmapProperty = fontType.GetProperty("CMapTables", BindingFlags.Public | BindingFlags.Instance);
    if (cmapProperty != null)
    {
        var cmapTables = cmapProperty.GetValue(font) as IEnumerable<object>;
        if (cmapTables != null)
        {
            foreach (var table in cmapTables)
            {
                if (table == null) continue;
                var tableType = table.GetType();
                // Check if the table derives from TtfCMapFormatBaseTable
                while (tableType != null && tableType.Name != "TtfCMapFormatBaseTable")
                {
                    tableType = tableType.BaseType;
                }
                if (tableType == null) continue; // not a cmap table we need

                // Get all Unicode codes
                var getAllCodesMethod = table.GetType().GetMethod("GetAllCodes", BindingFlags.Public | BindingFlags.Instance);
                var getGlyphIndexMethod = table.GetType().GetMethod("GetGlyphIndex", BindingFlags.Public | BindingFlags.Instance);
                if (getAllCodesMethod == null || getGlyphIndexMethod == null) continue;

                var codes = getAllCodesMethod.Invoke(table, null) as IEnumerable<uint>;
                if (codes == null) continue;

                foreach (uint code in codes)
                {
                    uint gid = (uint)getGlyphIndexMethod.Invoke(table, new object[] { code });
                    lines.Add($"U+{code:X4} -> {gid}");
                }
            }
        }
    }
    else
    {
        // Fallback: use font.Encoding to enumerate BMP range
        for (uint code = 0; code <= 0xFFFF; code++)
        {
            var gidObj = font.Encoding.GetType()
                .GetMethod("UnicodeToGid", BindingFlags.Public | BindingFlags.Instance)
                ?.Invoke(font.Encoding, new object[] { code });
            if (gidObj == null) continue;
            var gid = (Aspose.Font.Glyphs.GlyphId)gidObj;
            // Assuming GlyphId has a property Value or can be cast to uint
            uint gidValue = (uint)gid.GetType()
                .GetProperty("Value", BindingFlags.Public | BindingFlags.Instance)
                ?.GetValue(gid);
            lines.Add($"U+{code:X4} -> {gidValue}");
        }
    }

    // Write mapping to output file
    File.WriteAllLines(outputPath, lines);

    // Summary
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) cmap exported to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
