using System;
using System.Buffers.Binary;
using SkyCD.Plugin.Metadata.Works.Exceptions;
using SkyCD.Plugin.Metadata.Works.Parsing;
using Xunit;

namespace SkyCD.Plugin.Metadata.Works.Tests;

public class CompoundFileTests
{
    private static readonly byte[] Signature = [0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1];

    [Fact]
    public void SourceWithoutSignature_IsRejected()
    {
        Assert.Throws<WorksInvalidCompoundSignatureException>(
            () => CompoundFile.Open("plain text"u8.ToArray()));
    }

    [Fact]
    public void SignatureWithoutHeader_IsRejectedAsTruncated()
    {
        Assert.Throws<WorksTruncatedCompoundHeaderException>(() => CompoundFile.Open(Signature));
    }

    [Fact]
    public void HeaderBeforeTheDocumentEnds_IsRejectedAsTruncated()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());

        Assert.Throws<WorksTruncatedCompoundDocumentException>(
            () => CompoundFile.Open(data.AsSpan(0, 700).ToArray()));
    }

    [Fact]
    public void UnsupportedSectorShift_IsRejectedBeforeOpening()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(30), 10);

        Assert.Throws<WorksUnsupportedCompoundSectorSizeException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void Version4SectorSizeLargerThanTheFile_IsRejectedAsTruncated()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(30), 12);

        Assert.Throws<WorksTruncatedCompoundDocumentException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void FatSectorCountBeyondTheFile_IsRejected()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(44), 10_000);

        Assert.Throws<WorksInvalidCompoundFatCountException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void DifatSectorCountBeyondTheFile_IsRejected()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(72), 10_000);

        Assert.Throws<WorksInvalidCompoundDifatCountException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void MissingDirectorySector_IsRejectedBeforeOpening()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(48), 0xFFFFFFFE);

        Assert.Throws<WorksMissingCompoundDirectoryException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void DirectorySectorBeyondTheFile_IsReportedAsDamaged()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(48), 0xFFFFFFFF);

        Assert.Throws<WorksDamagedNamedCompoundChainException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void MiniFatSectorBeyondTheFile_IsReportedAsDamaged()
    {
        var data = WorksFixtures.Works3(WorksFixtures.FullSummary());
        var sectorCount = (data.Length - 512) / 512;
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(60), (uint)sectorCount);

        Assert.Throws<WorksDamagedNamedCompoundChainException>(() => CompoundFile.Open(data));
    }

    [Fact]
    public void MissingNamedStreams_AreReportedAsAbsent()
    {
        using var compound = CompoundFile.Open(WorksFixtures.Works3(WorksFixtures.FullSummary()));

        Assert.False(compound.TryReadStream("Missing", 1024, out var stream));
        Assert.Empty(stream);
        Assert.False(compound.TryReadStreamPrefix("Missing", 16, out _, out var length));
        Assert.Equal(0, length);
    }

    [Fact]
    public void RegularStreamSpanningSeveralSectors_IsReadWhole()
    {
        using var compound = CompoundFile.Open(WorksFixtures.LargeRegularStreamCompound());

        Assert.True(compound.TryReadStream("Other", 4096, out var stream));
        Assert.Equal(4096, stream.Length);
    }

    [Fact]
    public void RegularStreamLargerThanTheBound_IsRefusedWithoutReading()
    {
        using var compound = CompoundFile.Open(WorksFixtures.LargeRegularStreamCompound());

        Assert.False(compound.TryReadStream("Other", 1024, out var stream));
        Assert.Empty(stream);
    }

    [Fact]
    public void DeclaredStreamSizeBeyondTheBound_IsRefusedWithoutAllocation()
    {
        var data = WorksFixtures.SetSummaryDeclaredSize(
            WorksFixtures.Works3(WorksFixtures.FullSummary(), WorksFixtures.FullDocumentSummary()), 0x4000_0000);
        using var compound = CompoundFile.Open(data);

        Assert.False(compound.TryReadStream(WorksFixtures.SummaryStream, 4 * 1024 * 1024, out var stream));
        Assert.Empty(stream);
    }

    [Fact]
    public void StreamPrefix_ReadsOnlyTheRequestedBytesAndReportsTheLength()
    {
        using var compound = CompoundFile.Open(WorksFixtures.LargeRegularStreamCompound());

        Assert.True(compound.TryReadStreamPrefix("Other", 16, out var prefix, out var length));
        Assert.Equal(16, prefix.Length);
        Assert.Equal(4096, length);
    }

    [Fact]
    public void RegularFatChainCycle_IsReportedAsDamaged()
    {
        var data = WorksFixtures.CycleRegularStreamChain(WorksFixtures.LargeRegularStreamCompound());
        using var compound = CompoundFile.Open(data);

        Assert.Throws<WorksDamagedCompoundStreamChainException>(
            () => compound.TryReadStream("Other", 4096, out _));
    }

    [Fact]
    public void RegularFatChainEndingEarly_IsReportedAsDamaged()
    {
        var data = WorksFixtures.TruncateRegularStreamChain(WorksFixtures.LargeRegularStreamCompound());
        using var compound = CompoundFile.Open(data);

        Assert.Throws<WorksDamagedCompoundStreamChainException>(
            () => compound.TryReadStream("Other", 4096, out _));
    }

    [Fact]
    public void MiniFatChainCycle_IsReportedAsDamaged()
    {
        var data = WorksFixtures.CycleSummaryMiniChain(
            WorksFixtures.Works3(WorksFixtures.FullSummary(), WorksFixtures.FullDocumentSummary()));
        using var compound = CompoundFile.Open(data);

        Assert.Throws<WorksDamagedCompoundMiniStreamChainException>(
            () => compound.TryReadStream(WorksFixtures.SummaryStream, 1024 * 1024, out _));
    }

    [Fact]
    public void MiniFatChainEndingEarly_IsReportedAsDamaged()
    {
        var data = WorksFixtures.TruncateSummaryMiniChain(
            WorksFixtures.Works3(WorksFixtures.FullSummary(), WorksFixtures.FullDocumentSummary()));
        using var compound = CompoundFile.Open(data);

        Assert.Throws<WorksDamagedCompoundMiniStreamChainException>(
            () => compound.TryReadStream(WorksFixtures.SummaryStream, 1024 * 1024, out _));
    }
}
