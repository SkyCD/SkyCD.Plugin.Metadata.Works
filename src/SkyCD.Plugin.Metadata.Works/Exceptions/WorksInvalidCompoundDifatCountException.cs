namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksInvalidCompoundDifatCountException()
    : WorksDecodeException("the compound document declares more DIFAT sectors than it contains");
