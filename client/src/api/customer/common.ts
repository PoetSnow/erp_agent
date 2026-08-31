import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";

const apiPrefix = "customer";

export interface OptionItem {
  value: number;
  label: string;
}

export interface PagedApi<T> {
  getPage(params: PageQuery): Promise<PageResult<T>>;
}

export function createCustomerApi<T extends { id?: number; code?: string; name?: string }>(
  controller: string
): PagedApi<T> & {
  getFormData(id: number): Promise<T>;
  add(data: T): Promise<unknown>;
  update(id: number, data: T): Promise<unknown>;
  deleteByIds(ids: number[]): Promise<unknown>;
} {
  const baseUrl = `${apiPrefix}/${controller}`;

  return {
    getPage(params: PageQuery) {
      return request<any, PageResult<T>>({
        url: baseUrl,
        method: "get",
        params,
      });
    },
    getFormData(id: number) {
      return request<any, T>({
        url: `${baseUrl}/${id}`,
        method: "get",
      });
    },
    add(data: T) {
      return request({
        url: baseUrl,
        method: "post",
        data,
      });
    },
    update(id: number, data: T) {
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
}

/** 下拉选项：code - name（分页兜底） */
export async function loadOptions(api: PagedApi<{ id?: number; code?: string; name?: string }>) {
  const data = await api.getPage({ pageIndex: 1, pageSize: 500 });
  return data.list
    .filter((item) => item.id)
    .map((item) => ({
      value: item.id!,
      label: item.code && item.name ? `${item.code} - ${item.name}` : item.name || item.code || String(item.id),
    }));
}

/** 客户下拉（专用 options 接口） */
export async function loadCustomerOptions(keywords?: string) {
  const list = await request<any, { id: number; code: string; name: string }[]>({
    url: `${apiPrefix}/Customers/options`,
    method: "get",
    params: keywords ? { keywords } : undefined,
  });
  return list.map((item) => ({
    value: item.id,
    label: item.code && item.name ? `${item.code} - ${item.name}` : item.name || item.code || String(item.id),
  }));
}
