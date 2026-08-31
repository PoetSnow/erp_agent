import { createMasterDataApi } from "./common";
import type { UnitDto } from "./types";

const UnitAPI = createMasterDataApi<UnitDto>("Units");

export default UnitAPI;
export type { UnitDto };
