using Xunit;

namespace NXAI.Integration.PulsePpg.Tests;

public sealed class PpgResultParserTests
{
    [Fact]
    public void Parse_SplitsByNewLine_AndPairsDescription()
    {
        // 与调试器中真实 DLL 输出形态一致
        const string sRes = "浮3\n细3\n迟1\n弦3\n紧1\n虚1\n";
        const string mai =
            "浮脉。脉搏显现部位浅表，轻触脉诊部位即可感觉到脉跳。\n" +
            "细脉。脉细如线，应指明显。\n" +
            "迟脉。一息不足四至。\n" +
            "弦脉。端直以长，如按琴弦。\n" +
            "紧脉。脉来绷急，状如牵绳转索。\n" +
            "虚脉。举之无力，按之空豁。\n";

        var rules = PpgResultParser.Parse(sRes, mai);

        Assert.Equal(6, rules.Count);
        Assert.Equal("浮", rules[0].Name);
        Assert.Equal(3, rules[0].Grade);
        Assert.Equal("浮3", rules[0].Code);
        Assert.StartsWith("浮脉", rules[0].Description);
        Assert.Equal("虚", rules[5].Name);
        Assert.Equal(1, rules[5].Grade);

        var json = PpgResultParser.ToRuleJson(rules);
        Assert.Contains("\"name\": \"浮\"", json);
        Assert.Contains("\"grade\": 3", json);
    }
}
