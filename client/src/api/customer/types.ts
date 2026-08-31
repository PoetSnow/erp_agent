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

/** 客户类型（与后端 CustomerType 一致） */
export enum CustomerType {
  Business = 1,
  Consumer = 2,
}

export const CustomerTypeOptions = [
  { value: CustomerType.Business, label: "B端" },
  { value: CustomerType.Consumer, label: "C端" },
];

/** 客户细分 */
export enum CustomerKind {
  Agent = 1,
  Store = 2,
  Enterprise = 3,
  Retail = 4,
}

export const CustomerKindOptions = [
  { value: CustomerKind.Agent, label: "代理" },
  { value: CustomerKind.Store, label: "门店" },
  { value: CustomerKind.Enterprise, label: "企业" },
  { value: CustomerKind.Retail, label: "C端个人" },
];

/** 客户状态 */
export enum CustomerStatus {
  Active = 1,
  Inactive = 2,
  Frozen = 3,
  Closed = 4,
}

export const CustomerStatusOptions = [
  { value: CustomerStatus.Active, label: "正常" },
  { value: CustomerStatus.Inactive, label: "休眠" },
  { value: CustomerStatus.Frozen, label: "冻结" },
  { value: CustomerStatus.Closed, label: "关闭" },
];

/** 客户来源 */
export enum CustomerSourceType {
  Manual = 1,
  Activation = 2,
  OrderBinding = 3,
  LegacyImport = 4,
}

export const CustomerSourceTypeOptions = [
  { value: CustomerSourceType.Manual, label: "运营创建" },
  { value: CustomerSourceType.Activation, label: "激活创建" },
  { value: CustomerSourceType.OrderBinding, label: "建单绑定" },
  { value: CustomerSourceType.LegacyImport, label: "手工补录" },
];

export interface CustomerDto {
  id?: number;
  code: string;
  name: string;
  customerType: CustomerType;
  customerKind: CustomerKind;
  parentCustomerId?: number | null;
  mobile: string;
  contactName: string;
  email: string;
  regionCode: string;
  address: string;
  customerStatus: CustomerStatus;
  sourceType: CustomerSourceType;
  sourceRef: string;
  remark: string;
  isCustomized?: boolean;
  isPrivateDeploy?: boolean;
  openApiEnabled?: boolean;
  adminEnabled?: boolean;
}

/** 调理方案作用域 */
export enum RegulationTemplateScopeType {
  Global = 1,
  Customer = 2,
}

export const RegulationTemplateScopeTypeOptions = [
  { value: RegulationTemplateScopeType.Global, label: "平台默认" },
  { value: RegulationTemplateScopeType.Customer, label: "客户专属" },
];

export interface DiagnosisMatchDimensionDto {
  id?: number;
  code: string;
  name: string;
  dictCode: string;
  reportFieldKey: string;
  modality?: string;
  cardinality?: number;
  valueSource?: number;
  parentDimensionId?: number | null;
  sortNo: number;
  status: boolean;
  remark: string;
}

export interface DiagnosisMatchDimensionItemDto {
  id?: number;
  matchDimensionId: number;
  code: string;
  name: string;
  matchValue: string;
  matchLabel: string;
  sortNo: number;
  status: boolean;
  remark: string;
}

export enum RegulationTemplateItemType {
  Product = 1,
  FoodTherapy = 2,
  ChineseMedicine = 3,
  Acupuncture = 4,
  Massage = 5,
  PhysicalTherapy = 6,
}

export const RegulationTemplateItemTypeOptions = [
  { value: RegulationTemplateItemType.Product, label: "产品" },
  { value: RegulationTemplateItemType.FoodTherapy, label: "食疗" },
  { value: RegulationTemplateItemType.ChineseMedicine, label: "中药" },
  { value: RegulationTemplateItemType.Acupuncture, label: "针灸" },
  { value: RegulationTemplateItemType.Massage, label: "按摩" },
  { value: RegulationTemplateItemType.PhysicalTherapy, label: "理疗" },
];

