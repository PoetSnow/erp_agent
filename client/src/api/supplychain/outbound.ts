import request from "@/utils/request";

import type { PageQuery, PageResult } from "@/api/masterdata/types";

import type { SalesOrderDeliveryMode } from "@/api/sales/orders";

export enum StockOutboundStatus {
  Draft = 1,
  Posted = 2,
  Voided = 3,
}

export const StockOutboundStatusOptions = [
  { value: StockOutboundStatus.Draft, label: "草稿" },
  { value: StockOutboundStatus.Posted, label: "已过账" },
  { value: StockOutboundStatus.Voided, label: "已作废" },
];

export interface SalesOutboundLineForm {
  salesOrderLineId: number;
  productId: number;
  qty: number;
  uomId: number;
  productSerialNos?: string[];
  remark?: string;
}

export interface SalesOutboundForm {
  salesOrderId: number;
  warehouseId: number;
  outboundDate?: string | null;
  remark?: string;
  lines: SalesOutboundLineForm[];
}

export interface StockOutboundLineDto {
  id?: number;
  lineNo?: number;
  salesOrderLineId?: number;
  salesOrderKitId?: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
  kitQty?: number;
  productId: number;
  productCode?: string;
  productName?: string;
  qty: number;
  uomId: number;
  uomSymbol?: string;
  isSerialManaged?: boolean;
  productSerialNos?: string[];
  remark?: string;
}

export interface StockOutboundDto {
  id?: number;
  outboundNo?: string;
  outboundType?: number;
  status?: StockOutboundStatus;
  warehouseId: number;
  salesOrderId?: number;
  customerId?: number;
  salesOrderNo?: string;
  channelType?: number;
  channelSource?: string;
  externalOrderNo?: string;
  deliveryMode?: SalesOrderDeliveryMode;
  consigneeName?: string;
  consigneeMobile?: string;
  consigneeRegionCode?: string;
  consigneeAddress?: string;
  outboundDate?: string;
  postedTime?: string | null;
  remark?: string;
  lines?: StockOutboundLineDto[];
}

export interface StockOutboundSearch extends PageQuery {
  status?: StockOutboundStatus;
  salesOrderId?: number;
}

export interface StockOutboundFulfillmentLineDto {
  salesOrderLineId: number;
  salesOrderKitId?: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
  kitQty?: number;
  productId: number;
  productCode?: string;
  productName?: string;
  qty: number;
  shippedQty?: number;
  uomId: number;
  uomSymbol?: string;
  isSerialManaged?: boolean;
}

export interface StockOutboundFulfillmentDto {
  salesOrderId: number;
  salesOrderNo?: string;
  deliveryMode?: SalesOrderDeliveryMode;
  consigneeName?: string;
  consigneeMobile?: string;
  consigneeAddress?: string;
  lines: StockOutboundFulfillmentLineDto[];
}

const BASE = "supply-chain/StockOutbounds";

export const StockOutboundAPI = {
  getPage(params: StockOutboundSearch) {
    return request<any, PageResult<StockOutboundDto>>({ url: BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, StockOutboundDto>({ url: `${BASE}/${id}`, method: "get" });
  },
  getFulfillment(salesOrderId: number) {
    return request<any, StockOutboundFulfillmentDto>({
      url: `${BASE}/fulfillment/${salesOrderId}`,
      method: "get",
    });
  },
  createSales(data: SalesOutboundForm) {
    return request({ url: `${BASE}/sales`, method: "post", data });
  },
  post(id: number) {
    return request({ url: `${BASE}/${id}/post`, method: "post" });
  },
  void(id: number) {
    return request({ url: `${BASE}/${id}/void`, method: "post" });
  },
};
