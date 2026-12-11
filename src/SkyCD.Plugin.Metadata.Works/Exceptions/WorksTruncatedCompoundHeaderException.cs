namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksTruncatedCompoundHeaderException()
    : WorksDecodeException("the compound document header is truncated");
