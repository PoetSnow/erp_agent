/** 分页查询参数 */
export interface PageQuery {
  pageIndex?: number;
  pageSize?: number;
  keywords?: string;
}

/** 分页结果 */
export interface PageResult<T> {
  list: T[];
  total: number;
  pageIndex: number;
  pageSize: number;
}

/** 物料类型 */
export enum MaterialType {
  RawMaterial = 1,
  Component = 2,
  SemiFinished = 3,
  DeviceModel = 4,
  Consumable = 5,
  SparePart = 6,
}

export const MaterialTypeOptions = [
  { value: MaterialType.RawMaterial, label: "原材料" },
  { value: MaterialType.Component, label: "组件" },
  { value: MaterialType.SemiFinished, label: "半成品" },
  { value: MaterialType.DeviceModel, label: "设备型号（已废弃，请用产品管理）" },
  { value: MaterialType.Consumable, label: "耗材" },
  { value: MaterialType.SparePart, label: "备件" },
];

export interface UnitDto {
  id?: number;
  code: string;
  name: string;
  symbol: string;
  status: boolean;
}

export interface SupplierDto {
  id?: number;
  code: string;
  name: string;
  contactName: string;
  mobile: string;
  email: string;
  address: string;
  status: boolean;
  remark: string;
}

export interface MaterialCategoryDto {
  id?: number;
  parentId: number;
  code: string;
  name: string;
  level: number;
  materialType?: MaterialType | null;
  ordinal: number;
  status: boolean;
}

export interface MaterialDto {
  id?: number;
  code: string;
  name: string;
  shortName: string;
  materialType: MaterialType;
  categoryId: number;
  spec: string;
  brand: string;
  baseUomId: number;
  isBatchManaged: boolean;
  isSerialManaged: boolean;
  isPurchasable: boolean;
  isProducible: boolean;
  isStockable: boolean;
  isSaleable: boolean;
  defaultSupplierId?: number | null;
  shelfLifeDays?: number | null;
  safetyStockQty?: number | null;
  status: boolean;
  remark: string;
}
