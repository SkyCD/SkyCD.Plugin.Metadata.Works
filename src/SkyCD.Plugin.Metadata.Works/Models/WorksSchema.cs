using SkyCD.SDK.Capabilities.Properties;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Works.Models;

/// <summary>
/// Stable schema identities, field keys and source types published by the Microsoft Works plugin. Field keys
/// and units are part of the cached-data contract: changing the meaning or unit of a field requires a new
/// schema version, because the host keys stored results by schema id and version.
/// </summary>
public static class WorksSchema
{
    public const string MetadataSchemaId = "skycd.works.metadata";
    public const int MetadataSchemaVersion = 1;

    public const string PreviewSchemaId = "skycd.works.preview";
    public const int PreviewSchemaVersion = 2;

    public const string Container = "Container";
    public const string Storage = "Storage";
    public const string FormatVersion = "FormatVersion";

    public const string Title = "Title";
    public const string Subject = "Subject";
    public const string Author = "Author";
    public const string Keywords = "Keywords";
    public const string Comments = "Comments";
    public const string Template = "Template";
    public const string LastSavedBy = "LastSavedBy";
    public const string RevisionNumber = "RevisionNumber";
    public const string ApplicationName = "ApplicationName";

    public const string Category = "Category";
    public const string Manager = "Manager";
    public const string Company = "Company";
    public const string ContentStatus = "ContentStatus";
    public const string Language = "Language";

    public const string CreatedAt = "CreatedAt";
    public const string ModifiedAt = "ModifiedAt";
    public const string LastPrintedAt = "LastPrintedAt";

    public const string PageCount = "PageCount";
    public const string WordCount = "WordCount";
    public const string CharacterCount = "CharacterCount";

    public static readonly IReadOnlyList<string> Extensions = [".wps"];

    public static readonly IReadOnlyList<string> ContentTypes = ["application/vnd.ms-works"];

    public static MediaMetadataSchema Metadata { get; } = new(MetadataSchemaId, MetadataSchemaVersion,
    [
        new MediaMetadataField(Container),
        new MediaMetadataField(Storage),
        new MediaMetadataField(FormatVersion),
        new MediaMetadataField(Title),
        new MediaMetadataField(Subject),
        new MediaMetadataField(Author),
        new MediaMetadataField(Keywords),
        new MediaMetadataField(Comments),
        new MediaMetadataField(Template),
        new MediaMetadataField(LastSavedBy),
        new MediaMetadataField(RevisionNumber),
        new MediaMetadataField(ApplicationName),
        new MediaMetadataField(Category),
        new MediaMetadataField(Manager),
        new MediaMetadataField(Company),
        new MediaMetadataField(ContentStatus),
        new MediaMetadataField(Language),
        new MediaMetadataField(CreatedAt),
        new MediaMetadataField(ModifiedAt),
        new MediaMetadataField(LastPrintedAt),
        new MediaMetadataField(PageCount),
        new MediaMetadataField(WordCount),
        new MediaMetadataField(CharacterCount)
    ]);

    public static MediaMetadataSchema Preview { get; } = new(PreviewSchemaId, PreviewSchemaVersion, [new MediaMetadataField(KnownPropertyKeys.Thumbnail)]);
}
