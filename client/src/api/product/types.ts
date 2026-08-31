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

/** 产品供应来源 */
export enum ProductSupplySource {
  Manufactured = 1,
  Purchased = 2,
  Both = 3,
}

export const ProductSupplySourceOptions = [
  { value: ProductSupplySource.Manufactured, label: "自制" },
  { value: ProductSupplySource.Purchased, label: "外购" },
  { value: ProductSupplySource.Both, label: "自制且外购" },
];

/** BOM 类型 */
export enum BomType {
  Manufacturing = 1,
  SalesKit = 2,
}

export const BomTypeOptions = [
  { value: BomType.Manufacturing, label: "生产配方" },
  { value: BomType.SalesKit, label: "销售套装" },
];

/** BOM 明细行类型 */
export enum BomLineType {
  Material = 1,
  Product = 2,
}

export const BomLineTypeOptions = [
  { value: BomLineType.Material, label: "物料" },
  { value: BomLineType.Product, label: "成品" },
];

/** 生产配方仅物料；销售套装仅成品（组合卖，不生产） */
export const ManufacturingBomLineTypeOptions = BomLineTypeOptions.filter(
  (item) => item.value === BomLineType.Material
);

export interface ProductDto {
  id?: number;
  code: string;
  name: string;
  supplySource: ProductSupplySource;
  baseUomId: number;
  baseUomName?: string;
  baseUomSymbol?: string;
  defaultSupplierId?: number | null;
  isPurchasable: boolean;
  isProducible: boolean;
  isStockable: boolean;
  isSerialManaged?: boolean;
  isSaleable: boolean;
  status: boolean;
  remark: string;
}

export interface BomDto {
  id?: number;
  code: string;
  name: string;
  version: string;
  bomType: BomType;
  outputProductId?: number | null;
  outputProductCode?: string;
  outputProductName?: string;
  isDefault: boolean;
  effectiveFrom?: string | null;
  effectiveTo?: string | null;
  status: boolean;
  remark: string;
}

export interface BomLineDto {
  id?: number;
  bomId: number;
  lineType: BomLineType;
  materialId?: number | null;
  productId?: number | null;
  materialCode?: string;
  materialName?: string;
  productCode?: string;
  productName?: string;
  uomName?: string;
  uomSymbol?: string;
  qty: number;
  uomId: number;
  lossRate: number;
  isOptional: boolean;
  sortNo: number;
}

export function getOptionLabel(
  options: { value: number; label: string }[],
  value?: number
) {
  return options.find((item) => item.value === value)?.label ?? "-";
}
