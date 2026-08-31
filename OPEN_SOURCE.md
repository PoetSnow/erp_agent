# 开源副本说明

本目录由 `netcoreai` 工作区自动导出，用于对外开源发布。

## 已排除内容

| 类别 | 说明 |
|------|------|
| Git 历史 | 未复制 `.git`，需在新仓库重新 `git init` |
| 构建产物 | `bin/`、`obj/`、`node_modules/`、`.vs/` 等 |
| 面试 / 简历 | `interview-*`、`面试问答手册.html`、`新文件*.txt`、相关 `.docx` |
| 内部项目说明 | `docs/NXAI-项目说明-V1.0.md` 等 |
| 内网 CI | `.gitlab-ci.yml`、`docs/gitlab-ci-cd.md`、`.gitlab/` |
| 内网 Runner 脚本 | `deploy/setup-gitlab-runner-150.sh` |
| 独立子项目 | `edtech-platform/` |
| 临时恢复目录 | `_restore_from_transcript/` |
| 用户上传知识库 | `knowledge/uploads/*`（已保留空目录 + `.gitkeep`） |
| IDE / 个人配置 | `.cursor/`、`tools/`（面试文档生成脚本） |

## 已脱敏处理

- 内网 IP `192.168.1.x` → `127.0.0.1`
- `Basic:Password` 示例值 → `CHANGE_ME_BASIC_AUTH_PASSWORD`

## 开源前请再检查

1. `appsettings*.json` 中的 JWT `SymmetricSecurityKey`、数据库密码是否为本地示例值
2. `docs/sql/*.sql` 是否含真实客户/业务数据（当前主要为结构 + 示例种子）
3. `deploy/k8s/secret.env.example` 仅作模板，勿提交真实 `secret.env`
4. 根目录 `README.md` 是否需要补充 License（MIT / Apache-2.0 等）

## 初始化新仓库

```bash
cd netcoreai-oss
git init
git add .
git commit -m "chore: initial open-source release"
git remote add origin https://github.com/YOUR_ORG/nxai.git
git push -u origin main
```
