namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksUnsupportedCompoundSectorSizeException()
    : WorksDecodeException("the compound document declares an unsupported sector size");
