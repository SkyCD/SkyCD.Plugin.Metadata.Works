using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Imaging;

namespace SkyCD.Plugin.Metadata.Works.Export;

/// <summary>
/// Lays out the recovered text sample as a page and encodes it to PNG with SkiaSharp.
/// </summary>
/// <remarks>
/// Every rasterizer failure degrades to "no preview": a missing native library, an unavailable font or a
/// surface that cannot be allocated all return null, because metadata is still worth cataloguing when the
/// thumbnail cannot be drawn.
/// </remarks>
public sealed class SkiaWorksThumbnailRenderer : IWorksThumbnailRenderer
{
    public bool IsAvailable => true;

    public Task<byte[]?> RenderAsync(
        IReadOnlyList<string> paragraphs,
        int maxDimension,
        int maxCharacters,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(paragraphs);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDimension);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCharacters);

        try
        {
            return Task.FromResult(RenderCore(paragraphs, maxDimension, maxCharacters, cancellationToken));
        }
        catch (Exception exception) when (exception is DllNotFoundException
            or TypeInitializationException
            or EntryPointNotFoundException
            or InvalidOperationException
            or ArgumentException
            or NotSupportedException)
        {
            return Task.FromResult<byte[]?>(null);
        }
    }

    private static byte[]? RenderCore(
        IReadOnlyList<string> paragraphs,
        int maxDimension,
        int maxCharacters,
        CancellationToken cancellationToken)
    {
        using var page = DocumentThumbnailRenderer.TryCreate(maxDimension);
        if (page is null)
        {
            return null;
        }

        foreach (var paragraph in paragraphs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!page.TryDrawText(paragraph, maxCharacters: maxCharacters, countWhitespace: true))
            {
                break;
            }

            // Each Works paragraph ends with a hard line break.
            page.AdvanceLine();
            if (page.IsFinished)
            {
                break;
            }
        }

        return page.EncodePng();
    }
}
