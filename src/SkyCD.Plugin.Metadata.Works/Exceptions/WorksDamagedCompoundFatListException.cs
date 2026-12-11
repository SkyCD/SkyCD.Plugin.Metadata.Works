namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksDamagedCompoundFatListException()
    : WorksDecodeException("the compound document FAT sector list is damaged");
