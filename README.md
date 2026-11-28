# Microsoft Works Document Metadata and Preview for SkyCD

Read document properties and preview Microsoft Works word processor files.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **Microsoft Works Document Metadata and Preview**, and install it. Restart SkyCD to load the plugin.

## Supported formats

[Microsoft Works WPS](https://en.wikipedia.org/wiki/Microsoft_Works).

## Run the tests

Run the test suite with the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source.

    dotnet test tests/SkyCD.Plugin.Metadata.Works.Tests/SkyCD.Plugin.Metadata.Works.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) accompanies the extracted code.
