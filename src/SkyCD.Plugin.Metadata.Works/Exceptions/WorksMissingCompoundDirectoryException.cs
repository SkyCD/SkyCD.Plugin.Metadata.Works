namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksMissingCompoundDirectoryException()
    : WorksDecodeException("the compound document has no directory entries");
