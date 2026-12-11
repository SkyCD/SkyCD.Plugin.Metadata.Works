using System;

namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksDocumentParseException(Exception innerException)
    : WorksDecodeException("the document structure could not be parsed", innerException);
