import axios, { type InternalAxiosRequestConfig, type AxiosResponse } from "axios";
import qs from "qs";
import { getAccessToken } from "@/utils/auth";
import router from "@/router";
import { useUserStoreHook } from "@/store/modules/user";

/**
 * 调用 NXAI.Agent.Host（经 Vite / 网关代理）。
 * 与业务 Host 的 request.ts 分离，超时更长，baseURL 指向 Agent。
 */
const agentService = axios.create({
  baseURL: import.meta.env.VITE_APP_AGENT_API || "/agent-api",
  timeout: 120000,
  headers: { "Content-Type": "application/json;charset=utf-8" },
  paramsSerializer: (params) => qs.stringify(params),
});

agentService.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    const accessToken = getAccessToken();
    if (config.headers.Authorization !== "no-auth" && accessToken) {
      config.headers.Authorization = `Bearer ${accessToken}`;
    } else {
      delete config.headers.Authorization;
    }
    // FormData 需由浏览器自动带 boundary，勿用默认 application/json
    if (typeof FormData !== "undefined" && config.data instanceof FormData) {
      delete config.headers["Content-Type"];
    }
    return config;
  },
  (error) => Promise.reject(error)
);

agentService.interceptors.response.use(
  (response: AxiosResponse) => {
    if (response.config.responseType === "blob") {
      return response;
    }
    return response.data;
  },
  async (error) => {
    console.error("agent request error", error);
    const { response } = error;
    if (response) {
      const { status, data } = response;
      const detail =
        (data && (data.message || data.title || data.detail)) || error.message || "Agent 服务出错";
      ElMessage.error(typeof detail === "string" ? detail : "Agent 服务出错");

      if (status === 401) {
        const backtoUrl = encodeURIComponent(router.currentRoute.value.fullPath);
        useUserStoreHook()
          .clearUserData()
          .then(() => {
            router.push(`/login?redirect=${backtoUrl}`);
          });
      }
    } else {
      ElMessage.error("无法连接 Agent 服务，请确认 Agent Host 已启动且代理已配置");
    }
    return Promise.reject(error);
  }
);

export default agentService;
