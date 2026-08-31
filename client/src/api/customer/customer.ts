import { createCustomerApi } from "./common";
import type { CustomerDto } from "./types";

const CustomerAPI = createCustomerApi<CustomerDto>("Customers");

export default CustomerAPI;
export type { CustomerDto };
