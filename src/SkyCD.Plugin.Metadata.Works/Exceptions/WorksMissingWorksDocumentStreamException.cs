namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksMissingWorksDocumentStreamException()
    : WorksDecodeException("the compound document does not contain a Works document stream");
