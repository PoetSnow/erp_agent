using System.Text.Json;

namespace NXAI.Integration.Application.Vendors.Ppg;

/// <summary>
/// 脉诊 DLL 入参组装：二维 number[][] → 浮点数组 + 行数 + 列数。
/// </summary>
public static class PpgInputAssembler
{
    public const int DefaultColumnCount = 14;

    public sealed record AssembledInput(double[] Samples, int RowLen, int ColLen);

    public static AssembledInput FromJson(string pulsePayloadJson, int expectedColLen = DefaultColumnCount)
    {
        if (string.IsNullOrWhiteSpace(pulsePayloadJson))
        {
            throw new ArgumentException("pulsePayload 不能为空", nameof(pulsePayloadJson));
        }

        using var doc = JsonDocument.Parse(pulsePayloadJson);
        return FromJsonElement(doc.RootElement, expectedColLen);
    }

    public static AssembledInput FromJsonElement(JsonElement root, int expectedColLen = DefaultColumnCount)
    {
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
        {
            throw new InvalidOperationException("脉诊 JSON 必须是非空二维数组 number[][]");
        }

        var first = root[0];
        if (first.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("脉诊 JSON 必须是二维数组：[[c0..c13],[...],...]");
        }

        var rowLen = root.GetArrayLength();
        var colLen = first.GetArrayLength();
        if (colLen != expectedColLen)
        {
            throw new InvalidOperationException($"列数应为 {expectedColLen}（12 通道设备），实际 {colLen}");
        }

        var samples = new double[checked(rowLen * colLen)];
        var i = 0;
        foreach (var row in root.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Array || row.GetArrayLength() != colLen)
            {
                throw new InvalidOperationException("每一包列数必须一致");
            }

            foreach (var cell in row.EnumerateArray())
            {
                samples[i++] = cell.GetDouble();
            }
        }

        return new AssembledInput(samples, rowLen, colLen);
    }

    public static AssembledInput FromMatrix(double[][] matrix, int expectedColLen = DefaultColumnCount)
    {
        if (matrix is null || matrix.Length == 0)
        {
            throw new ArgumentException("矩阵不能为空", nameof(matrix));
        }

        var json = JsonSerializer.Serialize(matrix);
        return FromJson(json, expectedColLen);
    }
}
