using System.Text.Json;
using Xunit;
using Xunit.Abstractions;

namespace NXAI.Integration.PulsePpg.Tests;

/// <summary>
/// JSON → 组装 DLL 入参 → PPGMaiXiangJianCe → s_res / maixiang_res。
/// </summary>
public sealed class PpgDllSmokeTests(ITestOutputHelper output)
{
    [Fact]
    public void Analyze_PulseDiagnosisJson_ReturnsMaiXiang()
    {
        var jsonPath = Path.Combine(AppContext.BaseDirectory, "pulse_diagnosis.json");
        Assert.True(File.Exists(jsonPath), $"找不到 {jsonPath}");

        var json = File.ReadAllText(jsonPath);
        var input = PpgInputAssembler.FromJson(json);
        output.WriteLine($"assembled row={input.RowLen} col={input.ColLen} samples={input.Samples.Length}");

        var wrapper = new PPGWrapper();
        var ret = wrapper.PPGMaiXiangJianCe(input.Samples, input.RowLen, input.ColLen, out var info);

        output.WriteLine($"ret={ret}");
        output.WriteLine($"S_1={info.S_1}");
        output.WriteLine($"T_1={info.T_1}");
        output.WriteLine($"s_res:\n{info.s_res}");
        var mx = info.maixiang_res;
        output.WriteLine($"maixiang_res (head):\n{(mx is { Length: > 500 } ? mx[..500] + "..." : mx)}");

        Assert.Equal(0, ret);
        Assert.False(string.IsNullOrWhiteSpace(info.s_res));
        Assert.False(string.IsNullOrWhiteSpace(info.maixiang_res));

        // s_res / maixiang_res 按 \n 分割 → 脉象规则数据
        var rules = PpgResultParser.Parse(info.s_res, info.maixiang_res);
        output.WriteLine("--- pulse rules (json) ---");
        output.WriteLine(PpgResultParser.ToRuleJson(rules));
        output.WriteLine("--- pulse rules (tsv: name\\tgrade\\tdesc) ---");
        output.WriteLine(PpgResultParser.ToRuleTsv(rules));

        Assert.NotEmpty(rules);
        Assert.All(rules, r => Assert.False(string.IsNullOrWhiteSpace(r.Name)));
    }

    [Fact]
    public void Analyze_OfficialDat_StillWorks()
    {
        var datPath = FindOfficialDat();
        Assert.True(File.Exists(datPath), datPath);

        var (flat, rowLen, colLen) = ReadDatMatrix(datPath);
        // 官方 dat 转成 JSON 再走同一套组装，证明「JSON 组装路径」可用
        var matrix = new double[rowLen][];
        for (var r = 0; r < rowLen; r++)
        {
            matrix[r] = flat.AsSpan(r * colLen, colLen).ToArray();
        }

        var input = PpgInputAssembler.FromMatrix(matrix);
        var ret = new PPGWrapper().PPGMaiXiangJianCe(input.Samples, input.RowLen, input.ColLen, out var info);
        output.WriteLine($"official-via-json ret={ret} s_res={info.s_res}");
        Assert.Equal(0, ret);
        Assert.False(string.IsNullOrWhiteSpace(info.s_res));
    }

    private static (double[] Flat, int RowLen, int ColLen) ReadDatMatrix(string path)
    {
        using var fs = File.OpenRead(path);
        using var br = new BinaryReader(fs);
        var rowLen = br.ReadInt32();
        var colLen = br.ReadInt32();
        var flat = new double[checked(rowLen * colLen)];
        for (var i = 0; i < flat.Length; i++)
        {
            flat[i] = br.ReadDouble();
        }

        return (flat, rowLen, colLen);
    }

    private static string FindOfficialDat()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "1.dat"),
            @"E:\VS2022Work\互联网医院\ppg-library\ppg-library\MATLAB\maixiangdata\binary\1.dat",
        };
        return candidates.FirstOrDefault(File.Exists) ?? candidates[0];
    }
}
