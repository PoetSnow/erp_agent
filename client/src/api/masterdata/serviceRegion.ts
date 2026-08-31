import { createMasterDataApi, loadOptions } from "./common";

export interface ServiceRegionDto {
  id?: number;
  code: string;
  name: string;
  apiBaseUrl: string;
  portalBaseUrl: string;
  appUiProfile: string;
  isDefault: boolean;
  status: boolean;
  remark: string;
}

const ServiceRegionAPI = createMasterDataApi<ServiceRegionDto>("ServiceRegions");

export default ServiceRegionAPI;

export async function loadServiceRegionOptions() {
  const page = await ServiceRegionAPI.getPage({ pageIndex: 1, pageSize: 500 });
  return page.list
    .filter((r) => r.status !== false)
    .map((r) => ({
      value: r.id!,
      label: r.code ? `${r.code} - ${r.name}` : r.name,
    }));
}

export { loadOptions };