export interface MedicalDictDto {
  id?: number;
  code: string;
  name: string;
  /** 诊测类型：tongue / face / pulse（必填） */
  modality: string;
  /** 1=单值 2=多值 */
  cardinality?: number;
  remark: string;
  status: boolean;
}

export interface RegulationOutputChannelDto {
  /** 后端 JSON 为 string，避免 JS 大整数精度丢失 */
  id?: number | string;
  code: string;
  name: string;
  itemType: RegulationTemplateItemType;
  customerId?: number | string | null;
  sortNo?: number;
  status?: boolean;
  remark?: string;
}

export interface RegulationOutputChannelSearchQuery extends PageQuery {
  customerId?: number | null;
  platformDefaultOnly?: boolean;
}

export interface MedicalDictSearchQuery extends PageQuery {
  modality?: string;
  status?: boolean;
}

export interface MedicalDictItemDto {
  id?: number;
  dictCode: string;
  label: string;
  value: string;
  tagType: string;
  ordinal: number;
  status: boolean;
}

export interface DimensionItemPageQuery extends PageQuery {
  matchDimensionId?: number;
}

export interface MedicalDictItemPageQuery extends PageQuery {
  dictCode?: string;
}

/** 调理策略 v2 pipeline */
export enum RegulationPipelineType {
  DirectMatch = 1,
  PulsePatternMatch = 2,
  PulseOrganMatch = 3,
  LlmConstitutionFromPulse = 4,
  Composite = 5,
}

export const RegulationPipelineTypeOptions = [
  { value: RegulationPipelineType.DirectMatch, label: "直接维度匹配（舌/面）" },
  { value: RegulationPipelineType.PulsePatternMatch, label: "脉象匹配" },
  { value: RegulationPipelineType.PulseOrganMatch, label: "脉象器官匹配" },
  { value: RegulationPipelineType.LlmConstitutionFromPulse, label: "脉象→LLM→体质" },
  { value: RegulationPipelineType.Composite, label: "多维度组合" },
];

export enum ModalityCombinationMode {
  Single = 1,
  Any = 2,
  All = 3,
}

export const ModalityCombinationModeOptions = [
  { value: ModalityCombinationMode.Single, label: "仅一种模态" },
  { value: ModalityCombinationMode.Any, label: "任一模态即可" },
  { value: ModalityCombinationMode.All, label: "必须全部完成" },
];

export enum RegulationMatchRuleMode {
  Any = 1,
  All = 2,
  First = 3,
}

export const RegulationMatchRuleModeOptions = [
  { value: RegulationMatchRuleMode.Any, label: "任一条件命中" },
  { value: RegulationMatchRuleMode.All, label: "全部条件命中" },
  { value: RegulationMatchRuleMode.First, label: "首个命中" },
];

export enum RegulationConditionOperator {
  Eq = 1,
  In = 2,
  Contains = 3,
}

export const RegulationConditionOperatorOptions = [
  { value: RegulationConditionOperator.Eq, label: "等于" },
  { value: RegulationConditionOperator.In, label: "包含于" },
  { value: RegulationConditionOperator.Contains, label: "模糊包含" },
];

export enum PulseHandScope {
  Any = 1,
  Left = 2,
  Right = 3,
  Both = 4,
}

export const PulseHandScopeOptions = [
  { value: PulseHandScope.Any, label: "任意手" },
  { value: PulseHandScope.Left, label: "左手" },
  { value: PulseHandScope.Right, label: "右手" },
  { value: PulseHandScope.Both, label: "双手" },
];

export interface RegulationCapabilityConfigDto {
  modalities: string[];
  combinationMode: ModalityCombinationMode;
  requiredModalities: string[];
  /** off | standalone | composite_member */
  slots?: Partial<Record<string, string>>;
  outputMode?: "rule_table" | "llm";
}

