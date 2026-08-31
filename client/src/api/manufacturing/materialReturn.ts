import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";

export enum MaterialReturnStatus {
  Draft = 1,
  Posted = 2,
}

export const MaterialReturnStatusOptions = [
  { value: MaterialReturnStatus.Draft, label: "草稿" },
  { value: MaterialReturnStatus.Posted, label: "已过账" },
];

export interface MaterialReturnLineForm {
  materialId: number;
  qty: number;
  serialNos?: string[];
  remark?: string;
}

export interface MaterialReturnForm {
  workOrderId: number;
  workOrderIssueId?: number | null;
  warehouseId: number;
  returnDate?: string | null;
  remark?: string;
  lines: MaterialReturnLineForm[];
}

export interface MaterialReturnLineDto {
  id?: number;
  lineNo?: number;
  materialId: number;
  qty: number;
  remark?: string;
}

export interface MaterialReturnDto {
  id?: number;
  returnNo?: string;
  workOrderId: number;
  workOrderIssueId?: number | null;
  warehouseId: number;
  status?: MaterialReturnStatus;
  returnDate?: string;
  postedTime?: string | null;
  remark?: string;
  lines?: MaterialReturnLineDto[];
}

export interface MaterialReturnSearch extends PageQuery {
  status?: MaterialReturnStatus;
  workOrderId?: number;
}

const BASE = "manufacturing/MaterialReturns";

const MaterialReturnAPI = {
  getPage(params: MaterialReturnSearch) {
    return request<any, PageResult<MaterialReturnDto>>({ url: BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, MaterialReturnDto>({ url: `${BASE}/${id}`, method: "get" });
  },
  create(data: MaterialReturnForm) {
    return request({ url: BASE, method: "post", data });
  },
  post(id: number) {
    return request({ url: `${BASE}/${id}/post`, method: "post" });
  },
};

export default MaterialReturnAPI;
