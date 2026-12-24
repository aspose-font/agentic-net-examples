---
name: paths
description: C# examples for Paths using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Paths

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **Paths** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using Aspose.Font;` (46/46 files)
- `using Aspose.Font.Sources;` (46/46 files)
- `using System;` (46/46 files)
- `using System.IO;` (46/46 files)
- `using Aspose.Font.Glyphs;` (45/46 files)
- `using Aspose.Font.RenderingPath;` (41/46 files)
- `using System.Collections.Generic;` (18/46 files)
- `using Aspose.Font.Ttf;` (10/46 files)
- `using Aspose.Font.TtfHelpers;` (7/46 files)
- `using System.Drawing.Drawing2D;` (7/46 files)
- `using System.Text.Json;` (7/46 files)
- `using System.Text;` (5/46 files)
- `using Aspose.Font.Renderers;` (1/46 files)
- `using System.Linq;` (1/46 files)
- `using System.Xml.Linq;` (1/46 files)

## Key API Surface

- `FileSystemStreamSource` (46/46 files)
- `FontDefinition` (46/46 files)
- `GlyphId` (43/46 files)
- `ClosePath` (42/46 files)
- `CurveTo` (38/46 files)
- `LineTo` (38/46 files)
- `MoveTo` (38/46 files)
- `FontFileDefinition` (7/46 files)
- `TtfFont` (3/46 files)
- `FontSavingFormats` (1/46 files)
- `GlyphStringId` (1/46 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-font-access-its-ttftables-glyftable-extract-glyph-outline-for-id-100-and-export-points-to-csv-preserve.cs](./load-a-font-access-its-ttftables-glyftable-extract-glyph-outline-for-id-100-and-export-points-to-csv-preserve.cs) | `TtfFont`, `MoveTo`, `LineTo` | Load a font, access its TtfTables.GlyfTable, extract glyph outline for ID 100, and export points to... |
| [load-a-font-access-its-ttftables-glyftable-extract-outline-for-glyph-id-200-and-export-points-to-json-preserve.cs](./load-a-font-access-its-ttftables-glyftable-extract-outline-for-glyph-id-200-and-export-points-to-json-preserve.cs) | `TtfFont`, `GlyphId`, `MoveTo` | Load a font, access its TtfTables.GlyfTable, extract outline for glyph ID 200, and export points to... |
| [iterate-over-glyph-path-segments-collect-moveto-lineto-curveto-points-and-export-them-to-a-csv-file-preserve.cs](./iterate-over-glyph-path-segments-collect-moveto-lineto-curveto-points-and-export-them-to-a-csv-file-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate over glyph.Path.Segments, collect MoveTo, LineTo, CurveTo points, and export them to a CSV f... |
| [export-the-sequence-of-ipathsegment-types-moveto-lineto-curveto-closepath-for-a-glyph-into-a-structured-json-file.cs](./export-the-sequence-of-ipathsegment-types-moveto-lineto-curveto-closepath-for-a-glyph-into-a-structured-json-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Export the sequence of IPathSegment types (MoveTo, LineTo, CurveTo, ClosePath) for a glyph into a st... |
| [save-the-raw-path-data-list-of-segment-commands-for-a-specific-glyph-into-a-plain-text-file-preserve-ordered.cs](./save-the-raw-path-data-list-of-segment-commands-for-a-specific-glyph-into-a-plain-text-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Save the raw path data (list of segment commands) for a specific glyph into a plain text file. Prese... |
| [export-the-count-of-path-segments-for-each-glyph-in-a-string-and-save-summary-to-a-file-preserve-ordered-moveto.cs](./export-the-count-of-path-segments-for-each-glyph-in-a-string-and-save-summary-to-a-file-preserve-ordered-moveto.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Export the count of path segments for each glyph in a string and save summary to a file. Preserve or... |
| [report-contour-counts-for-basic-latin-glyphs-in-a-truetype-font-s-ttfglyftable-and-save-to-a-text-file-count.cs](./report-contour-counts-for-basic-latin-glyphs-in-a-truetype-font-s-ttfglyftable-and-save-to-a-text-file-count.cs) | `GlyphId`, `ClosePath`, `FontDefinition` | Report contour counts for basic Latin glyphs in a TrueType font's TtfGlyfTable and save to a text fi... |
| [create-binary-outline-files-for-all-basic-latin-letters-from-a-truetype-font-s-ttfglyftable-write-a-custom.cs](./create-binary-outline-files-for-all-basic-latin-letters-from-a-truetype-font-s-ttfglyftable-write-a-custom.cs) | `TtfFont`, `GlyphId`, `MoveTo` | Create binary outline files for all basic Latin letters from a TrueType font's TtfGlyfTable. Write a... |
| [export-glyph-outlines-for-characters-a-through-z-from-a-truetype-font-to-separate-binary-files-write-a-custom.cs](./export-glyph-outlines-for-characters-a-through-z-from-a-truetype-font-to-separate-binary-files-write-a-custom.cs) | `GlyphId`, `MoveTo`, `LineTo` | Export glyph outlines for characters A through Z from a TrueType font to separate binary files. Writ... |
| [compute-points-per-glyph-for-latin-characters-from-a-truetype-font-s-ttfglyftable-and-save-to-a-report-file-count.cs](./compute-points-per-glyph-for-latin-characters-from-a-truetype-font-s-ttfglyftable-and-save-to-a-report-file-count.cs) | `GlyphId`, `MoveTo`, `LineTo` | Compute points per glyph for Latin characters from a TrueType font's TtfGlyfTable and save to a repo... |
| [load-a-font-retrieve-glyph-verify-path-is-not-empty-serialize-segment-types-to-a-json-file-preserve-ordered.cs](./load-a-font-retrieve-glyph-verify-path-is-not-empty-serialize-segment-types-to-a-json-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, verify Path is not empty, serialize segment types to a JSON file. Prese... |
| [load-a-font-get-glyph-iterate-path-segments-extract-moveto-coordinates-save-them-to-a-csv-file-preserve-ordered.cs](./load-a-font-get-glyph-iterate-path-segments-extract-moveto-coordinates-save-them-to-a-csv-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, get glyph, iterate Path.Segments, extract MoveTo coordinates, save them to a CSV file.... |
| [load-a-font-retrieve-glyph-iterate-path-segments-extract-lineto-coordinates-write-them-into-a-csv-file-preserve.cs](./load-a-font-retrieve-glyph-iterate-path-segments-extract-lineto-coordinates-write-them-into-a-csv-file-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, iterate Path.Segments, extract LineTo coordinates, write them into a CS... |
| [load-a-font-retrieve-glyph-iterate-path-segments-extract-curveto-control-points-export-to-json-preserve-ordered.cs](./load-a-font-retrieve-glyph-iterate-path-segments-extract-curveto-control-points-export-to-json-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, iterate Path.Segments, extract CurveTo control points, export to JSON.... |
| [load-a-font-retrieve-glyph-iterate-path-segments-count-closepath-commands-save-count-to-a-text-file-preserve.cs](./load-a-font-retrieve-glyph-iterate-path-segments-count-closepath-commands-save-count-to-a-text-file-preserve.cs) | `GlyphId`, `ClosePath`, `FontDefinition` | Load a font, retrieve glyph, iterate Path.Segments, count ClosePath commands, save count to a text f... |
| [load-a-font-retrieve-glyph-count-total-number-of-path-segments-write-segment-count-to-a-report-file-preserve.cs](./load-a-font-retrieve-glyph-count-total-number-of-path-segments-write-segment-count-to-a-report-file-preserve.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Load a font, retrieve glyph, count total number of Path.Segments, write segment count to a report fi... |
| [load-a-font-retrieve-glyph-list-sequence-of-segment-types-from-path-segments-save-sequence-as-a-string-file.cs](./load-a-font-retrieve-glyph-list-sequence-of-segment-types-from-path-segments-save-sequence-as-a-string-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, list sequence of segment types from Path.Segments, save sequence as a s... |
| [load-a-font-retrieve-glyph-extract-coordinates-of-all-moveto-commands-from-path-segments-export-to-csv-preserve.cs](./load-a-font-retrieve-glyph-extract-coordinates-of-all-moveto-commands-from-path-segments-export-to-csv-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, extract coordinates of all MoveTo commands from Path.Segments, export t... |
| [load-a-font-retrieve-glyph-extract-coordinates-of-all-lineto-commands-from-path-segments-write-to-csv-file.cs](./load-a-font-retrieve-glyph-extract-coordinates-of-all-lineto-commands-from-path-segments-write-to-csv-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, extract coordinates of all LineTo commands from Path.Segments, write to... |
| [load-a-font-retrieve-glyph-extract-coordinates-of-all-curveto-commands-from-path-segments-save-to-json-preserve.cs](./load-a-font-retrieve-glyph-extract-coordinates-of-all-curveto-commands-from-path-segments-save-to-json-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyph, extract coordinates of all CurveTo commands from Path.Segments, save to... |
| [check-glyph-isempty-before-reading-its-path-then-serialize-the-path-segment-types-to-a-csv-file-preserve-ordered.cs](./check-glyph-isempty-before-reading-its-path-then-serialize-the-path-segment-types-to-a-csv-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Check Glyph.IsEmpty before reading its Path, then serialize the path segment types to a CSV file. Pr... |
| [iterate-over-a-glyph-s-path-segments-and-collect-moveto-lineto-curveto-coordinates-into-a-list-saved-as-json.cs](./iterate-over-a-glyph-s-path-segments-and-collect-moveto-lineto-curveto-coordinates-into-a-list-saved-as-json.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate over a glyph’s Path.Segments and collect MoveTo, LineTo, CurveTo coordinates into a list sav... |
| [extract-all-closepath-segments-from-a-glyph-contour-and-write-their-indices-to-a-plain-text-file-preserve-ordered.cs](./extract-all-closepath-segments-from-a-glyph-contour-and-write-their-indices-to-a-plain-text-file-preserve-ordered.cs) | `GlyphId`, `ClosePath`, `FontDefinition` | Extract all ClosePath segments from a glyph contour and write their indices to a plain-text file. Pr... |
| [extract-all-glyph-path-segment-coordinates-from-the-font-and-store-them-in-a-json-array-preserve-ordered-moveto.cs](./extract-all-glyph-path-segment-coordinates-from-the-font-and-store-them-in-a-json-array-preserve-ordered-moveto.cs) | `GlyphId`, `MoveTo`, `LineTo` | Extract all glyph path segment coordinates from the font and store them in a JSON array. Preserve or... |
| [load-a-font-with-font-open-map-unicode-a-using-unicodetogid-and-save-its-segment-coordinates-preserve-ordered.cs](./load-a-font-with-font-open-map-unicode-a-using-unicodetogid-and-save-its-segment-coordinates-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font with Font.Open, map Unicode 'A' using UnicodeToGid, and save its segment coordinates. Pr... |
| [decode-character-code-0x41-via-encoding-decodetogid-retrieve-the-glyph-and-serialize-its-path-segments-preserve.cs](./decode-character-code-0x41-via-encoding-decodetogid-retrieve-the-glyph-and-serialize-its-path-segments-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Decode character code 0x41 via Encoding.DecodeToGid, retrieve the glyph, and serialize its Path.Segm... |
| [iterate-glyph-path-segments-for-glyph-b-collect-moveto-lineto-curveto-points-and-write-them-to-a-file-preserve.cs](./iterate-glyph-path-segments-for-glyph-b-collect-moveto-lineto-curveto-points-and-write-them-to-a-file-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate glyph.Path.Segments for glyph 'B', collect MoveTo, LineTo, CurveTo points, and write them to... |
| [check-glyph-state-for-glyph-c-to-ensure-successful-parsing-before-extracting-and-saving-its-contour-data-preserve.cs](./check-glyph-state-for-glyph-c-to-ensure-successful-parsing-before-extracting-and-saving-its-contour-data-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Check glyph.State for glyph 'C' to ensure successful parsing before extracting and saving its contou... |
| [enumerate-all-glyphs-using-getallglyphids-extract-each-path-segments-and-store-all-coordinates-in-a-single-file.cs](./enumerate-all-glyphs-using-getallglyphids-extract-each-path-segments-and-store-all-coordinates-in-a-single-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Enumerate all glyphs using GetAllGlyphIds, extract each Path.Segments, and store all coordinates in... |
| [obtain-glyph-identifiers-for-text-hello-via-getglyphsfortext-then-export-each-glyph-s-segment-list-to-a-file.cs](./obtain-glyph-identifiers-for-text-hello-via-getglyphsfortext-then-export-each-glyph-s-segment-list-to-a-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Obtain glyph identifiers for text 'Hello' via GetGlyphsForText, then export each glyph's segment lis... |
| [use-decodetogidparameterized-with-required-parameters-to-obtain-a-glyph-identifier-and-extract-its-path-data.cs](./use-decodetogidparameterized-with-required-parameters-to-obtain-a-glyph-identifier-and-extract-its-path-data.cs) | `GlyphId`, `FontDefinition`, `FontFileDefinition` | Use DecodeToGidParameterized with required parameters to obtain a glyph identifier and extract its p... |
| [iterate-closepath-segments-in-glyph-o-to-reconstruct-contour-boundaries-and-save-the-reconstructed-outline.cs](./iterate-closepath-segments-in-glyph-o-to-reconstruct-contour-boundaries-and-save-the-reconstructed-outline.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate ClosePath segments in glyph 'O' to reconstruct contour boundaries and save the reconstructed... |
| [load-a-font-retrieve-glyphs-for-x-y-z-extract-their-path-segments-and-combine-points-into-one-file-preserve.cs](./load-a-font-retrieve-glyphs-for-x-y-z-extract-their-path-segments-and-combine-points-into-one-file-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, retrieve glyphs for 'x', 'y', 'z', extract their Path.Segments, and combine points into... |
| [map-unicode-character-π-to-a-glyph-id-using-unicodetogid-and-export-its-segment-list-to-a-file-preserve-ordered.cs](./map-unicode-character-π-to-a-glyph-id-using-unicodetogid-and-export-its-segment-list-to-a-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Map Unicode character 'π' to a glyph ID using UnicodeToGid and export its segment list to a file. Pr... |
| [iterate-glyph-path-segments-of-glyph-s-convert-segment-points-to-integers-and-save-integer-coordinates-round.cs](./iterate-glyph-path-segments-of-glyph-s-convert-segment-points-to-integers-and-save-integer-coordinates-round.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate glyph.Path.Segments of glyph 'S', convert segment points to integers, and save integer coord... |
| [create-a-glyphstringid-named-customglyph-retrieve-the-glyph-and-export-its-path-segments-to-a-file-use-a-font.cs](./create-a-glyphstringid-named-customglyph-retrieve-the-glyph-and-export-its-path-segments-to-a-file-use-a-font.cs) | `GlyphStringId`, `MoveTo`, `LineTo` | Create a GlyphStringId named 'customGlyph', retrieve the glyph, and export its Path.Segments to a fi... |
| [extract-moveto-lineto-curveto-and-closepath-primitives-from-glyph-r-and-write-ordered-segment-types-to-a-file.cs](./extract-moveto-lineto-curveto-and-closepath-primitives-from-glyph-r-and-write-ordered-segment-types-to-a-file.cs) | `GlyphId`, `MoveTo`, `LineTo` | Extract MoveTo, LineTo, CurveTo, and ClosePath primitives from glyph 'R' and write ordered segment t... |
| [determine-if-glyph-dot-is-empty-using-isempty-and-if-not-serialize-its-path-data-to-a-file-preserve-ordered.cs](./determine-if-glyph-dot-is-empty-using-isempty-and-if-not-serialize-its-path-data-to-a-file-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Determine if glyph 'dot' is empty using IsEmpty and, if not, serialize its path data to a file. Pres... |
| [map-unicode-ß-to-a-glyph-id-using-unicodetogid-extract-its-curveto-points-and-save-them-preserve-ordered-moveto.cs](./map-unicode-ß-to-a-glyph-id-using-unicodetogid-extract-its-curveto-points-and-save-them-preserve-ordered-moveto.cs) | `GlyphId`, `MoveTo`, `LineTo` | Map Unicode 'ß' to a glyph ID using UnicodeToGid, extract its CurveTo points, and save them. Preserv... |
| [load-a-font-obtain-glyph-ids-for-characters-1-2-3-via-getglyphsfortext-and-serialize-each-path-segments-preserve.cs](./load-a-font-obtain-glyph-ids-for-characters-1-2-3-via-getglyphsfortext-and-serialize-each-path-segments-preserve.cs) | `GlyphId`, `MoveTo`, `LineTo` | Load a font, obtain glyph IDs for characters '1', '2', '3' via GetGlyphsForText, and serialize each... |
| [extract-integer-coordinates-from-each-segment-of-glyph-z-and-write-the-coordinate-list-to-a-binary-file-round.cs](./extract-integer-coordinates-from-each-segment-of-glyph-z-and-write-the-coordinate-list-to-a-binary-file-round.cs) | `GlyphId`, `MoveTo`, `LineTo` | Extract integer coordinates from each segment of glyph 'Z' and write the coordinate list to a binary... |
| [iterate-path-segments-of-glyph-g-capture-moveto-start-points-and-store-them-in-a-file-preserve-ordered-moveto.cs](./iterate-path-segments-of-glyph-g-capture-moveto-start-points-and-store-them-in-a-file-preserve-ordered-moveto.cs) | `GlyphId`, `MoveTo`, `LineTo` | Iterate Path.Segments of glyph 'G', capture MoveTo start points, and store them in a file. Preserve... |
| [create-a-glyphstringid-named-example-retrieve-the-glyph-and-serialize-its-complete-path-segments-collection-use-a.cs](./create-a-glyphstringid-named-example-retrieve-the-glyph-and-serialize-its-complete-path-segments-collection-use-a.cs) | `GlyphId`, `MoveTo`, `LineTo` | Create a GlyphStringId named 'example', retrieve the glyph, and serialize its complete Path.Segments... |
| [extract-all-closepath-segments-from-glyph-b-to-identify-closures-and-save-the-segment-indices-to-a-file-preserve.cs](./extract-all-closepath-segments-from-glyph-b-to-identify-closures-and-save-the-segment-indices-to-a-file-preserve.cs) | `GlyphId`, `ClosePath`, `FontDefinition` | Extract all ClosePath segments from glyph 'B' to identify closures and save the segment indices to a... |
| [read-glyph-outlines-and-metrics-from-a-truetype-font-and-save-the-glyph-data-as-an-xml-document-preserve-ordered.cs](./read-glyph-outlines-and-metrics-from-a-truetype-font-and-save-the-glyph-data-as-an-xml-document-preserve-ordered.cs) | `GlyphId`, `MoveTo`, `LineTo` | Read glyph outlines and metrics from a TrueType font and save the glyph data as an XML document. Pre... |
| [load-a-truetype-font-read-its-glyph-outlines-and-export-the-outlines-to-an-svg-file.cs](./load-a-truetype-font-read-its-glyph-outlines-and-export-the-outlines-to-an-svg-file.cs) | `FontSavingFormats`, `FontDefinition`, `FileSystemStreamSource` | Load a TrueType font, read its glyph outlines, and export the outlines to an SVG file. |

## Category Statistics

- Total examples: 46
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
