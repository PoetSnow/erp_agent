import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";
import type { ProductUnitDto } from "./types";

const baseUrl = "product-units";

export interface ProductUnitCreationForm {
  workOrderId: number;
  remark?: string;
}

export interface ProductUnitBindComponentForm {
  bomLineId: number;
  materialId: number;
  componentSn: string;
  hardwareProfileJson?: string | null;
}

export interface ProductUnitBindComponentItemForm {
  bomLineId: number;
  materialId: number;
  componentSn: string;
}

export interface ProductUnitBindComponentsForm {
  components: ProductUnitBindComponentItemForm[];
  hardwareProfileJson?: string | null;
}

export interface ProductUnitTestForm {
  passed: boolean;
  failReason?: string;
}

export interface ProductUnitInboundForm {
  productUnitIds: number[];
}

const ProductUnitAPI = {
  getPage(params: PageQuery & { workOrderId?: number }) {
    return request<any, PageResult<ProductUnitDto>>({ url: baseUrl, method: "get", params });
  },
  getById(id: number) {
    return request<any, ProductUnitDto>({ url: `${baseUrl}/${id}`, method: "get" });
  },
  create(data: ProductUnitCreationForm) {
    return request({ url: baseUrl, method: "post", data });
  },
  bindComponent(id: number, data: ProductUnitBindComponentForm) {
    return request({ url: `${baseUrl}/${id}/bind-component`, method: "post", data });
  },
  bindComponents(id: number, data: ProductUnitBindComponentsForm) {
    return request({ url: `${baseUrl}/${id}/bind-components`, method: "post", data });
  },
  recordTest(id: number, data: ProductUnitTestForm) {
    return request({ url: `${baseUrl}/${id}/test`, method: "post", data });
  },
  seal(id: number) {
    return request<any, ProductUnitDto>({ url: `${baseUrl}/${id}/seal`, method: "post" });
  },
  createProductionInbound(data: ProductUnitInboundForm) {
    return request({ url: `${baseUrl}/production-inbound`, method: "post", data });
  },
};

export default ProductUnitAPI;
