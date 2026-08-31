using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Services;

internal static class RegulationEntitlementSpecHelper
{
    public static RegulationEntitlementSpecDto Merge(IEnumerable<RegulationEntitlementSpecDto> specs)
    {
        var list = specs.ToList();
        if (list.Count == 0)
        {
            return new RegulationEntitlementSpecDto();
        }

        var modes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var spec in list)
        {
            foreach (var mode in spec.AllowedPickModes ?? [])
            {
                if (!string.IsNullOrWhiteSpace(mode))
                {
                    modes.Add(mode.Trim());
                }
            }
        }

        return new RegulationEntitlementSpecDto
        {
            MaxPoolSizePerCell = list.Max(x => x.MaxPoolSizePerCell),
            MaxPickCount = list.Max(x => x.MaxPickCount),
            AllowedPickModes = modes.Count > 0 ? modes.OrderBy(x => x).ToList() : ["random"],
            AllowWeight = list.Any(x => x.AllowWeight),
            AllowCustomPool = list.Any(x => x.AllowCustomPool),
        };
    }

    public static RegulationEntitlementSpecDto MergeFromJson(IEnumerable<string> jsonList) =>
        Merge(jsonList.Select(RegulationJsonSerializer.DeserializeEntitlementSpec));
}
