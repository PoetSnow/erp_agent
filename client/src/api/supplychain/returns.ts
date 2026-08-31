import request from "@/utils/request";
import type { PageQuery, PageResult } from "@/api/masterdata/types";

export enum ReturnDocStatus {
  Draft = 1,
  Posted = 2,
}

export const ReturnDocStatusOptions = [
  { value: ReturnDocStatus.Draft, label: "草稿" },
  { value: ReturnDocStatus.Posted, label: "已过账" },
];

export interface PurchaseReturnLineForm {
  purchaseOrderLineId: number;
  qty: number;
  serialNos?: string[];
  remark?: string;
}

export interface PurchaseReturnForm {
  purchaseOrderId: number;
  warehouseId: number;
  returnDate?: string | null;
  remark?: string;
  lines: PurchaseReturnLineForm[];
}

export interface PurchaseReturnLineDto {
  id?: number;
  lineNo?: number;
  purchaseOrderLineId: number;
  materialId?: number | null;
  productId?: number | null;
  qty: number;
  uomId: number;
  remark?: string;
}

export interface PurchaseReturnDto {
  id?: number;
  returnNo?: string;
  purchaseOrderId: number;
  supplierId?: number;
  warehouseId: number;
  status?: ReturnDocStatus;
  returnDate?: string;
  postedTime?: string | null;
  remark?: string;
  lines?: PurchaseReturnLineDto[];
}

export interface PurchaseReturnSearch extends PageQuery {
  status?: ReturnDocStatus;
  purchaseOrderId?: number;
}

const PR_BASE = "supply-chain/PurchaseReturns";

export const PurchaseReturnAPI = {
  getPage(params: PurchaseReturnSearch) {
    return request<any, PageResult<PurchaseReturnDto>>({ url: PR_BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, PurchaseReturnDto>({ url: `${PR_BASE}/${id}`, method: "get" });
  },
  create(data: PurchaseReturnForm) {
    return request({ url: PR_BASE, method: "post", data });
  },
  post(id: number) {
    return request({ url: `${PR_BASE}/${id}/post`, method: "post" });
  },
};

/** @deprecated 请使用 @/api/manufacturing/materialReturn */
export {
  default as MaterialReturnAPI,
  MaterialReturnStatus,
  MaterialReturnStatusOptions,
  type MaterialReturnDto,
  type MaterialReturnForm,
  type MaterialReturnLineDto,
  type MaterialReturnLineForm,
  type MaterialReturnSearch,
} from "@/api/manufacturing/materialReturn";
