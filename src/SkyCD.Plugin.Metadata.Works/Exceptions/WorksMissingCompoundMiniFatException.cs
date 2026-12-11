namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksMissingCompoundMiniFatException()
    : WorksDecodeException("the compound document has no mini FAT");
