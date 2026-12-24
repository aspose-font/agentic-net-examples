---
name: license-flags
description: C# examples for License Flags using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - License Flags

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **License Flags** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using Aspose.Font;` (15/15 files)
- `using Aspose.Font.Sources;` (15/15 files)
- `using System;` (15/15 files)
- `using System.IO;` (15/15 files)
- `using Aspose.Font.Ttf;` (14/15 files)
- `using System.Reflection;` (6/15 files)
- `using System.Collections.Generic;` (2/15 files)
- `using System.Linq;` (2/15 files)
- `using Aspose.Font.TtfTables;` (1/15 files)
- `using System.Text;` (1/15 files)
- `using System.Text.Json;` (1/15 files)

## Key API Surface

- `TtfFont` (15/15 files)
- `FileSystemStreamSource` (14/15 files)
- `FontDefinition` (13/15 files)
- `FontFileDefinition` (12/15 files)
- `LicenseFlags` (5/15 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [extract-licensing-flags-from-a-truetype-font-using-licenseflags-and-save-to-a-text-file-read-ttffont-ttftables.cs](./extract-licensing-flags-from-a-truetype-font-using-licenseflags-and-save-to-a-text-file-read-ttffont-ttftables.cs) | `TtfFont`, `LicenseFlags` | Extract licensing flags from a TrueType font using LicenseFlags and save to a text file. Read TtfFon... |
| [interpret-embedding-permission-types-from-truetype-licensing-flags-and-write-a-descriptive-report-file-read.cs](./interpret-embedding-permission-types-from-truetype-licensing-flags-and-write-a-descriptive-report-file-read.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Interpret embedding permission types from TrueType licensing flags and write a descriptive report fi... |
| [generate-a-csv-file-listing-truetype-licensing-flag-names-and-their-permission-descriptions-read-ttffont.cs](./generate-a-csv-file-listing-truetype-licensing-flag-names-and-their-permission-descriptions-read-ttffont.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Generate a CSV file listing TrueType licensing flag names and their permission descriptions. Read Tt... |
| [generate-a-plain-text-summary-of-allowed-embedding-types-from-truetype-licensing-flags-and-save-the-summary-read.cs](./generate-a-plain-text-summary-of-allowed-embedding-types-from-truetype-licensing-flags-and-save-the-summary-read.cs) | `TtfFont`, `LicenseFlags`, `FontDefinition` | Generate a plain text summary of allowed embedding types from TrueType licensing flags and save the... |
| [read-os-2-licensing-flags-from-the-truetype-font-and-save-raw-values-to-licenseflagstruetype-bin-read-ttffont.cs](./read-os-2-licensing-flags-from-the-truetype-font-and-save-raw-values-to-licenseflagstruetype-bin-read-ttffont.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Read OS/2 licensing flags from the TrueType font and save raw values to LicenseFlagsTrueType.bin. Re... |
| [interpret-the-truetype-licensing-flags-to-determine-allowed-embedding-modes-and-write-descriptions-to.cs](./interpret-the-truetype-licensing-flags-to-determine-allowed-embedding-modes-and-write-descriptions-to.cs) | `TtfFont`, `LicenseFlags`, `FontDefinition` | Interpret the TrueType licensing flags to determine allowed embedding modes and write descriptions t... |
| [create-a-csv-file-licensemodeallowedtruetype-csv-listing-each-embedding-mode-with-a-boolean-indicating-permission.cs](./create-a-csv-file-licensemodeallowedtruetype-csv-listing-each-embedding-mode-with-a-boolean-indicating-permission.cs) | `TtfFont`, `LicenseFlags`, `FontDefinition` | Create a CSV file LicenseModeAllowedTrueType.csv listing each embedding mode with a boolean indicati... |
| [produce-a-json-file-embeddingpermissionstruetype-json-mapping-embedding-modes-to-booleans-for-the-truetype-font.cs](./produce-a-json-file-embeddingpermissionstruetype-json-mapping-embedding-modes-to-booleans-for-the-truetype-font.cs) | `TtfFont`, `FileSystemStreamSource` | Produce a JSON file EmbeddingPermissionsTrueType.json mapping embedding modes to booleans for the Tr... |
| [generate-a-csv-file-licenseflagstruetype-csv-listing-each-os-2-flag-bit-and-its-description-for-the-truetype-font.cs](./generate-a-csv-file-licenseflagstruetype-csv-listing-each-os-2-flag-bit-and-its-description-for-the-truetype-font.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Generate a CSV file LicenseFlagsTrueType.csv listing each OS/2 flag bit and its description for the... |
| [generate-a-text-file-licenseflagsdescriptiontruetype-txt-with-human-readable-explanations-for-each-os-2-licensing.cs](./generate-a-text-file-licenseflagsdescriptiontruetype-txt-with-human-readable-explanations-for-each-os-2-licensing.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Generate a text file LicenseFlagsDescriptionTrueType.txt with human-readable explanations for each O... |
| [write-a-text-file-truetypeembeddingreport-txt-summarizing-licensing-flags-and-allowed-embedding-modes-read.cs](./write-a-text-file-truetypeembeddingreport-txt-summarizing-licensing-flags-and-allowed-embedding-modes-read.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Write a text file TrueTypeEmbeddingReport.txt summarizing licensing flags and allowed embedding mode... |
| [read-fstype-flag-from-os-2-table-via-licenseflags-and-write-licensing-mode-description-to-a-text-file-read.cs](./read-fstype-flag-from-os-2-table-via-licenseflags-and-write-licensing-mode-description-to-a-text-file-read.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Read fsType flag from OS/2 table via LicenseFlags and write licensing mode description to a text fil... |
| [document-whether-the-os-2-table-contains-the-fstype-flag-and-save-the-presence-information-to-a-text-file-read.cs](./document-whether-the-os-2-table-contains-the-fstype-flag-and-save-the-presence-information-to-a-text-file-read.cs) | `TtfFont`, `LicenseFlags`, `FontDefinition` | Document whether the OS/2 table contains the fsType flag and save the presence information to a text... |
| [write-a-text-file-indicating-which-embedding-mode-editable-installable-preview-print-restricted-is-permitted.cs](./write-a-text-file-indicating-which-embedding-mode-editable-installable-preview-print-restricted-is-permitted.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Write a text file indicating which embedding mode (Editable, Installable, Preview/Print, Restricted)... |
| [export-the-licensing-mode-description-followed-by-a-brief-note-on-embedding-restrictions-to-a-text-file-read.cs](./export-the-licensing-mode-description-followed-by-a-brief-note-on-embedding-restrictions-to-a-text-file-read.cs) | `TtfFont`, `FontDefinition`, `FileSystemStreamSource` | Export the licensing mode description followed by a brief note on embedding restrictions to a text f... |

## Category Statistics

- Total examples: 15
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
