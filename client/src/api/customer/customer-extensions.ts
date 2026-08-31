import request from "@/utils/request";
import type { PageQuery, PageResult } from "./types";

const base = (customerId: number) => `customer/Customers/${customerId}`;

export interface CustomerPrivateDeployDto {
  customerId: number;
  apiBaseUrl: string;
  serverHost: string;
  serverPort?: number | null;
  dbSecretRef: string;
  syncStatus: number;
  lastSyncTime?: string | null;
  configJson?: string | null;
  remark: string;
}

export interface CustomerPrivateDeploySaveDto {
  apiBaseUrl: string;
  serverHost: string;
  serverPort?: number | null;
  dbSecretRef: string;
  configJson?: string | null;
  remark: string;
}

export interface CustomerApiKeyDto {
  id: number;
  customerId: number;
  keyPrefix: string;
  allowedModalities: string;
  dailyLimit: number;
  status: number;
  expireTime?: string | null;
  remark: string;
}

export interface CustomerApiKeyCreatedDto extends CustomerApiKeyDto {
  plainKey: string;
}

export interface CustomerBillingModeDto {
  id: number;
  code: string;
  name: string;
  ruleType: number;
  status: number;
}

export interface CustomerBillingAccountDto {
  customerId: number;
  billingModeId?: number | null;
  billingModeName?: string | null;
  balance: number;
  currency: string;
  creditLimit: number;
  status: number;
}

export interface CustomerBalanceTransactionDto {
  id: number;
  customerId: number;
  txnType: number;
  amount: number;
  balanceAfter: number;
  refNo: string;
  remark: string;
  createTime: string;
}

export const CustomerExtensionAPI = {
  getPrivateDeploy(customerId: number) {
    return request<any, CustomerPrivateDeployDto>({
      url: `${base(customerId)}/private-deploy`,
      method: "get",
    });
  },
  savePrivateDeploy(customerId: number, data: CustomerPrivateDeploySaveDto) {
    return request({
      url: `${base(customerId)}/private-deploy`,
      method: "put",
      data,
    });
  },
  listApiKeys(customerId: number) {
    return request<any, CustomerApiKeyDto[]>({
      url: `${base(customerId)}/api-keys`,
      method: "get",
    });
  },
  createApiKey(customerId: number, data: { allowedModalities?: string; dailyLimit?: number; remark?: string }) {
    return request<any, CustomerApiKeyCreatedDto>({
      url: `${base(customerId)}/api-keys`,
      method: "post",
      data,
    });
  },
  disableApiKey(customerId: number, keyId: number) {
    return request({
      url: `${base(customerId)}/api-keys/${keyId}/disable`,
      method: "post",
    });
  },
  getBillingAccount(customerId: number) {
    return request<any, CustomerBillingAccountDto>({
      url: `${base(customerId)}/billing-account`,
      method: "get",
    });
  },
  saveBillingAccount(customerId: number, data: { billingModeId?: number | null; creditLimit?: number; status?: number }) {
    return request({
      url: `${base(customerId)}/billing-account`,
      method: "put",
      data,
    });
  },
  topUp(customerId: number, data: { amount: number; refNo?: string; remark?: string }) {
    return request({
      url: `${base(customerId)}/billing-account/top-up`,
      method: "post",
      data,
    });
  },
  listBalanceTransactions(customerId: number, params: PageQuery) {
    return request<any, PageResult<CustomerBalanceTransactionDto>>({
      url: `${base(customerId)}/balance-transactions`,
      method: "get",
      params,
    });
  },
  listBillingModes() {
    return request<any, CustomerBillingModeDto[]>({
      url: "customer/CustomerBillingModes",
      method: "get",
    });
  },
};
