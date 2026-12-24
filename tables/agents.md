---
name: tables
description: C# examples for Tables using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Tables

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **Tables** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using Aspose.Font;` (27/27 files)
- `using System;` (27/27 files)
- `using System.IO;` (27/27 files)
- `using Aspose.Font.Ttf;` (26/27 files)
- `using Aspose.Font.Sources;` (25/27 files)
- `using Aspose.Font.TtfTables;` (9/27 files)
- `using System.Reflection;` (9/27 files)
- `using Aspose.Font.Glyphs;` (8/27 files)
- `using System.Collections.Generic;` (8/27 files)
- `using System.Text.Json;` (6/27 files)
- `using System.Linq;` (3/27 files)
- `using Aspose.Font.Renderers;` (2/27 files)
- `using Aspose.Font.TtfHelpers;` (2/27 files)
- `using System.Drawing.Drawing2D;` (2/27 files)
- `using System.Text.Json.Serialization;` (1/27 files)
- `using System.Xml;` (1/27 files)
- `using System.Xml.Linq;` (1/27 files)

## Key API Surface

- `TtfFont` (26/27 files)
- `FileSystemStreamSource` (14/27 files)
- `FontDefinition` (14/27 files)
- `FontFileDefinition` (7/27 files)
- `GlyphId` (4/27 files)
- `TtfTableRepository` (3/27 files)
- `TtfNameTable` (1/27 files)
- `TtfOs2Table` (1/27 files)
- `TtfPostTable` (1/27 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-font-enumerate-all-available-truetype-tables-through-ttftables-and-save-table-names-to-a-text-file.cs](./load-a-font-enumerate-all-available-truetype-tables-through-ttftables-and-save-table-names-to-a-text-file.cs) | `TtfFont`, `TtfTableRepository`, `FontDefinition` | Load a font, enumerate all available TrueType tables through TtfTables, and save table names to a te... |
| [load-a-font-enumerate-its-truetype-tables-and-generate-an-xml-document-listing-each-table-name-write-the-result.cs](./load-a-font-enumerate-its-truetype-tables-and-generate-an-xml-document-listing-each-table-name-write-the-result.cs) | `FontDefinition`, `FontFileDefinition`, `FileSystemStreamSource` | Load a font, enumerate its TrueType tables, and generate an XML document listing each table name. Wr... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-and-save-head-table-data-to-a-text.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-and-save-head-table-data-to-a-text.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, and save head table... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-enumerate-tables-via.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-enumerate-tables-via.cs) | `TtfFont`, `TtfTableRepository` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, enumerate tables vi... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-entries-from-ttfcmaptable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-entries-from-ttfcmaptable-and.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, cmap entries from T... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-read-glyph-count-from-ttffont.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-read-glyph-count-from-ttffont.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, read glyph count fr... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-read-offsets-from-ttflocatable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-read-offsets-from-ttflocatable-and.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, read offsets from T... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-hhea-metrics-from-ttfhheatable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-hhea-metrics-from-ttfhheatable-and.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, hhea metrics from T... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-horizontal-metrics-from.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-horizontal-metrics-from.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, horizontal metrics... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-maxp-values-from-ttfmaxptable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-maxp-values-from-ttfmaxptable-and.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, maxp values from Tt... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-os-2-data-from-ttfos2table-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-os-2-data-from-ttfos2table-and.cs) | `TtfFont`, `TtfOs2Table` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, OS/2 data from TtfO... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-name-entries-from-ttfnametable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-name-entries-from-ttfnametable-and.cs) | `TtfFont`, `TtfNameTable`, `FontDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, name entries from T... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-post-data-from-ttfposttable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-post-data-from-ttfposttable-and.cs) | `TtfFont`, `TtfPostTable` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, post data from TtfP... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-kerning-pairs-using-metrics.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-kerning-pairs-using-metrics.cs) | `TtfFont`, `GlyphId`, `FontDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, kerning pairs using... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-control-values-from-ttfcvttable.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-control-values-from-ttfcvttable.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, control values from... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-program-bytes-from-ttffpgmtable.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-program-bytes-from-ttffpgmtable.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, program bytes from... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-preparation-program-from.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-preparation-program-from.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, preparation program... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-glyph-count-from-numglyphs-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-glyph-count-from-numglyphs-and.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, glyph count from Nu... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-tags-via-ttftablerepository-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-tags-via-ttftablerepository-and.cs) | `TtfFont`, `TtfTableRepository`, `FontDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, tags via TtfTableRe... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-subtable-from-ttfcmaptable.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-subtable-from-ttfcmaptable.cs) | `TtfFont`, `GlyphId`, `FontDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, cmap subtable from... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-advance-widths-from-ttfhmtxtable.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-advance-widths-from-ttfhmtxtable.cs) | `TtfFont`, `GlyphId`, `FontDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, advance widths from... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-numglyphs-from-ttfmaxptable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-numglyphs-from-ttfmaxptable-and.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, NumGlyphs from TtfM... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-post-data-from-ttfposttable-and-66190.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-post-data-from-ttfposttable-and-66190.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, post data from TtfP... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-non-zero-kerning-pairs-using.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-non-zero-kerning-pairs-using.cs) | `TtfFont`, `GlyphId` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, non-zero kerning pa... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-control-values-from-ttfcvttable-66192.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-control-values-from-ttfcvttable-66192.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, control values from... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-bytes-from-ttffpgmtable-and-write.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-bytes-from-ttffpgmtable-and-write.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, bytes from TtfFpgmT... |
| [load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-formats-from-ttfcmaptable-and.cs](./load-a-local-truetype-font-through-font-open-with-fonttype-ttf-cast-to-ttffont-cmap-formats-from-ttfcmaptable-and.cs) | `TtfFont` | Load a local TrueType font through Font.Open with FontType.TTF, cast to TtfFont, cmap formats from T... |

## Category Statistics

- Total examples: 27
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
