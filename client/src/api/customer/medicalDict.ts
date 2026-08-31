import { createCustomerApi } from "./common";
import type { MedicalDictDto } from "./types";

const MedicalDictAPI = createCustomerApi<MedicalDictDto>("MedicalDicts");

export default MedicalDictAPI;
export type { MedicalDictDto };
