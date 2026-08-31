import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";

export function createMasterDataApi<TDto, TForm = TDto>(resource: string) {
  // 代理前缀已由 request baseURL（/api -> api/console）处理，此处只写资源路径
  const baseUrl = `master-data/${resource}`;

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
    deleteByIds(ids: number[]) {
      return request({
        url: `${baseUrl}/${ids.join(",")}`,
        method: "delete",
      });
    },
  };
}

/** 加载下拉选项（取前 500 条） */
export async function loadOptions<T extends { id?: number; name: string; code?: string }>(
  api: ReturnType<typeof createMasterDataApi<T>>
) {
  const page = await api.getPage({ pageIndex: 1, pageSize: 500 });
  return page.list.map((item) => ({
    value: item.id!,
    label: item.code ? `${item.code} - ${item.name}` : item.name,
  }));
}
