namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksDamagedNamedCompoundChainException(string name)
    : WorksDecodeException($"the compound document {name} chain is damaged");
