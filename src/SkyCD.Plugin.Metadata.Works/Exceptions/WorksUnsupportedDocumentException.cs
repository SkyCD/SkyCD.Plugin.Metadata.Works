namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksUnsupportedDocumentException()
    : WorksDecodeException("the source is not a Microsoft Works document");
