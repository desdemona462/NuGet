using NuGet.Common.Enum;
using NuGet.Parser.Config;

namespace NuGet.Parser.Processor;

public abstract class UrlProcessor
{
    public abstract bool CanProcess(ExtractorType extractorType, string oriUrl, ParserConfig parserConfig);
    public abstract string Process(string oriUrl, ParserConfig parserConfig);
}