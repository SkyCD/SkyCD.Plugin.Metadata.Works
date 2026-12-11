namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksEmptySourceException()
    : WorksDecodeException("the source is empty");
