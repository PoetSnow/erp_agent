import request from "@/utils/request";
import type { PageQuery, PageResult, WorkOrderCreationDto, WorkOrderDto } from "./types";

const baseUrl = "manufacturing/WorkOrders";

const WorkOrderAPI = {
  getPage(params: PageQuery) {
    return request<any, PageResult<WorkOrderDto>>({ url: baseUrl, method: "get", params });
  },
  getFormData(id: number) {
    return request<any, WorkOrderDto>({ url: `${baseUrl}/${id}`, method: "get" });
  },
  add(data: WorkOrderCreationDto) {
    return request({ url: baseUrl, method: "post", data });
  },
  update(id: number, data: WorkOrderDto) {
    return request({ url: `${baseUrl}/${id}`, method: "put", data });
  },
  deleteByIds(ids: number[]) {
    return request({ url: baseUrl, method: "delete", data: ids });
  },
  release(id: number) {
    return request({ url: `${baseUrl}/${id}/release`, method: "post" });
  },
  cancel(id: number) {
    return request({ url: `${baseUrl}/${id}/cancel`, method: "post" });
  },
  createReceipt(workOrderId: number, receiptQty: number) {
    return request({
      url: `${baseUrl}/receipts`,
      method: "post",
      data: { workOrderId, receiptQty },
    });
  },
  postReceipt(receiptId: number) {
    return request({ url: `${baseUrl}/receipts/${receiptId}/post`, method: "post" });
  },
};

export default WorkOrderAPI;
