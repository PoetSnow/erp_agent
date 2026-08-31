import { createCustomerApi } from "./common";
import type { DiagnosisMatchDimensionDto } from "./types";

const DiagnosisMatchDimensionAPI = createCustomerApi<DiagnosisMatchDimensionDto>("DiagnosisMatchDimensions");

export default DiagnosisMatchDimensionAPI;
export type { DiagnosisMatchDimensionDto };
