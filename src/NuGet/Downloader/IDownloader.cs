using NuGet.Common.Entity;
using NuGet.Entity;

namespace NuGet.Downloader;

internal interface IDownloader
{
    Task<DownloadResult?> DownloadSegmentAsync(MediaSegment segment, string savePath, SpeedContainer speedContainer, Dictionary<string, string>? headers = null, bool singleFile = false, CancellationToken cancellationToken = default, bool throwOnFailure = false, TimeSpan? networkTimeout = null);
}