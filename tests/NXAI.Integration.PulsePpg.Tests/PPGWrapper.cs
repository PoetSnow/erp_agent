using System.Runtime.InteropServices;
using System.Text;

namespace NXAI.Integration.PulsePpg.Tests;

/// <summary>
/// 对应 Java：com.example.ppg.PPGWrapper
/// </summary>
public sealed class PPGWrapper
{
    private const string Dll = "libppg";

    static PPGWrapper()
    {
        // 对应 System.loadLibrary("ppg")：从输出目录加载 libppg.dll
        var dir = AppContext.BaseDirectory;
        NativeLibrary.Load(Path.Combine(dir, "libppg.dll"));
    }

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe int PPGMaiXiangJianCe(
        double* inputs, int row_len, int col_len, OutputInfo* output);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe void PPGRelease(OutputInfo* output);

    /// <summary>
    /// 对应 Java：PPGMaiXiangJianCe(inputArray, rowLen, colLen, outputData)
    /// </summary>
    public unsafe int PPGMaiXiangJianCe(double[] inputs, int rowLen, int colLen, out OutputInfoView output)
    {
        var native = new OutputInfo();
        int ret;
        fixed (double* p = inputs)
        {
            ret = PPGMaiXiangJianCe(p, rowLen, colLen, &native);
        }

        output = OutputInfoView.FromNative(&native);
        PPGRelease(&native);
        return ret;
    }

    /// <summary>矩阵 number[][] → 组装后调用算法。</summary>
    public int Analyze(double[][] matrix, out OutputInfoView output)
    {
        var input = PpgInputAssembler.FromMatrix(matrix);
        return PPGMaiXiangJianCe(input.Samples, input.RowLen, input.ColLen, out output);
    }

    /// <summary>前端 pulsePayload JSON 文本 → 组装 → 调用算法。</summary>
    public int AnalyzeJson(string pulsePayloadJson, out OutputInfoView output)
    {
        var input = PpgInputAssembler.FromJson(pulsePayloadJson);
        return PPGMaiXiangJianCe(input.Samples, input.RowLen, input.ColLen, out output);
    }
}

/// <summary>对应 Java：com.example.ppg.OutputInfo（托管可读结果）。</summary>
public sealed class OutputInfoView
{
    public double S_1 { get; init; }
    public double S_2 { get; init; }
    public double[] H_1 { get; init; } = new double[5];
    public double[] H_2 { get; init; } = new double[5];
    public double[] t_1 { get; init; } = new double[5];
    public double[] t_2 { get; init; } = new double[5];
    public double T_1 { get; init; }
    public double T_2 { get; init; }
    public double[] xielv_1 { get; init; } = new double[6];
    public double[] jiajiao_1 { get; init; } = new double[5];
    public double[] xielv_2 { get; init; } = new double[6];
    public double[] jiajiao_2 { get; init; } = new double[5];
    public double[] xiangdui_1 { get; init; } = new double[3];
    public double[] xiangdui_2 { get; init; } = new double[3];
    public int[] data_len { get; init; } = new int[6];
    public string? maixiang_res { get; init; }
    public string? s_res { get; init; }

    internal static unsafe OutputInfoView FromNative(OutputInfo* o) => new()
    {
        S_1 = o->S_1,
        S_2 = o->S_2,
        H_1 = Copy(o->H_1, 5),
        H_2 = Copy(o->H_2, 5),
        t_1 = Copy(o->t_1, 5),
        t_2 = Copy(o->t_2, 5),
        T_1 = o->T_1,
        T_2 = o->T_2,
        xielv_1 = Copy(o->xielv_1, 6),
        jiajiao_1 = Copy(o->jiajiao_1, 5),
        xielv_2 = Copy(o->xielv_2, 6),
        jiajiao_2 = Copy(o->jiajiao_2, 5),
        xiangdui_1 = Copy(o->xiangdui_1, 3),
        xiangdui_2 = Copy(o->xiangdui_2, 3),
        data_len = CopyInt(o->data_len, 6),
        s_res = ReadString(o->s_res),
        maixiang_res = ReadString(o->maixiang_res),
    };

    private static unsafe double[] Copy(double* p, int n)
    {
        var a = new double[n];
        for (var i = 0; i < n; i++) a[i] = p[i];
        return a;
    }

    private static unsafe int[] CopyInt(int* p, int n)
    {
        var a = new int[n];
        for (var i = 0; i < n; i++) a[i] = p[i];
        return a;
    }

    private static unsafe string? ReadString(byte* p)
    {
        if (p == null) return null;
        var len = 0;
        while (p[len] != 0 && len < 1_000_000) len++;
        if (len == 0) return "";
        var bytes = new byte[len];
        Marshal.Copy((IntPtr)p, bytes, 0, len);
        try
        {
            var s = Encoding.UTF8.GetString(bytes);
            if (!s.Contains('\uFFFD')) return s;
        }
        catch { /* ignore */ }
        return Encoding.GetEncoding(936).GetString(bytes);
    }
}

/// <summary>与 libppg.h OutputInfo 内存布局一致。</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct OutputInfo
{
    public double S_1;
    public double S_2;
    public fixed double H_1[5];
    public fixed double H_2[5];
    public fixed double t_1[5];
    public fixed double t_2[5];
    public double T_1;
    public double T_2;
    public fixed double xielv_1[6];
    public fixed double jiajiao_1[5];
    public fixed double xielv_2[6];
    public fixed double jiajiao_2[5];
    public fixed double xiangdui_1[3];
    public fixed double xiangdui_2[3];
    public double* datal0;
    public double* datal2;
    public double* datal3;
    public double* datal4;
    public double* datal5;
    public double* data;
    public fixed int data_len[6];
    public byte* maixiang_res;
    public byte* s_res;
}
