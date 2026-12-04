using NuGet.Common.Enum;
using NuGet.Common.Log;
using NuGet.Parser.Config;
using NuGet.Parser.Processor;

namespace NuGet.Processor;

internal class DemoProcessor : ContentProcessor
{

    public override bool CanProcess(ExtractorType extractorType, string rawText, ParserConfig parserConfig)
    {
        return extractorType == ExtractorType.MPEG_DASH && parserConfig.Url.Contains("bitmovin");
    }

    public override string Process(string rawText, ParserConfig parserConfig)
    {
        Logger.InfoMarkUp("[red]Match bitmovin![/]");
        return rawText;
    }
}