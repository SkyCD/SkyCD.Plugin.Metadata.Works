namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksInvalidCompoundSignatureException()
    : WorksDecodeException("the source is not a compound file");
