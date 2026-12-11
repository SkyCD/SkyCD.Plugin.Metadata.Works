namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksTruncatedContentsStreamException()
    : WorksDecodeException("the CONTENTS stream is truncated");
