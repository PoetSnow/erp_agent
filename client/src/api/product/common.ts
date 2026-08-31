import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";

export function createProductApi<TDto, TForm = TDto>(resource: string) {
  const baseUrl = `product/${resource}`;

  return {
    getPage(params: PageQuery) {
      return request<any, PageResult<TDto>>({
        url: baseUrl,
        method: "get",
        params,
      });
    },
    getFormData(id: number) {
      return request<any, TDto>({
        url: `${baseUrl}/${id}`,
        method: "get",
      });
    },
    add(data: TForm) {
      return request({
        url: baseUrl,
        method: "post",
        data,
      });
    },
    update(id: number, data: TForm) {
      return request({
        url: `${baseUrl}/${id}`,
        method: "put",
        data,
      });
    },
    /** Product/BOM 模块 DELETE 使用 body 传 id 数组 */
    deleteByIds(ids: number[]) {
      return request({
        url: baseUrl,
        method: "delete",
        data: ids,
      });
    },
  };
}

export async function loadOptions<T extends { id?: number; name: string; code?: string }>(
  api: ReturnType<typeof createProductApi<T>>
) {
  const page = await api.getPage({ pageIndex: 1, pageSize: 500 });
  return page.list.map((item) => ({
    value: item.id!,
    label: item.code ? `${item.code} - ${item.name}` : item.name,
  }));
}

export type { PageQuery, PageResult };
