import { createMasterDataApi } from "./common";
import type { PageQuery } from "./types";

export enum AlgorithmModality {
  Tongue = 1,
  Face = 2,
  Pulse = 3,
  Acupoint = 4,
}

export const AlgorithmModalityOptions = [
  { value: AlgorithmModality.Tongue, label: "舌诊" },
  { value: AlgorithmModality.Face, label: "面诊" },
  { value: AlgorithmModality.Pulse, label: "脉诊" },
  { value: AlgorithmModality.Acupoint, label: "穴位" },
];

export interface AlgorithmProviderDto {
  id?: number;
  code: string;
  name: string;
  modality: AlgorithmModality;
  endpoint: string;
  configJson: string;
  status: boolean;
  remark: string;
}

export interface AlgorithmConfigDto {
  id?: number;
  serviceRegionId: number;
  modality: AlgorithmModality;
  algorithmProviderId: number;
  providerCode?: string;
  providerName?: string;
  endpoint?: string;
  configJson?: string;
  isActive: boolean;
  effectiveFrom?: string | null;
  effectiveTo?: string | null;
  remark: string;
}

export interface AsrConfigDto {
  id?: number;
  serviceRegionId: number;
  name: string;
  wssUrl: string;
  httpEndpoint: string;
  configJson: string;
  isActive: boolean;
  status: boolean;
  remark: string;
}

export interface AlgorithmConfigSearch extends PageQuery {
  serviceRegionId?: number;
  modality?: AlgorithmModality;
}

export interface AsrConfigSearch extends PageQuery {
  serviceRegionId?: number;
}

export const AlgorithmProviderAPI = createMasterDataApi<AlgorithmProviderDto>("AlgorithmProviders");
export const AlgorithmConfigAPI = createMasterDataApi<AlgorithmConfigDto, AlgorithmConfigSearch>("AlgorithmConfigs");
export const AsrConfigAPI = createMasterDataApi<AsrConfigDto, AsrConfigSearch>("AsrConfigs");

export function getModalityLabel(modality?: AlgorithmModality) {
  return AlgorithmModalityOptions.find((x) => x.value === modality)?.label ?? "-";
}
