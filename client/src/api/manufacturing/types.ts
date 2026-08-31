/** 工单状态 */
export enum WorkOrderStatus {
  Draft = 1,
  Released = 2,
  InProgress = 3,
  Completed = 4,
  Closed = 5,
  Cancelled = 9,
}

export const WorkOrderStatusOptions = [
  { value: WorkOrderStatus.Draft, label: "草稿" },
  { value: WorkOrderStatus.Released, label: "已下达" },
  { value: WorkOrderStatus.InProgress, label: "生产中" },
  { value: WorkOrderStatus.Completed, label: "已完工" },
  { value: WorkOrderStatus.Closed, label: "已关闭" },
  { value: WorkOrderStatus.Cancelled, label: "已取消" },
];

export interface WorkOrderDto {
  id?: number;
  workOrderNo: string;
  status: WorkOrderStatus;
  finishedProductId: number;
  bomId: number;
  plannedQty: number;
  completedQty: number;
  issueWarehouseId: number;
  receiptWarehouseId: number;
  plannedStartDate?: string | null;
  plannedEndDate?: string | null;
  actualStartTime?: string | null;
  actualEndTime?: string | null;
  remark: string;
}

export interface WorkOrderCreationDto {
  workOrderNo?: string;
  finishedProductId: number;
  bomId: number;
  plannedQty: number;
  issueWarehouseId: number;
  receiptWarehouseId: number;
  plannedStartDate?: string | null;
  plannedEndDate?: string | null;
  remark?: string;
}

export enum WorkOrderIssueStatus {
  Draft = 1,
  Posted = 2,
}

export const WorkOrderIssueStatusOptions = [
  { value: WorkOrderIssueStatus.Draft, label: "草稿" },
  { value: WorkOrderIssueStatus.Posted, label: "已过账" },
];

export interface WorkOrderIssueLineDto {
  id: number;
  lineNo: number;
  materialId: number;
  bomLineId?: number | null;
  requiredQty: number;
  postedQty: number;
  remainingQty: number;
  issuedQty: number;
  uomId: number;
  serialNos?: string[];
}

export interface WorkOrderIssueDto {
  id: number;
  issueNo: string;
  workOrderId: number;
  workOrderNo?: string;
  status: WorkOrderIssueStatus;
  warehouseId: number;
  issueDate: string;
  postedTime?: string | null;
  remark: string;
  lines: WorkOrderIssueLineDto[];
}

export interface WorkOrderIssueSearch extends PageQuery {
  status?: WorkOrderIssueStatus;
  workOrderId?: number;
}

export interface WorkOrderIssueLinePostForm {
  issueLineId: number;
  issuedQty?: number;
  serialNos: string[];
}

export interface WorkOrderIssuePostForm {
  lines: WorkOrderIssueLinePostForm[];
}

export interface WorkOrderIssueUpdateForm {
  remark?: string;
  lines: { issueLineId: number; issuedQty: number; serialNos?: string[] }[];
}

export enum ProductUnitLifecycleStatus {
  Assembling = 1,
  Testing = 2,
  TestFailed = 3,
  Reworking = 4,
  TestPassed = 5,
  Sealed = 6,
  Inbound = 7,
}

export const ProductUnitLifecycleStatusOptions = [
  { value: ProductUnitLifecycleStatus.Assembling, label: "组装中" },
  { value: ProductUnitLifecycleStatus.Testing, label: "测试中" },
  { value: ProductUnitLifecycleStatus.TestFailed, label: "测试失败" },
  { value: ProductUnitLifecycleStatus.Reworking, label: "换件中" },
  { value: ProductUnitLifecycleStatus.TestPassed, label: "测试通过" },
  { value: ProductUnitLifecycleStatus.Sealed, label: "已封盖" },
  { value: ProductUnitLifecycleStatus.Inbound, label: "已入库" },
];

export enum ProductUnitComponentType {
  Mainboard = 1,
  Sensor = 2,
}

export const ProductUnitComponentTypeOptions = [
  { value: ProductUnitComponentType.Mainboard, label: "主板" },
  { value: ProductUnitComponentType.Sensor, label: "传感器" },
];

export interface ProductUnitDto {
  id?: number;
  workOrderId: number;
  productId: number;
  bomId: number;
  productSn?: string | null;
  lifecycleStatus: ProductUnitLifecycleStatus;
  hardwareProfileJson?: string | null;
  testPassedTime?: string | null;
  sealedTime?: string | null;
  stockInboundId?: number | null;
  remark: string;
}

export type { PageQuery, PageResult } from "@/api/product/types";
