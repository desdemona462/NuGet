using NuGet.Common.Enum;
using NuGet.Parser.Config;

namespace NuGet.Parser.Processor;

public abstract class ContentProcessor
{
    public abstract bool CanProcess(ExtractorType extractorType, string rawText, ParserConfig parserConfig);
    public abstract string Process(string rawText, ParserConfig parserConfig);
}