export interface RegulationStrategySearchQuery extends PageQuery {
  customerId?: number;
  scopeType?: RegulationTemplateScopeType;
}

export interface RegulationLlmConfigDto {
  inputDimensions: string[];
  outputDimensionCode: string;
  handScope: PulseHandScope;
  llmProfileCode?: string | null;
}

export interface RegulationStrategyDto {
  id?: number;
  code: string;
  name: string;
  scopeType: RegulationTemplateScopeType;
  customerId?: number | null;
  deviceModelMaterialId?: number | null;
  pipelineType: RegulationPipelineType;
  capabilityConfig: RegulationCapabilityConfigDto;
  llmConfig?: RegulationLlmConfigDto | null;
  isActive: boolean;
  isDefault: boolean;
  version: string;
  effectiveFrom?: string | null;
  effectiveTo?: string | null;
  status: boolean;
  remark: string;
}

export interface RegulationMatchConditionDto {
  dimensionCode: string;
  modality: string;
  operator: RegulationConditionOperator;
  values: string[];
  handScope: PulseHandScope;
}

export interface RegulationRuleOutputDto {
  id?: number;
  ruleId?: number;
  itemType: RegulationTemplateItemType;
  title: string;
  /** 富文本 HTML */
  content: string;
  presetJson: string;
  relatedMaterialId?: number | null;
  dimensionCode?: string;
  matchValue?: string;
  dimensionItemId?: number | null;
  sortNo: number;
  status: boolean;
}

export interface RegulationMatchRuleDto {
  id?: number;
  strategyId: number;
  code: string;
  name: string;
  priority: number;
  matchMode: RegulationMatchRuleMode;
  conditions: RegulationMatchConditionDto[];
  status: boolean;
  remark: string;
}

export interface RegulationMatchRuleBundleSaveDto {
  id?: number | null;
  code: string;
  name: string;
  priority: number;
  matchMode: RegulationMatchRuleMode;
  conditions: RegulationMatchConditionDto[];
  status: boolean;
  remark: string;
  outputs: RegulationRuleOutputBundleSaveDto[];
}

export interface RegulationRuleOutputBundleSaveDto {
  id?: number | null;
  itemType: RegulationTemplateItemType;
  title: string;
  content: string;
  presetJson: string;
  relatedMaterialId?: number | null;
  dimensionCode?: string;
  matchValue?: string;
  dimensionItemId?: number | null;
  sortNo: number;
  status: boolean;
}

export interface RegulationStrategyBundleSaveDto {
  strategy: RegulationStrategyDto;
  rules: RegulationMatchRuleBundleSaveDto[];
}

export interface RegulationStrategyBundleDto {
  strategy: RegulationStrategyDto;
  rules: Array<{
    rule: RegulationMatchRuleDto;
    outputs: RegulationRuleOutputDto[];
  }>;
}

/** 调理推荐权益规格 */
export interface RegulationEntitlementSpecDto {
  maxPoolSizePerCell: number;
  maxPickCount: number;
  allowedPickModes: string[];
  allowWeight: boolean;
  allowCustomPool: boolean;
}

export enum RegulationEntitlementStackPolicy {
  Replace = 1,
  Extend = 2,
  Upgrade = 3,
}

export const RegulationEntitlementStackPolicyOptions = [
  { value: RegulationEntitlementStackPolicy.Replace, label: "替换（撤销旧权益）" },
  { value: RegulationEntitlementStackPolicy.Extend, label: "续期（同 SKU 延长）" },
  { value: RegulationEntitlementStackPolicy.Upgrade, label: "叠加（合并取最大）" },
];

export enum RegulationEntitlementOrderStatus {
  Draft = 1,
  Paid = 2,
  Cancelled = 3,
  Refunded = 4,
}

