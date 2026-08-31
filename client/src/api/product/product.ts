import { createProductApi } from "./common";
import type { ProductDto } from "./types";

const ProductAPI = createProductApi<ProductDto>("Products");

export default ProductAPI;
export type { ProductDto };
