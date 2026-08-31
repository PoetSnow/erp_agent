import request from "@/utils/request";
import { createProductApi } from "./common";
import { BomType, type BomDto, type BomLineDto, type PageQuery, type PageResult } from "./types";

const BOM_BASE = "product/Boms";
const baseApi = createProductApi<BomDto>("Boms");

function typePath(bomType: BomType) {
  return bomType === BomType.Manufacturing ? "manufacturing" : "sales-kit";
}

const BomAPI = {
  getPage(params: PageQuery) {
    return baseApi.getPage(params);
  },
  getFormData(id: number) {
    return baseApi.getFormData(id);
  },
  update(id: number, data: Partial<BomDto>) {
    return baseApi.update(id, data);
  },
  deleteByIds(ids: number[]) {
    return baseApi.deleteByIds(ids);
  },
  getPageByType(bomType: BomType, params: PageQuery) {
    return request<any, PageResult<BomDto>>({
      url: `${BOM_BASE}/${typePath(bomType)}`,
      method: "get",
      params,
    });
  },
  addByType(bomType: BomType, data: Partial<BomDto>) {
    return request<any, { id?: number }>({
      url: `${BOM_BASE}/${typePath(bomType)}`,
      method: "post",
      data,
    });
  },
};

export default BomAPI;

/** 销售套装 BOM（销售订单选品用） */
export const SalesKitBomAPI = {
  getPage(params: PageQuery) {
    return BomAPI.getPageByType(BomType.SalesKit, params);
  },
  getById(id: number) {
    return BomAPI.getFormData(id);
  },
  getLines(bomId: number) {
    return request<any, PageResult<BomLineDto>>({
      url: "product/BomLines",
      method: "get",
      params: { pageIndex: 1, pageSize: 200, keywords: String(bomId) },
    });
  },
};

export async function loadSalesKitOptions() {
  const page = await SalesKitBomAPI.getPage({ pageIndex: 1, pageSize: 500 });
  return page.list
    .filter((b) => b.status !== false)
    .map((b) => ({
      value: b.id!,
      label: b.code ? `${b.code} - ${b.name}` : (b.name ?? String(b.id)),
    }));
}

export type { BomDto, BomLineDto };
