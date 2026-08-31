import request from "@/utils/request";
import type {
  PageResult,
  RegulationEntitlementPlatformConfigDto,
  RegulationEntitlementSkuDto,
  RegulationEntitlementSkuSearchQuery,
} from "./types";

const baseUrl = "customer/RegulationEntitlementSkus";

const RegulationEntitlementSkuAPI = {
  getPage(params: RegulationEntitlementSkuSearchQuery) {
    return request<any, PageResult<RegulationEntitlementSkuDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  listEnabled() {
    return request<any, RegulationEntitlementSkuDto[]>({
      url: `${baseUrl}/enabled`,
      method: "get",
    });
  },
  listEnabledForCustomer() {
    return request<any, RegulationEntitlementSkuDto[]>({
      url: `${baseUrl}/enabled/customer`,
      method: "get",
    });
  },
  listEnabledForPlatform() {
    return request<any, RegulationEntitlementSkuDto[]>({
      url: `${baseUrl}/enabled/platform`,
      method: "get",
    });
  },
  getPlatformConfig() {
    return request<any, RegulationEntitlementPlatformConfigDto>({
      url: `${baseUrl}/platform-config`,
      method: "get",
    });
  },
  setPlatformConfig(defaultSkuId: number | string) {
    return request({
      url: `${baseUrl}/platform-config`,
      method: "put",
      data: { defaultSkuId },
    });
  },
  getFormData(id: number | string) {
    return request<any, RegulationEntitlementSkuDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  add(data: RegulationEntitlementSkuDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number | string, data: RegulationEntitlementSkuDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: Array<number | string>) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
};

export default RegulationEntitlementSkuAPI;
