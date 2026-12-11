namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksInvalidCompoundFatCountException()
    : WorksDecodeException("the compound document declares more FAT sectors than it contains");
