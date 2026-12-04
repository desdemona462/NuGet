using NuGet.Enum;

namespace NuGet.Entity;

internal class MuxOptions
{
    public bool UseMkvmerge { get; set; } = false;
    public MuxFormat MuxFormat { get; set; } = MuxFormat.MP4;
    public bool KeepFiles { get; set; } = false;
    public bool SkipSubtitle { get; set; } = false;
    public string? BinPath { get; set; }
}