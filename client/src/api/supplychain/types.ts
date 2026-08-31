import request from "@/utils/request";
import type { PageQuery, PageResult } from "@/api/masterdata/types";

export enum PurchaseOrderStatus {
  Draft = 1,
  Confirmed = 2,
  PartialReceived = 3,
  Completed = 4,
  Cancelled = 5,
}

export const PurchaseOrderStatusOptions = [
  { value: PurchaseOrderStatus.Draft, label: "草稿" },
  { value: PurchaseOrderStatus.Confirmed, label: "已确认" },
  { value: PurchaseOrderStatus.PartialReceived, label: "部分到货" },
  { value: PurchaseOrderStatus.Completed, label: "已完成" },
  { value: PurchaseOrderStatus.Cancelled, label: "已取消" },
];

export enum PurchaseOrderLineType {
  Material = 1,
  Product = 2,
}

export enum PurchaseCategory {
  Material = 1,
  Product = 2,
}

export const PurchaseCategoryOptions = [
  { value: PurchaseCategory.Material, label: "物料采购" },
  { value: PurchaseCategory.Product, label: "成品采购" },
];

export enum StockInboundType {
  Purchase = 1,
  Production = 2,
}

export const StockInboundTypeOptions = [
  { value: StockInboundType.Purchase, label: "采购入库" },
  { value: StockInboundType.Production, label: "生产入库" },
];

export enum StockInboundStatus {
  Draft = 1,
  Posted = 2,
  Cancelled = 3,
}

export const StockInboundStatusOptions = [
  { value: StockInboundStatus.Draft, label: "草稿" },
  { value: StockInboundStatus.Posted, label: "已过账" },
  { value: StockInboundStatus.Cancelled, label: "已取消" },
];

export interface PurchaseOrderLineDto {
  id?: number;
  lineNo?: number;
  lineType: PurchaseOrderLineType;
  materialId?: number | null;
  productId?: number | null;
  qty: number;
  receivedQty?: number;
  uomId: number;
  unitPrice?: number | null;
  remark?: string;
}

export interface PurchaseOrderDto {
  id?: number;
  orderNo?: string;
  supplierId: number;
  purchaseCategory?: number;
  orderDate?: string;
  expectedDate?: string | null;
  status?: PurchaseOrderStatus;
  totalAmount?: number | null;
  remark?: string;
  lines?: PurchaseOrderLineDto[];
}

export interface PurchaseOrderSearch extends PageQuery {
  status?: PurchaseOrderStatus;
  supplierId?: number;
}

export interface PurchaseOrderLineForm {
  lineType: PurchaseOrderLineType;
  idempotencyKey?: string;
  materialId?: number;
  productId?: number;
  qty: number;
  uomId: number;
  unitPrice?: number | null;
  remark?: string;
}

export interface MaterialPurchaseOrderForm {
  idempotencyKey: string;
  supplierId: number;
  expectedDate?: string | null;
  remark?: string;
  lines: {
    idempotencyKey?: string;
    materialId: number;
    qty: number;
    uomId: number;
    unitPrice?: number | null;
    remark?: string;
  }[];
}

export interface ProductPurchaseOrderForm {
  idempotencyKey: string;
  supplierId: number;
  expectedDate?: string | null;
  remark?: string;
  lines: {
    idempotencyKey?: string;
    productId: number;
    qty: number;
    uomId: number;
    unitPrice?: number | null;
    remark?: string;
  }[];
}

export interface PurchaseInboundLineForm {
  purchaseOrderLineId: number;
  qty: number;
  serialNos?: string[];
  remark?: string;
}

export interface PurchaseInboundForm {
  purchaseOrderId: number;
  warehouseId: number;
  inboundDate?: string | null;
  remark?: string;
  lines: PurchaseInboundLineForm[];
}

export interface StockInboundLineDto {
  id?: number;
  lineNo?: number;
  lineType?: PurchaseOrderLineType;
  materialId?: number | null;
  productId?: number | null;
  qty: number;
  uomId: number;
  sourcePurchaseOrderLineId?: number;
  remark?: string;
  serialNos?: string[];
}

export interface StockInboundDto {
  id?: number;
  inboundNo?: string;
  inboundType?: number;
  status?: StockInboundStatus;
  warehouseId: number;
  supplierId?: number;
  purchaseOrderId?: number;
  workOrderId?: number;
  inboundDate?: string;
  postedTime?: string | null;
  remark?: string;
  lines?: StockInboundLineDto[];
}

export interface StockInboundSearch extends PageQuery {
  status?: StockInboundStatus;
  purchaseOrderId?: number;
  warehouseId?: number;
  inboundType?: StockInboundType;
  workOrderId?: number;
}

const PO_BASE = "supply-chain/PurchaseOrders";
const INBOUND_BASE = "supply-chain/StockInbounds";

const PurchaseOrderAPI = {
  getPage(params: PurchaseOrderSearch) {
    return request<any, PageResult<PurchaseOrderDto>>({ url: PO_BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, PurchaseOrderDto>({ url: `${PO_BASE}/${id}`, method: "get" });
  },
  createMaterial(data: MaterialPurchaseOrderForm) {
    return request({ url: `${PO_BASE}/materials`, method: "post", data });
  },
  createProduct(data: ProductPurchaseOrderForm) {
    return request({ url: `${PO_BASE}/products`, method: "post", data });
  },
  confirm(id: number) {
    return request({ url: `${PO_BASE}/${id}/confirm`, method: "post" });
  },
  cancel(id: number) {
    return request({ url: `${PO_BASE}/${id}/cancel`, method: "post" });
  },
  addLine(orderId: number, data: PurchaseOrderLineForm) {
    return request({ url: `${PO_BASE}/${orderId}/lines`, method: "post", data });
  },
  removeLine(orderId: number, lineId: number) {
    return request({ url: `${PO_BASE}/${orderId}/lines/${lineId}`, method: "delete" });
  },
};

const StockInboundAPI = {
  getPage(params: StockInboundSearch) {
    return request<any, PageResult<StockInboundDto>>({ url: INBOUND_BASE, method: "get", params });
  },
  getById(id: number) {
    return request<any, StockInboundDto>({ url: `${INBOUND_BASE}/${id}`, method: "get" });
  },
  createPurchase(data: PurchaseInboundForm) {
    return request({ url: `${INBOUND_BASE}/purchase`, method: "post", data });
  },
  post(id: number) {
    return request({ url: `${INBOUND_BASE}/${id}/post`, method: "post" });
  },
  postProduction(id: number, productSerialNos: string[]) {
    return request({
      url: `${INBOUND_BASE}/${id}/post-production`,
      method: "post",
      data: { productSerialNos },
    });
  },
};

export { PurchaseOrderAPI, StockInboundAPI };

export function newIdempotencyKey() {
  return crypto.randomUUID().replace(/-/g, "");
}

export function getStatusLabel(
  options: { value: number; label: string }[],
  value?: number
) {
  return options.find((item) => item.value === value)?.label ?? "-";
}
