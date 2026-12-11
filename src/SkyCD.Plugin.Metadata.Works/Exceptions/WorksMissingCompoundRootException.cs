namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksMissingCompoundRootException()
    : WorksDecodeException("the compound document has no root entry");
