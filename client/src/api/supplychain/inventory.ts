import request from "@/utils/request";
import type { PageQuery, PageResult } from "@/api/masterdata/types";

export enum InventorySerialStatus {
  InStock = 1,
  Issued = 2,
  Assembled = 3,
  Returned = 4,
  Sold = 5,
  ReturnedToSupplier = 6,
}

export const InventorySerialStatusOptions = [
  { value: InventorySerialStatus.InStock, label: "在库" },
  { value: InventorySerialStatus.Issued, label: "已领料" },
  { value: InventorySerialStatus.Assembled, label: "已组装" },
  { value: InventorySerialStatus.Returned, label: "已退料" },
  { value: InventorySerialStatus.Sold, label: "已售出" },
  { value: InventorySerialStatus.ReturnedToSupplier, label: "已退供应商" },
];

export interface InventoryBalanceDto {
  id?: number;
  warehouseId: number;
  materialId?: number | null;
  productId?: number | null;
  qtyOnHand: number;
  qtyReserved: number;
}

export interface InventoryBalanceSearch extends PageQuery {
  warehouseId?: number;
  materialId?: number;
  productId?: number;
}

export interface InventorySerialDto {
  id?: number;
  materialId?: number | null;
  productId?: number | null;
  serialNo: string;
  warehouseId: number;
  status: InventorySerialStatus;
  stockInboundId?: number | null;
  workOrderId?: number | null;
  productUnitId?: number | null;
  remark?: string;
}

export interface InventorySerialSearch extends PageQuery {
  warehouseId?: number;
  materialId?: number;
  productId?: number;
  status?: InventorySerialStatus;
}

const BALANCE_BASE = "supply-chain/InventoryBalances";
const SERIAL_BASE = "supply-chain/InventorySerials";

export const InventoryBalanceAPI = {
  getPage(params: InventoryBalanceSearch) {
    return request<any, PageResult<InventoryBalanceDto>>({ url: BALANCE_BASE, method: "get", params });
  },
};

export const InventorySerialAPI = {
  getPage(params: InventorySerialSearch) {
    return request<any, PageResult<InventorySerialDto>>({ url: SERIAL_BASE, method: "get", params });
  },
};

export function getSerialStatusLabel(status?: InventorySerialStatus) {
  return InventorySerialStatusOptions.find((x) => x.value === status)?.label ?? String(status ?? "");
}
