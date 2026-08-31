import request from "@/utils/request";
import type { DiagnosisMatchDimensionItemDto, DimensionItemPageQuery, PageResult } from "./types";

const baseUrl = "customer/DiagnosisMatchDimensionItems";

const DiagnosisMatchDimensionItemAPI = {
  getPage(params: DimensionItemPageQuery) {
    return request<any, PageResult<DiagnosisMatchDimensionItemDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getFormData(id: number) {
    return request<any, DiagnosisMatchDimensionItemDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  add(data: DiagnosisMatchDimensionItemDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number, data: DiagnosisMatchDimensionItemDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: number[]) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
};

export default DiagnosisMatchDimensionItemAPI;
export type { DiagnosisMatchDimensionItemDto };
