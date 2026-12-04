using NuGet.Parser.Config;
using NuGet.Common.Entity;
using NuGet.Common.Enum;

namespace NuGet.Parser.Extractor;

public interface IExtractor
{
    ExtractorType ExtractorType { get; }

    ParserConfig ParserConfig { get; set; }

    Task<List<StreamSpec>> ExtractStreamsAsync(string rawText);

    Task FetchPlayListAsync(List<StreamSpec> streamSpecs);
    Task RefreshPlayListAsync(List<StreamSpec> streamSpecs, CancellationToken cancellationToken = default, TimeSpan? requestTimeout = null);

    string PreProcessUrl(string url);

    void PreProcessContent();
}