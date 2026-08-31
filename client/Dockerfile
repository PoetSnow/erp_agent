# Console 静态站 + Nginx 反代
# 构建上下文：仓库根目录
# docker build -f client/Dockerfile -t nxai-console:local .
FROM node:20-alpine AS build
WORKDIR /app
# 勿用 pnpm@latest：pnpm 11+ 需要 Node 22，与本镜像 Node 20 不兼容
RUN corepack enable && corepack prepare pnpm@9.15.9 --activate
COPY client/package.json client/pnpm-lock.yaml* ./
# 无 lock 时仍可装依赖
RUN pnpm install --frozen-lockfile || pnpm install
COPY client/ ./
# 生产走同域相对路径（由本镜像 Nginx 反代）
ENV VITE_APP_BASE_API=/api
ENV VITE_APP_AGENT_API=/agent-api
RUN pnpm run build-only

FROM nginx:1.27-alpine AS final
COPY client/docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
