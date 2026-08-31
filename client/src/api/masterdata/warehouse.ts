import { createMasterDataApi } from "./common";

export interface WarehouseDto {
  id?: number;
  code: string;
  name: string;
  address: string;
  status: boolean;
  remark: string;
}

const WarehouseAPI = createMasterDataApi<WarehouseDto>("Warehouses");

export default WarehouseAPI;
export type { WarehouseDto };
