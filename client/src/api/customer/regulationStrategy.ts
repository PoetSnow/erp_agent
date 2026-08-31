import request from "@/utils/request";
import type {
  PageResult,
  RegulationStrategyBundleDto,
  RegulationStrategyBundleSaveDto,
  RegulationStrategyDto,
  RegulationStrategySearchQuery,
} from "./types";

const baseUrl = "customer/RegulationStrategies";

function parseCreatedId(res: unknown): number {
  if (typeof res === "number" && Number.isFinite(res)) {
    return res;
  }
  if (res && typeof res === "object" && "id" in res) {
    const id = Number((res as { id: unknown }).id);
    if (Number.isFinite(id) && id > 0) {
      return id;
    }
  }
  throw new Error("创建推荐方案失败：未返回有效 id");
}

const RegulationStrategyAPI = {
  getPage(params: RegulationStrategySearchQuery) {
    return request<any, PageResult<RegulationStrategyDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getFormData(id: number) {
    return request<any, RegulationStrategyDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  getBundle(id: number) {
    return request<any, RegulationStrategyBundleDto>({
      url: `${baseUrl}/${id}/bundle`,
      method: "get",
    });
  },
  saveBundle(id: number, data: RegulationStrategyBundleSaveDto) {
    return request({
      url: `${baseUrl}/${id}/bundle`,
      method: "put",
      data,
    });
  },
  publish(id: number) {
    return request({
      url: `${baseUrl}/${id}/publish`,
      method: "post",
    });
  },
  add(data: RegulationStrategyDto) {
    return request<any, unknown>({
      url: baseUrl,
      method: "post",
      data,
    }).then(parseCreatedId);
  },
  update(id: number, data: RegulationStrategyDto) {
    return request({
      url: `${baseUrl}/${id}`,
      method: "put",
      data,
    });
  },
  deleteByIds(ids: number[]) {
    return request({
      url: baseUrl,
      method: "delete",
      data: ids,
    });
  },
};

export default RegulationStrategyAPI;
