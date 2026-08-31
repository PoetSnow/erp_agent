import request from "@/utils/request";
import type {
  LlmCustomerBindingCreationDto,
  LlmCustomerBindingDto,
  LlmCustomerBindingSearchQuery,
  LlmEffectiveDto,
  LlmPlatformConfigDto,
  LlmProfileDto,
  LlmProfileSearchQuery,
  PageResult,
} from "./types";

const baseUrl = "customer/LlmProfiles";

const LlmProfileAPI = {
  getPage(params: LlmProfileSearchQuery) {
    return request<any, PageResult<LlmProfileDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  listEnabled() {
    return request<any, LlmProfileDto[]>({
      url: `${baseUrl}/enabled`,
      method: "get",
    });
  },
  getFormData(id: number | string) {
    return request<any, LlmProfileDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  add(data: LlmProfileDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number | string, data: LlmProfileDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: Array<number | string>) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
  getPlatformConfig() {
    return request<any, LlmPlatformConfigDto>({
      url: `${baseUrl}/platform-config`,
      method: "get",
    });
  },
  setPlatformConfig(defaultProfileId: number | string) {
    return request({
      url: `${baseUrl}/platform-config`,
      method: "put",
      data: { defaultProfileId },
    });
  },
  getBindings(params: LlmCustomerBindingSearchQuery) {
    return request<any, PageResult<LlmCustomerBindingDto>>({
      url: `${baseUrl}/bindings`,
      method: "get",
      params,
    });
  },
  bindCustomer(data: LlmCustomerBindingCreationDto) {
    return request({ url: `${baseUrl}/bindings`, method: "post", data });
  },
  revokeBinding(id: number | string) {
    return request({ url: `${baseUrl}/bindings/${id}/revoke`, method: "post" });
  },
  getEffective(customerId?: number | string) {
    return request<any, LlmEffectiveDto>({
      url: `${baseUrl}/effective`,
      method: "get",
      params: customerId ? { customerId } : undefined,
    });
  },
};

export default LlmProfileAPI;
