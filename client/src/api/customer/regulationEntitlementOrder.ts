import request from "@/utils/request";
import type {
  PageResult,
  RegulationEntitlementOrderDto,
  RegulationEntitlementOrderManualCreationDto,
  RegulationEntitlementOrderSearchQuery,
} from "./types";

const baseUrl = "customer/RegulationEntitlementOrders";

const RegulationEntitlementOrderAPI = {
  getPage(params: RegulationEntitlementOrderSearchQuery) {
    return request<any, PageResult<RegulationEntitlementOrderDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getDetail(id: number | string) {
    return request<any, RegulationEntitlementOrderDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  createManual(data: RegulationEntitlementOrderManualCreationDto) {
    return request({ url: `${baseUrl}/manual`, method: "post", data });
  },
};

export default RegulationEntitlementOrderAPI;
