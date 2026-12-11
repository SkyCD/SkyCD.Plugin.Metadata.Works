namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksTruncatedNamedCompoundChainException(string name)
    : WorksDecodeException($"the compound document {name} chain is truncated");
