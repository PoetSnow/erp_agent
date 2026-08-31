# NXAI 数据库脚本（V1.0）

> **版本：V1.0**（2026-07-14）  
> **约定：** MySQL 8+；列名全小写；跨模块仅逻辑 Id 引用，**不加外键**。

本目录 **仅保留 3 个脚本**（历史碎片补丁已并入终态文件）：

| 脚本 | 建议库名 | 用途 |
|------|----------|------|
| [platform.mysql.sql](./platform.mysql.sql) | `nxai` | 平台业务库：主数据 / 进销产 / 设备诊测 / Portal / 客户与调理 / LLM 目录 / 菜单种子 / 租户运行时 |
| [log.mysql.sql](./log.mysql.sql) | `nxai_syslog` | 登录与操作日志（`SysLogDb`） |
| [ai_brain.mysql.sql](./ai_brain.mysql.sql) | `nxai_brain` | AI 大脑 Config Store（`ai_*`）；Integration **不连**此库 |

## 新库安装

1. 创建三个空库（或按上表命名）。
2. 在 `nxai` 执行 `platform.mysql.sql`。
3. 在 `nxai_syslog` 执行 `log.mysql.sql`。
4. 在 `nxai_brain` 执行 `ai_brain.mysql.sql`。
5. `sys_*`（System 模块）表由 **EF Migrations** 创建，不在本目录。

脚本多为 `CREATE TABLE IF NOT EXISTS` + 幂等列补丁，可重复执行。

## 连接串节点

| 配置节点 | 库 |
|----------|-----|
| 默认业务库（各模块 DbContext） | `platform` → `nxai` |
| `SysLogDb` | `log` → `nxai_syslog` |
| `NXAI:Brain` / Brain Host 连接串 | `ai_brain` → `nxai_brain` |

## 主要表前缀（平台库）

| 前缀 | 域 |
|------|-----|
| `md_` | 主数据、客户主档及扩展 |
| `pd_` | 产品 / BOM |
| `sc_` | 供应链 |
| `mfg_` | 制造 |
| `sal_` | 销售 |
| `dev_` / `dx_` | 设备 / 诊测 |
| `portal_` | 小程序 |
| `reg_` | 调理配置、权益、LLM 模型/提示词绑定 |
| `tn_` | 租户运行时 / 出站 |
| `sys_` | 系统（Migrations） |
| `ai_` | 仅在 Brain 库 |

Commerce（`mall_`）仍为规划，尚未收入本脚本。
