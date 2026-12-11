using System.Linq;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.Metadata.Works.Tests;

public sealed class ExceptionCatalogTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void RegistersTypedMetadataErrors(string culture)
    {
        Assert.Single(typeof(WorksMetadataPlugin).GetConstructors());
        var registry = new RecordingTranslationRegistry();
        _ = new WorksMetadataPlugin(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var exceptionTypes = typeof(WorksMetadataPlugin).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.Namespace == "SkyCD.Plugin.Metadata.Works.Exceptions").ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, type =>
        {
            var key = ExceptionTranslationKey.FromType(type);
            Assert.StartsWith("exceptions.sky_cd.plugin.metadata.works.exceptions.", key);
            Assert.Contains($"            {key[(key.LastIndexOf('.') + 1)..]}: \"", yaml);
        });
    }
}
