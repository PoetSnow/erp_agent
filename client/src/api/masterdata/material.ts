import { createMasterDataApi } from "./common";
import type { MaterialDto } from "./types";

const MaterialAPI = createMasterDataApi<MaterialDto>("Materials");

export default MaterialAPI;
export type { MaterialDto };
