import request from "@/utils/request";
import type {
  PageResult,
  WorkOrderIssueDto,
  WorkOrderIssuePostForm,
  WorkOrderIssueSearch,
  WorkOrderIssueUpdateForm,
} from "./types";

const baseUrl = "manufacturing/WorkOrderIssues";

function parseCreatedId(result: unknown): number | undefined {
  if (result == null || typeof result !== "object") return undefined;
  const payload = result as Record<string, unknown>;
  const raw = payload.id ?? payload.Id;
  if (typeof raw === "number" && Number.isFinite(raw)) return raw;
  if (typeof raw === "string" && raw.trim()) {
    const n = Number(raw);
    return Number.isFinite(n) ? n : undefined;
  }
  return undefined;
}

const MaterialIssueAPI = {
  getPage(params: WorkOrderIssueSearch) {
    return request<any, PageResult<WorkOrderIssueDto>>({ url: baseUrl, method: "get", params });
  },
  getById(issueId: number) {
    return request<any, WorkOrderIssueDto>({ url: `${baseUrl}/${issueId}`, method: "get" });
  },
  create(workOrderId: number, remark?: string) {
    return request({ url: baseUrl, method: "post", data: { workOrderId, remark: remark ?? "" } });
  },
  update(issueId: number, data: WorkOrderIssueUpdateForm) {
    return request({ url: `${baseUrl}/${issueId}`, method: "put", data });
  },
  cancel(issueId: number) {
    return request({ url: `${baseUrl}/${issueId}/cancel`, method: "post" });
  },
  post(issueId: number, data?: WorkOrderIssuePostForm) {
    return request({ url: `${baseUrl}/${issueId}/post`, method: "post", data: data ?? { lines: [] } });
  },
};

export default MaterialIssueAPI;

export { parseCreatedId };
