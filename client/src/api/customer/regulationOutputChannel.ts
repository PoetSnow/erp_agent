import request from "@/utils/request";
import type {
  PageResult,
  RegulationOutputChannelDto,
  RegulationOutputChannelSearchQuery,
} from "./types";

const baseUrl = "customer/RegulationOutputChannels";

const RegulationOutputChannelAPI = {
  getPage(params: RegulationOutputChannelSearchQuery) {
    return request<any, PageResult<RegulationOutputChannelDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getFormData(id: number | string) {
    return request<any, RegulationOutputChannelDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  /** 客户专属配置优先，否则平台默认 */
  getResolvedForCustomer(customerId?: number | null) {
    return request<any, RegulationOutputChannelDto[]>({
      url: `${baseUrl}/resolved`,
      method: "get",
      params: customerId ? { customerId } : undefined,
    });
  },
  add(data: RegulationOutputChannelDto) {
    return request({
      url: baseUrl,
      method: "post",
      data,
    });
  },
  update(id: number | string, data: RegulationOutputChannelDto) {
    return request({
      url: `${baseUrl}/${id}`,
      method: "put",
      data,
    });
  },
  deleteByIds(ids: Array<number | string>) {
    return request({
      url: baseUrl,
      method: "delete",
      data: ids,
    });
  },
};

export default RegulationOutputChannelAPI;
export type { RegulationOutputChannelDto };
