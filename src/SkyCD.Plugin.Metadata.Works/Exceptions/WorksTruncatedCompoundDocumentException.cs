namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksTruncatedCompoundDocumentException()
    : WorksDecodeException("the compound document is truncated");
