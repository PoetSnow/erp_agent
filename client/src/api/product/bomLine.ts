import { createProductApi } from "./common";
import type { BomLineDto } from "./types";

const BomLineAPI = createProductApi<BomLineDto>("BomLines");

export default BomLineAPI;
export type { BomLineDto };
