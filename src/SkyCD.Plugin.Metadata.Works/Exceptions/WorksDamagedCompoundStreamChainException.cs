namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksDamagedCompoundStreamChainException()
    : WorksDecodeException("the compound document stream chain is damaged");
