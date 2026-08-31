import request from "@/utils/request";
import type {
  LlmPromptCustomerBindingCreationDto,
  LlmPromptCustomerBindingDto,
  LlmPromptCustomerBindingSearchQuery,
  LlmPromptDto,
  LlmPromptEffectiveDto,
  LlmPromptPlatformDefaultDto,
  LlmPromptSearchQuery,
  PageResult,
} from "./types";

const baseUrl = "customer/LlmPrompts";

const LlmPromptAPI = {
  getPage(params: LlmPromptSearchQuery) {
    return request<any, PageResult<LlmPromptDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  listEnabled() {
    return request<any, LlmPromptDto[]>({
      url: `${baseUrl}/enabled`,
      method: "get",
    });
  },
  getFormData(id: number | string) {
    return request<any, LlmPromptDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  add(data: LlmPromptDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number | string, data: LlmPromptDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: Array<number | string>) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
  getPlatformDefault() {
    return request<any, LlmPromptPlatformDefaultDto>({
      url: `${baseUrl}/platform-default`,
      method: "get",
    });
  },
  setPlatformDefault(defaultPromptId: number | string) {
    return request({
      url: `${baseUrl}/platform-default`,
      method: "put",
      data: { defaultPromptId },
    });
  },
  getBindings(params: LlmPromptCustomerBindingSearchQuery) {
    return request<any, PageResult<LlmPromptCustomerBindingDto>>({
      url: `${baseUrl}/bindings`,
      method: "get",
      params,
    });
  },
  bindCustomer(data: LlmPromptCustomerBindingCreationDto) {
    return request({ url: `${baseUrl}/bindings`, method: "post", data });
  },
  revokeBinding(id: number | string) {
    return request({ url: `${baseUrl}/bindings/${id}/revoke`, method: "post" });
  },
  getEffective(customerId?: number | string) {
    return request<any, LlmPromptEffectiveDto>({
      url: `${baseUrl}/effective`,
      method: "get",
      params: customerId ? { customerId } : undefined,
    });
  },
};

export default LlmPromptAPI;
