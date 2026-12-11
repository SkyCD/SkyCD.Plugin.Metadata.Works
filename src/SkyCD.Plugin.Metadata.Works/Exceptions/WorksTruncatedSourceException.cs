using System;

namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksTruncatedSourceException(Exception innerException)
    : WorksDecodeException("the source ended before its reported length", innerException);