export const RegulationEntitlementOrderStatusOptions = [
  { value: RegulationEntitlementOrderStatus.Paid, label: "已生效" },
  { value: RegulationEntitlementOrderStatus.Cancelled, label: "已取消" },
];

export enum RegulationEntitlementGrantStatus {
  Active = 1,
  Expired = 2,
  Revoked = 3,
}

export enum RegulationEntitlementSkuScope {
  Platform = 1,
  Customer = 2,
}

export const RegulationEntitlementSkuScopeOptions = [
  { value: RegulationEntitlementSkuScope.Platform, label: "平台专属" },
  { value: RegulationEntitlementSkuScope.Customer, label: "客户售卖" },
];

export const RegulationEntitlementGrantStatusOptions = [
  { value: RegulationEntitlementGrantStatus.Active, label: "生效中" },
  { value: RegulationEntitlementGrantStatus.Expired, label: "已过期" },
  { value: RegulationEntitlementGrantStatus.Revoked, label: "已撤销" },
];

export interface RegulationEntitlementSkuDto {
  id?: number | string;
  code: string;
  name: string;
  price: number;
  durationDays: number;
  entitlementSpec: RegulationEntitlementSpecDto;
  stackPolicy: RegulationEntitlementStackPolicy;
  skuScope: RegulationEntitlementSkuScope;
  sortNo: number;
  status: boolean;
  remark: string;
}

export interface RegulationEntitlementSkuSearchQuery extends PageQuery {
  status?: boolean;
  skuScope?: RegulationEntitlementSkuScope;
}

export interface RegulationEntitlementOrderLineCreationDto {
  skuId: number | string;
  quantity: number;
}

export interface RegulationEntitlementOrderManualCreationDto {
  customerId: number | string;
  lines: RegulationEntitlementOrderLineCreationDto[];
  remark?: string;
}

export interface RegulationEntitlementOrderLineDto {
  id: number | string;
  skuId: number | string;
  skuCode: string;
  skuName: string;
  quantity: number;
  unitPrice: number;
  amount: number;
  durationDays: number;
  entitlementSpec: RegulationEntitlementSpecDto;
  stackPolicy: RegulationEntitlementStackPolicy;
}

export interface RegulationEntitlementOrderDto {
  id: number | string;
  orderNo: string;
  customerId: number | string;
  customerName?: string;
  status: RegulationEntitlementOrderStatus;
  totalAmount: number;
  currency: string;
  remark: string;
  paidTime?: string;
  createTime: string;
  lines: RegulationEntitlementOrderLineDto[];
  grants: RegulationEntitlementGrantDto[];
}

export interface RegulationEntitlementOrderSearchQuery extends PageQuery {
  customerId?: number | string;
  status?: RegulationEntitlementOrderStatus;
}

export interface RegulationEntitlementGrantDto {
  id: number | string;
  customerId: number | string;
  customerName?: string;
  skuId: number | string;
  skuName?: string;
  orderId?: number | string;
  orderNo?: string;
  entitlementSpec: RegulationEntitlementSpecDto;
  effectiveFrom: string;
  expireAt?: string | null;
  status: RegulationEntitlementGrantStatus;
  remark: string;
  createTime: string;
}

export interface RegulationEntitlementGrantSearchQuery extends PageQuery {
  customerId?: number | string;
  status?: RegulationEntitlementGrantStatus;
}

export interface RegulationEntitlementEffectiveDto {
  customerId: number | string;
  hasPaidEntitlement: boolean;
  /** platform=平台默认配置；customer=客户付费 Grant */
  scope?: "platform" | "customer" | string;
  skuId?: number | string;
  skuName?: string;
  entitlementSpec: RegulationEntitlementSpecDto;
  latestExpireAt?: string | null;
  activeGrants: RegulationEntitlementGrantDto[];
}

export interface RegulationEntitlementPlatformConfigDto {
  defaultSkuId?: number | string | null;
  defaultSkuName?: string | null;
  entitlementSpec?: RegulationEntitlementSpecDto;
}

