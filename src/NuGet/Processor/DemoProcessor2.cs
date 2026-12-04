using NuGet.Common.Entity;
using NuGet.Common.Enum;
using NuGet.Common.Log;
using NuGet.Common.Util;
using NuGet.Parser.Config;
using NuGet.Parser.Processor;
using NuGet.Parser.Processor.HLS;

namespace NuGet.Processor;

internal class DemoProcessor2 : KeyProcessor
{
    public override bool CanProcess(ExtractorType extractorType, string keyLine, string m3u8Url, string m3u8Content, ParserConfig parserConfig)
    {
        return extractorType == ExtractorType.HLS  && parserConfig.Url.Contains("playertest.longtailvideo.com");
    }

    public override EncryptInfo Process(string keyLine, string m3u8Url, string m3u8Content, ParserConfig parserConfig)
    {
        Logger.InfoMarkUp($"[white on green]My Key Processor => {keyLine}[/]");
        var info = new DefaultHLSKeyProcessor().Process(keyLine, m3u8Url, m3u8Content, parserConfig);
        Logger.InfoMarkUp("[red]" + HexUtil.BytesToHex(info.Key!, " ") + "[/]");
        return info;
    }
}