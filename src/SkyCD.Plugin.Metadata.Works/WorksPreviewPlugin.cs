using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Works.Exceptions;
using SkyCD.Plugin.Metadata.Works.Export;
using SkyCD.Plugin.Metadata.Works.Models;
using SkyCD.Plugin.Metadata.Works.Parsing;

namespace SkyCD.Plugin.Metadata.Works;

/// <summary>
/// Produces a page-shaped thumbnail of a Microsoft Works document without altering it.
/// </summary>
/// <remarks>
/// An embedded preview image is published as-is when the document carries one. Otherwise a bounded sample of
/// the leading body text is drawn as a page. A flat Works 2 file, an unsupported body or an empty sample yields
/// an explicit empty artifact list, so the caller shows "no preview" rather than a broken image. Rendering is
/// delegated to <see cref="IWorksThumbnailRenderer"/> so a missing rasterizer degrades to metadata only, and
/// generation never changes or blocks metadata extraction. Encrypted documents are never decrypted.
/// </remarks>
public sealed class WorksPreviewPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Works Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private readonly WorksPluginOptions options;
    private readonly IWorksThumbnailRenderer renderer;

    public WorksPreviewPlugin()
        : this(WorksPluginOptions.Default, new SkiaWorksThumbnailRenderer())
    {
    }

    public WorksPreviewPlugin(WorksPluginOptions options)
        : this(options, new SkiaWorksThumbnailRenderer())
    {
    }

    /// <summary>Hosts and tests may supply their own renderer.</summary>
    public WorksPreviewPlugin(WorksPluginOptions options, IWorksThumbnailRenderer renderer)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    public string OutputSchemaId => WorksSchema.PreviewSchemaId;
    public int OutputSchemaVersion => WorksSchema.PreviewSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => WorksSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => WorksSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => WorksSchema.ContentTypes;
    public int GatheringPriority => 0;
    public bool IsOptIn => false;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);

        // Checked before any read: with no rasterizer there is nothing to produce, so the source budget is
        // left untouched and the metadata capability carries the result alone.
        if (!renderer.IsAvailable)
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        try
        {
            var preview = await WorksPreviewSourceReader.ReadAsync(input, properties, options, cancellationToken)
                .ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.4));

            if (preview.EmbeddedImage is { Length: > 0 } image && preview.EmbeddedContentType is { } contentType)
            {
                input.Progress?.Report(new MediaProgress(1));
                properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(contentType, image);
                return MetadataGatheringResult.Success(SourceId);
            }

            var paragraphs = WorksTextSampleReader.Read(preview.TextBody, preview.IsWideText,
                options.MaxTextCharacters);
            if (paragraphs.Count == 0)
            {
                // A flat file or a body without a readable text run has no honest image to show.
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            var png = await renderer
                .RenderAsync(paragraphs, options.MaxThumbnailDimension, options.MaxTextCharacters,
                    cancellationToken)
                .ConfigureAwait(false);

            input.Progress?.Report(new MediaProgress(1));

            if (png is null || png.Length == 0)
            {
                return MetadataGatheringResult.Skip(SourceId);
            }

            properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact("image/png", png);
            return MetadataGatheringResult.Success(SourceId);
        }
        catch (Exception exception) when (exception is WorksDecodeException
                                              or WorksAuthenticationRequiredException
                                              or WorksSourceTooLargeException
                                              or OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new WorksDocumentParseException(exception);
        }
    }
}
