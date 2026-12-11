namespace SkyCD.Plugin.Metadata.Works.Exceptions;

public sealed class WorksInvalidContentsHeaderException()
    : WorksDecodeException("the CONTENTS stream does not begin with a Works chunk header");
