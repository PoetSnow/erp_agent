import request from "@/utils/request";
import type {
  PageResult,
  RegulationEntitlementEffectiveDto,
  RegulationEntitlementGrantDto,
  RegulationEntitlementGrantSearchQuery,
} from "./types";

const baseUrl = "customer/RegulationEntitlementGrants";

const RegulationEntitlementGrantAPI = {
  getPage(params: RegulationEntitlementGrantSearchQuery) {
    return request<any, PageResult<RegulationEntitlementGrantDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getEffective(customerId: number | string) {
    return request<any, RegulationEntitlementEffectiveDto>({
      url: `${baseUrl}/effective/${customerId}`,
      method: "get",
    });
  },
  getPlatformEffective() {
    return request<any, RegulationEntitlementEffectiveDto>({
      url: `${baseUrl}/effective/platform`,
      method: "get",
    });
  },
  revoke(id: number | string, remark?: string) {
    return request({
      url: `${baseUrl}/${id}/revoke`,
      method: "post",
      data: { remark: remark ?? "" },
    });
  },
};

export default RegulationEntitlementGrantAPI;
