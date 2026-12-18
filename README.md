[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Works?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Works?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Works/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Works/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Works/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Works/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Works/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Microsoft Works Document Metadata and Preview

[Microsoft Works](https://en.wikipedia.org/wiki/Microsoft_Works) is an older word processor whose
documents end in `.wps`. When SkyCD scans a folder, this plugin reads what each of those documents
says about itself: the title, author, subject, keywords and comments, who last saved the file, the
company and category, the dates it was created, last changed and last printed, and its page, word
and character counts. It also supplies a preview picture, either the image the document already
carries or a page-shaped drawing of the text at its start. Everything comes from the file itself, so
there is no online lookup and no account, and the document is never changed.

## What this plugin reads

Document details, when the document records them:

- `Title`, `Subject`, `Author`, `Keywords`, `Comments`, `Template`, `LastSavedBy`,
  `RevisionNumber` and `ApplicationName`
- `Category`, `Manager`, `Company`, `ContentStatus` and `Language`
- `CreatedAt`, `ModifiedAt` and `LastPrintedAt`
- `PageCount`, `WordCount` and `CharacterCount`
- The Works generation that saved the file, reported as `FormatVersion` (`2`, `3`, `4`, `2000` or
  `7/8`)

Text is decoded with the character set the document itself records, so accented titles and author
names read correctly instead of turning into garbled symbols.

A preview picture:

- The picture already inside the document, when it carries one, is stored as it is.
- Otherwise the plugin draws the leading text as a page image, up to 768 pixels on the longest edge
  and 20,000 characters.

## Not supported

- Password-protected documents are reported as needing a password and are never unlocked. No
  password is asked for, guessed or kept.
- Early Works 2 files stored as a single flat block carry no document details, so only the format
  facts are collected and no preview is drawn.
- A document whose opening text is shorter than 64 characters or 8 words gets no preview, because
  there is not enough text to draw honestly.
- Only `.wps` word processor documents are claimed. Other Works file types are left alone.
- Nothing is converted or exported. The plugin collects details and a preview picture and writes
  neither back into the document.
- A file larger than the plugin's size limit (64 MB by default; SkyCD's own limit usually applies
  first) is refused with a message that says so.
- A damaged or unreadable document produces no details and the scan moves on to the next file.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Microsoft Works Document Metadata and Preview" in the marketplace and choose
   **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Works.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Works/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the contents of its `lib/` folder into a
   new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Version 0.1.6 needs SkyCD 3.0.3 or newer. Releases also feed the marketplace:
[plugins.json manifest](https://skycd.github.io/SkyCD.Plugin.Metadata.Works/plugins.json) and
[NuGet service index](https://skycd.github.io/SkyCD.Plugin.Metadata.Works/index.json).

## Usage

The plugin adds no window of its own. It answers the metadata collection that runs while SkyCD
scans a folder, and the wizard you run on files you select afterwards.

1. Install the plugin. Nothing else needs switching on: it takes part in the ordinary metadata
   collection.
2. Scan or rescan the folder that holds your Works documents, for example a folder containing
   `Quarterly Report.wps`.
3. After the scan, each document's entry carries the values the file provides, for example
   `Title` = `Quarterly Report`, `Author` = `A. Writer` and `PageCount` = 5. A field the document
   does not carry stays empty rather than being filled with a guess, so an empty field means the
   document did not say.
4. For files you catalogued before installing the plugin, select them and choose
   **Tools → Fill missing data…**. The wizard asks this plugin and writes the answers as ordinary
   catalog properties.
5. Preview pictures are stored with the entry as its thumbnail image. A document with its own
   picture keeps that picture; the rest get the drawing of their opening text.

When a file cannot be read, SkyCD records the reason in your own language, for example that the
document is protected, that it ended before all its data could be read, or that its structure is
damaged.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses:

- [OpenMcdf](third-party-licenses/OpenMcdf) (MPL-2.0)

## Contributing

- Report bugs and request features through
  [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Works/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK. This plugin builds entirely from the published
  `SkyCD.SDK` NuGet package, so no SkyCD source checkout is required; restore needs read access to
  the SkyCD GitHub Packages feed.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Metadata.Works/SkyCD.Plugin.Metadata.Works.csproj -c Release` and
  `dotnet test tests/SkyCD.Plugin.Metadata.Works.Tests/SkyCD.Plugin.Metadata.Works.Tests.csproj -c Release`.