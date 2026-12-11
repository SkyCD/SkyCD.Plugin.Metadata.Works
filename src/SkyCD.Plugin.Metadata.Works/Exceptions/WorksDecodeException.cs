using System;

namespace SkyCD.Plugin.Metadata.Works.Exceptions;

/// <summary>
/// Exception thrown when a source claims to be a Microsoft Works document but cannot be read.
/// </summary>
public abstract class WorksDecodeException : Exception
{
    private const string PredefinedMessage = "The Microsoft Works document could not be read.";

    protected WorksDecodeException()
        : base(PredefinedMessage)
    {
    }

    protected WorksDecodeException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected WorksDecodeException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
