namespace NXAI.Integration.Application.Vendors;

/// <summary>按厂商族解析面/舌 Handler（DI 注入全部实现）。</summary>
public sealed class FaceTongueVendorHandlerResolver(IEnumerable<IFaceTongueVendorHandler> handlers)
{
    private readonly IReadOnlyDictionary<string, IFaceTongueVendorHandler> _byFamily =
        handlers.ToDictionary(h => h.Family, StringComparer.OrdinalIgnoreCase);

    public bool TryResolve(string family, out IFaceTongueVendorHandler handler) =>
        _byFamily.TryGetValue(family, out handler!);

    public IReadOnlyCollection<string> RegisteredFamilies => _byFamily.Keys.ToArray();
}
