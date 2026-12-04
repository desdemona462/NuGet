using NuGet.Common.Entity;
using NuGet.Common.Enum;
using NuGet.Common.Resource;
using NuGet.Parser.Config;

namespace NuGet.Parser.Extractor;

internal class LiveTSExtractor : IExtractor
{
    public ExtractorType ExtractorType => ExtractorType.HTTP_LIVE;

    public ParserConfig ParserConfig {get; set;}

    public LiveTSExtractor(ParserConfig parserConfig)
    {
        this.ParserConfig = parserConfig;
    }

    public Task<List<StreamSpec>> ExtractStreamsAsync(string rawText)
    {
        return Task.FromResult(new List<StreamSpec>
        {
            new()
            {
                OriginalUrl = ParserConfig.OriginalUrl,
                Url = ParserConfig.Url,
                Playlist = new Playlist(),
                GroupId = ResString.ReLiveTs
            }
        });
    }

    public Task FetchPlayListAsync(List<StreamSpec> streamSpecs)
    {
        throw new NotImplementedException();
    }

    public void PreProcessContent()
    {
        throw new NotImplementedException();
    }

    public string PreProcessUrl(string url)
    {
        throw new NotImplementedException();
    }

    public Task RefreshPlayListAsync(List<StreamSpec> streamSpecs, CancellationToken cancellationToken = default, TimeSpan? requestTimeout = null)
    {
        throw new NotImplementedException();
    }
}