/** 平台默认 LLM */
export interface LlmPlatformConfigDto {
  defaultProfileId?: number | string | null;
  defaultProfileCode?: string | null;
  defaultProfileName?: string | null;
  endpoint?: string | null;
  modelName?: string | null;
}

/** LLM 模型目录 */
export interface LlmProfileDto {
  id?: number | string;
  code: string;
  name: string;
  providerCode: string;
  modelName: string;
  endpoint: string;
  configJson: string;
  secretRef: string;
  sortNo: number;
  status: boolean;
  remark: string;
}

export interface LlmProfileSearchQuery extends PageQuery {
  status?: boolean;
}

export interface LlmCustomerBindingDto {
  id: number | string;
  customerId: number | string;
  customerName?: string;
  profileId: number | string;
  profileCode?: string;
  profileName?: string;
  endpoint?: string;
  status: number;
  effectiveFrom: string;
  expireAt?: string | null;
  remark: string;
}

export interface LlmCustomerBindingSearchQuery extends PageQuery {
  customerId?: number | string;
  profileId?: number | string;
  status?: number;
}

export interface LlmCustomerBindingCreationDto {
  customerId: number | string;
  profileId: number | string;
  effectiveFrom?: string;
  expireAt?: string | null;
  remark?: string;
}

export interface LlmEffectiveDto {
  customerId?: number | string | null;
  hasBinding: boolean;
  scope: "platform" | "customer" | "none" | string;
  profileId?: number | string;
  profileCode?: string;
  profileName?: string;
  providerCode?: string;
  modelName?: string;
  endpoint?: string;
  configJson?: string;
}

/** LLM 提示词目录（营业域） */
export interface LlmPromptDto {
  id?: number | string;
  code: string;
  name: string;
  businessDomain: string;
  systemPrompt: string;
  userPromptTemplate: string;
  sortNo: number;
  status: boolean;
  remark: string;
}

export interface LlmPromptSearchQuery extends PageQuery {
  status?: boolean;
  businessDomain?: string;
}

export interface LlmPromptPlatformDefaultDto {
  defaultPromptId?: number | string | null;
  promptCode?: string | null;
  promptName?: string | null;
  businessDomain?: string | null;
}

export interface LlmPromptCustomerBindingDto {
  id: number | string;
  customerId: number | string;
  customerName?: string;
  promptId: number | string;
  promptCode?: string;
  promptName?: string;
  businessDomain?: string;
  status: number;
  effectiveFrom: string;
  expireAt?: string | null;
  remark: string;
}

export interface LlmPromptCustomerBindingSearchQuery extends PageQuery {
  customerId?: number | string;
  promptId?: number | string;
  status?: number;
}

export interface LlmPromptCustomerBindingCreationDto {
  customerId: number | string;
  promptId: number | string;
  effectiveFrom?: string;
  expireAt?: string | null;
  remark?: string;
}

export interface LlmPromptEffectiveDto {
  customerId?: number | string | null;
  hasBinding: boolean;
  scope: "platform" | "customer" | "none" | string;
  promptId?: number | string;
  promptCode?: string;
  promptName?: string;
  businessDomain?: string;
  systemPrompt?: string;
  userPromptTemplate?: string;
}

/** 产品池条目 */
export interface RegulationProductPoolItemDto {
  id?: string;
  title: string;
  content: string;
  relatedMaterialId?: number | null;
  weight: number;
}

/** 产品池抽样策略 */
export interface RegulationPickPolicyDto {
  mode: "random" | "weighted" | "rotate" | string;
  pickCount: number;
}

/** 规则输出 presetJson 结构 */
export interface RegulationOutputPresetDto {
  dimensionCode?: string;
  matchValue?: string;
  dimensionItemId?: number | null;
  productPool?: RegulationProductPoolItemDto[];
  pickPolicy?: RegulationPickPolicyDto;
}
