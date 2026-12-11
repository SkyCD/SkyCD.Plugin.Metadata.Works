using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Works.Exceptions;
using SkyCD.Plugin.Metadata.Works.Models;
using SkyCD.Plugin.Metadata.Works.Parsing;

namespace SkyCD.Plugin.Metadata.Works;

/// <summary>
/// Extracts document summary metadata from a Microsoft Works word processor file without altering it.
/// </summary>
/// <remarks>
/// Works 3 and later store the standard OLE summary property sets inside a compound file, while Works 2 files
/// are flat and carry no such summary. The plugin holds bytes through the host's bounded source, never a path,
/// so nothing in a document can make it open another file. A field the document does not carry is omitted
/// rather than published as an empty string or zero, which keeps "unknown" distinguishable from "none".
/// Password-protected documents are never decrypted, and no credential is requested, guessed or stored.
/// </remarks>
public sealed class WorksMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Works Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const uint TitleProperty = 2;
    private const uint SubjectProperty = 3;
    private const uint AuthorProperty = 4;
    private const uint KeywordsProperty = 5;
    private const uint CommentsProperty = 6;
    private const uint TemplateProperty = 7;
    private const uint LastSavedByProperty = 8;
    private const uint RevisionNumberProperty = 9;
    private const uint LastPrintedProperty = 11;
    private const uint CreatedProperty = 12;
    private const uint ModifiedProperty = 13;
    private const uint PageCountProperty = 14;
    private const uint WordCountProperty = 15;
    private const uint CharacterCountProperty = 16;
    private const uint ApplicationNameProperty = 18;

    private const uint CategoryProperty = 2;
    private const uint ManagerProperty = 14;
    private const uint CompanyProperty = 15;
    private const uint ContentStatusProperty = 27;
    private const uint LanguageProperty = 28;

    private readonly WorksPluginOptions options;

    public WorksMetadataPlugin()
        : this(WorksPluginOptions.Default)
    {
    }

    public WorksMetadataPlugin(WorksPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public string OutputSchemaId => WorksSchema.MetadataSchemaId;
    public int OutputSchemaVersion => WorksSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => WorksSchema.MetadataPropertyKeys;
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

        try
        {
            var extracted = await WorksSourceReader.ReadAllAsync(input, properties, options, cancellationToken)
                .ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.5));

            cancellationToken.ThrowIfCancellationRequested();
            var document = new WorksDocument(extracted.FormatVersion, extracted.Storage, extracted.Summary,
                extracted.DocumentSummary);
            input.Progress?.Report(new MediaProgress(0.9));

            WriteProperties(properties, document);
            input.Progress?.Report(new MediaProgress(1));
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

    private static void WriteProperties(IDictionary<string, object> properties, WorksDocument document)
    {
        properties[WorksSchema.Container] = "works";
        properties[WorksSchema.Storage] = document.Storage;
        properties[WorksSchema.FormatVersion] = document.FormatVersion;

        var summary = document.Summary;
        AddText(properties, WorksSchema.Title, Text(summary, TitleProperty));
        AddText(properties, WorksSchema.Subject, Text(summary, SubjectProperty));
        AddText(properties, WorksSchema.Author, Text(summary, AuthorProperty));
        AddText(properties, WorksSchema.Keywords, Text(summary, KeywordsProperty));
        AddText(properties, WorksSchema.Comments, Text(summary, CommentsProperty));
        AddText(properties, WorksSchema.Template, Text(summary, TemplateProperty));
        AddText(properties, WorksSchema.LastSavedBy, Text(summary, LastSavedByProperty));
        AddText(properties, WorksSchema.RevisionNumber, Text(summary, RevisionNumberProperty));
        AddText(properties, WorksSchema.ApplicationName, Text(summary, ApplicationNameProperty));

        var documentSummary = document.DocumentSummary;
        AddText(properties, WorksSchema.Category, Text(documentSummary, CategoryProperty));
        AddText(properties, WorksSchema.Manager, Text(documentSummary, ManagerProperty));
        AddText(properties, WorksSchema.Company, Text(documentSummary, CompanyProperty));
        AddText(properties, WorksSchema.ContentStatus, Text(documentSummary, ContentStatusProperty));
        AddText(properties, WorksSchema.Language, Text(documentSummary, LanguageProperty));

        AddTimestamp(properties, WorksSchema.LastPrintedAt, Timestamp(summary, LastPrintedProperty));
        AddTimestamp(properties, WorksSchema.CreatedAt, Timestamp(summary, CreatedProperty));
        AddTimestamp(properties, WorksSchema.ModifiedAt, Timestamp(summary, ModifiedProperty));

        AddPositiveInteger(properties, WorksSchema.PageCount, Integer(summary, PageCountProperty));
        AddPositiveInteger(properties, WorksSchema.WordCount, Integer(summary, WordCountProperty));
        AddPositiveInteger(properties, WorksSchema.CharacterCount, Integer(summary, CharacterCountProperty));

    }

    private static string? Text(IReadOnlyDictionary<uint, object> values, uint propertyId)
    {
        if (!values.TryGetValue(propertyId, out var value))
        {
            return null;
        }

        return value switch
        {
            string text => text,
            long number => number.ToString(CultureInfo.InvariantCulture),
            _ => null
        };
    }

    private static long? Integer(IReadOnlyDictionary<uint, object> values, uint propertyId) =>
        values.TryGetValue(propertyId, out var value) && value is long number ? number : null;

    private static DateTimeOffset? Timestamp(IReadOnlyDictionary<uint, object> values, uint propertyId) =>
        values.TryGetValue(propertyId, out var value) && value is DateTimeOffset timestamp ? timestamp : null;

    private static void AddText(IDictionary<string, object> properties, string key, string? text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            properties[key] = text;
        }
    }

    private static void AddTimestamp(IDictionary<string, object> properties, string key, DateTimeOffset? timestamp)
    {
        if (timestamp is { } value)
        {
            properties[key] = value;
        }
    }

    private static void AddPositiveInteger(IDictionary<string, object> properties, string key, long? number)
    {
        if (number is > 0)
        {
            properties[key] = number.Value;
        }
    }
}
