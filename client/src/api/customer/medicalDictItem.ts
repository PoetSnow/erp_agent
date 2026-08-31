import request from "@/utils/request";
import type { MedicalDictItemDto, MedicalDictItemPageQuery, PageResult } from "./types";

const baseUrl = "customer/MedicalDictItems";

const MedicalDictItemAPI = {
  getPage(params: MedicalDictItemPageQuery) {
    return request<any, PageResult<MedicalDictItemDto>>({
      url: baseUrl,
      method: "get",
      params,
    });
  },
  getFormData(id: number) {
    return request<any, MedicalDictItemDto>({
      url: `${baseUrl}/${id}`,
      method: "get",
    });
  },
  add(data: MedicalDictItemDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number, data: MedicalDictItemDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: number[]) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
};

export default MedicalDictItemAPI;
export type { MedicalDictItemDto };
