namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksInvalidMn0HeaderException()
    : WorksDecodeException("the MN0 stream does not begin with a Works header");
