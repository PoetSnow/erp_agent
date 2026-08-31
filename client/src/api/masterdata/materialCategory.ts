import { createMasterDataApi } from "./common";
import type { MaterialCategoryDto } from "./types";

const MaterialCategoryAPI = createMasterDataApi<MaterialCategoryDto>("MaterialCategories");

export default MaterialCategoryAPI;
export type { MaterialCategoryDto };
