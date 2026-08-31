import request from "@/utils/request";
import type { PageQuery, PageResult } from "@/api/masterdata/types";

export interface SalesOrderKitForm {
  id?: number;
  salesKitBomId?: number;
  kitQty: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
}

export interface SalesOrderLinePriceForm {
  id?: number;
  salesOrderKitId?: number;
  salesKitBomId?: number;
  bomLineId?: number;
  kitLabel?: string;
  productId?: number;
  productCode?: string;
  productName?: string;
  qty?: number;
  uomSymbol?: string;
  unitPrice: number;
  shippedQty?: number;
}

export enum SalesOrderDeliveryMode {
  Express = 1,
  NonExpress = 2,
}

export const SalesOrderDeliveryModeOptions = [
  { value: SalesOrderDeliveryMode.Express, label: "快递" },
  { value: SalesOrderDeliveryMode.NonExpress, label: "非快递/自提" },
];

export enum SalesOrderChannelType {
  Offline = 1,
  ECommerce = 2,
  MiniProgram = 3,
  Agent = 4,
}

export const SalesOrderChannelTypeOptions = [
  { value: SalesOrderChannelType.Offline, label: "线下" },
  { value: SalesOrderChannelType.ECommerce, label: "电商" },
  { value: SalesOrderChannelType.MiniProgram, label: "小程序" },
  { value: SalesOrderChannelType.Agent, label: "代理" },
];

export function isOfflineSalesChannel(channelType?: SalesOrderChannelType) {
  return channelType === SalesOrderChannelType.Offline;
}

export enum SalesOrderStatus {
  Draft = 1,
  Confirmed = 2,
  PartialShipped = 3,
  Completed = 4,
}

export const SalesOrderStatusOptions = [
  { value: SalesOrderStatus.Draft, label: "草稿" },
  { value: SalesOrderStatus.Confirmed, label: "已确认" },
  { value: SalesOrderStatus.PartialShipped, label: "部分出库" },
  { value: SalesOrderStatus.Completed, label: "已完成" },
];

export interface SalesOrderForm {
  idempotencyKey: string;
  customerId?: number | null;
  serviceRegionId?: number;
  orderDate?: string | null;
  channelType?: SalesOrderChannelType;
  channelSource?: string;
  externalOrderNo?: string;
  deliveryMode?: SalesOrderDeliveryMode;
  consigneeName?: string;
  consigneeMobile?: string;
  consigneeRegionCode?: string;
  consigneeAddress?: string;
  currency?: string;
  remark?: string;
  kits: SalesOrderKitForm[];
  linePrices: SalesOrderLinePriceForm[];
}

export interface SalesOrderUpdateForm {
  customerId?: number | null;
  serviceRegionId?: number;
  channelType?: SalesOrderChannelType;
  channelSource?: string;
  externalOrderNo?: string;
  deliveryMode?: SalesOrderDeliveryMode;
  consigneeName?: string;
  consigneeMobile?: string;
  consigneeRegionCode?: string;
  consigneeAddress?: string;
  currency?: string;
  remark?: string;
  kits: SalesOrderKitForm[];
  linePrices: SalesOrderLinePriceForm[];
}

export interface SalesOrderKitDto {
  id?: number;
  kitLineNo?: number;
  salesKitBomId: number;
  kitQty: number;
  salesKitBomCode?: string;
  salesKitBomName?: string;
  salesKitBomVersion?: string;
}

export interface SalesOrderLineDto {
  id?: number;
  salesOrderKitId?: number;
  bomLineId?: number;
  lineNo?: number;
  productId: number;
  productCode?: string;
  productName?: string;
  qty: number;
  uomId?: number;
  uomSymbol?: string;
  uomName?: string;
  unitPrice?: number;
  lineAmount?: number;
  shippedQty?: number;
  remark?: string;
}

export interface SalesOrderDto {
  id?: number;
  orderNo?: string;
  customerId?: number | null;
  serviceRegionId?: number;
  orderDate?: string;
  status?: SalesOrderStatus;
  channelType?: SalesOrderChannelType;
  channelSource?: string;
  externalOrderNo?: string;
  deliveryMode?: SalesOrderDeliveryMode;
  consigneeName?: string;
  consigneeMobile?: string;
  consigneeRegionCode?: string;
  consigneeAddress?: string;
  currency?: string;
  totalAmount?: number;
  remark?: string;
  kits?: SalesOrderKitDto[];
  lines?: SalesOrderLineDto[];
}

export interface SalesOrderSearch extends PageQuery {
  status?: SalesOrderStatus;
  customerId?: number;
}

export function newIdempotencyKey(): string {
  return crypto.randomUUID().replace(/-/g, "");
}

export function calcLineAmount(qty: number, unitPrice: number) {
  return Number((qty * unitPrice).toFixed(4));
}

const BASE = "sales/SalesOrders";

export const SalesOrderAPI = {
  getPage(params: SalesOrderSearch) {
    return request<any, PageResult<SalesOrderDto>>({ url: BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, SalesOrderDto>({ url: `${BASE}/${id}`, method: "get" });
  },
  create(data: SalesOrderForm) {
    return request({ url: BASE, method: "post", data });
  },
  update(id: number, data: SalesOrderUpdateForm) {
    return request({ url: `${BASE}/${id}`, method: "put", data });
  },
  confirm(id: number) {
    return request({ url: `${BASE}/${id}/confirm`, method: "post" });
  },
};
