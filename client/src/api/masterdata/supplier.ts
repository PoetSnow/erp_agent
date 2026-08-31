import { createMasterDataApi } from "./common";
import type { SupplierDto } from "./types";

const SupplierAPI = createMasterDataApi<SupplierDto>("Suppliers");

export default SupplierAPI;
export type { SupplierDto };
