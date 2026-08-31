/*
  AI 大脑 · Config Store（ai_*）
  独立库建议名：nxai_brain（与 ERP / Integration 业务库隔离）

  用途：
  - DeviceRegistry：deviceId → tenantId / customerId 上下文
  - RegulationSnapshot：客户/customer 发布的调理方案快照（只读 JSON）
  - LLM Profile：平台维护的大模型配置（Brain 推理用）
  - 推送幂等与审计

  Integration 服务不连接本库；仅 Brain 编排层读写。
  可重复执行
*/
SET NAMES utf8mb4;

-- ── 1. LLM 配置字典（平台维护，Provision 时可引用 code）──────────────────────
CREATE TABLE IF NOT EXISTS `ai_llm_profile` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `code`                  varchar(32)   NOT NULL COMMENT '配置编码',
  `name`                  varchar(64)   NOT NULL DEFAULT '' COMMENT '展示名称',
  `providercode`          varchar(32)   NOT NULL DEFAULT '' COMMENT 'openai/azure/deepseek 等',
  `modelname`             varchar(64)   NOT NULL DEFAULT '' COMMENT '模型名',
  `endpoint`              varchar(512)  NOT NULL DEFAULT '' COMMENT 'API 端点',
  `configjson`            json          NULL COMMENT 'temperature/max_tokens 等（密钥引用不含明文）',
  `secretref`             varchar(128)  NOT NULL DEFAULT '' COMMENT '密钥引用（Vault/KMS）',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=启用 2=停用',
  `isdefault`             tinyint(1)    NOT NULL DEFAULT 0 COMMENT '是否默认 LLM',
  `remark`                varchar(512)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_ai_llm_profile_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='AI 大脑 LLM 配置';

-- ── 2. 设备注册表（推理时按 deviceId 解析上下文）────────────────────────────
CREATE TABLE IF NOT EXISTS `ai_device_registry` (
  `deviceid`              bigint        NOT NULL COMMENT '设备 Id（全局唯一）',
  `tenantid`              varchar(64)   NOT NULL DEFAULT 'central' COMMENT 'central | tenant-{code}',
  `tenantcode`            varchar(32)   NOT NULL DEFAULT '' COMMENT '租户编码',
  `legacycustomerid`      bigint        NULL COMMENT 'Legacy/商业客户 Id',
  `owneruserid`           bigint        NULL COMMENT 'Portal 拥有者（可空）',
  `devicemodelmaterialid` bigint        NULL COMMENT '机型物料 Id',
  `serviceregionid`       bigint        NULL COMMENT '服务区域 Id',
  `tenantapibaseurl`      varchar(256)  NOT NULL DEFAULT '' COMMENT '私有化租户 Device API',
  `llmprofilecode`        varchar(32)   NOT NULL DEFAULT '' COMMENT '绑定的 LLM 配置编码',
  `regulationsnapshotref` varchar(64)   NOT NULL DEFAULT '' COMMENT '可选：固定快照 Id；空则按优先级动态选取',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=正常 2=停用',
  `registeredat`          datetime(6)   NULL COMMENT '首次注册时间',
  `lastsyncedat`          datetime(6)   NULL COMMENT '最近同步时间',
  `payloadjson`           json          NULL COMMENT '扩展上下文 JSON',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`deviceid`),
  KEY `ix_ai_device_registry_tenant` (`tenantid`),
  KEY `ix_ai_device_registry_customer` (`legacycustomerid`),
  KEY `ix_ai_device_registry_owner` (`owneruserid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='AI 大脑设备注册表';

-- ── 3. 调理方案快照（客户发布推送；Brain 推理只读）──────────────────────────
CREATE TABLE IF NOT EXISTS `ai_regulation_snapshot` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `snapshotid`            varchar(64)   NOT NULL COMMENT '快照 UUID',
  `version`               varchar(32)   NOT NULL DEFAULT '' COMMENT '版本号',
  `tenantid`              varchar(64)   NOT NULL DEFAULT '' COMMENT 'central | tenant-{code}',
  `tenantcode`            varchar(32)   NOT NULL DEFAULT '',
  `scopetype`             int           NOT NULL DEFAULT 0 COMMENT '1=Global 2=Customer 3=Owner（预留）',
  `legacycustomerid`      bigint        NULL COMMENT 'Customer scope 时必填',
  `owneruserid`           bigint        NULL COMMENT 'Owner scope 时必填',
  `devicemodelmaterialid` bigint        NULL COMMENT '机型分支',
  `templateid`            bigint        NULL COMMENT '源模板 Id（审计用）',
  `templatecode`          varchar(32)   NOT NULL DEFAULT '' COMMENT '源模板编码快照',
  `templatename`          varchar(128)  NOT NULL DEFAULT '' COMMENT '源模板名称快照',
  `payloadjson`           json          NOT NULL COMMENT 'RegulationSnapshot 完整 JSON',
  `checksum`              varchar(128)  NOT NULL DEFAULT '' COMMENT 'payload 校验和',
  `publishedat`           datetime(6)   NOT NULL COMMENT '发布时间',
  `sourcehost`            varchar(128)  NOT NULL DEFAULT '' COMMENT '推送来源 Host',
  `isactive`              tinyint(1)    NOT NULL DEFAULT 1 COMMENT '是否可用于解析（旧版可置 0）',
  `supersededby`          varchar(64)   NOT NULL DEFAULT '' COMMENT '被哪个 snapshotId 替代',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_ai_regulation_snapshot_snapshotid` (`snapshotid`),
  KEY `ix_ai_regulation_snapshot_tenant_customer` (`tenantid`, `legacycustomerid`, `publishedat`),
  KEY `ix_ai_regulation_snapshot_scope` (`scopetype`, `legacycustomerid`, `devicemodelmaterialid`, `isactive`),
  KEY `ix_ai_regulation_snapshot_version` (`tenantid`, `legacycustomerid`, `version`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理方案快照（Brain Config Store）';

-- ── 4. 当前生效快照索引（加速 deviceId/customerId 解析）────────────────────
CREATE TABLE IF NOT EXISTS `ai_regulation_active_index` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `tenantid`              varchar(64)   NOT NULL DEFAULT '',
  `scopetype`             int           NOT NULL DEFAULT 0 COMMENT '1=Global 2=Customer 3=Owner',
  `legacycustomerid`      bigint        NULL COMMENT 'Customer scope',
  `owneruserid`           bigint        NULL COMMENT 'Owner scope',
  `devicemodelmaterialid` bigint        NULL COMMENT '机型；NULL 表示不限机型',
  `snapshotid`            varchar(64)   NOT NULL DEFAULT '' COMMENT '→ ai_regulation_snapshot.snapshotid',
  `version`               varchar(32)   NOT NULL DEFAULT '',
  `activatedat`           datetime(6)   NOT NULL COMMENT '生效时间',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_ai_regulation_active_scope` (`tenantid`, `scopetype`, `legacycustomerid`, `owneruserid`, `devicemodelmaterialid`),
  KEY `ix_ai_regulation_active_snapshot` (`snapshotid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理快照生效索引（解析优先级辅助）';

-- ── 5. 快照推送接收日志（幂等：snapshotId + version）────────────────────────
CREATE TABLE IF NOT EXISTS `ai_config_push_receipt` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `receipttype`           tinyint       NOT NULL DEFAULT 1 COMMENT '1=regulation_snapshot 2=device_registry',
  `snapshotid`            varchar(64)   NOT NULL DEFAULT '' COMMENT '快照或请求 Id',
  `version`               varchar(32)   NOT NULL DEFAULT '',
  `tenantid`              varchar(64)   NOT NULL DEFAULT '',
  `legacycustomerid`      bigint        NULL,
  `sourcehost`            varchar(128)  NOT NULL DEFAULT '',
  `idempotencykey`        varchar(128)  NOT NULL DEFAULT '' COMMENT '幂等键 snapshotId:version 等',
  `httpstatus`            int           NOT NULL DEFAULT 0,
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=accepted 2=rejected 3=duplicate',
  `errormessage`          varchar(512)  NOT NULL DEFAULT '',
  `receivedat`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_ai_config_push_idempotency` (`idempotencykey`),
  KEY `ix_ai_config_push_snapshot` (`snapshotid`),
  KEY `ix_ai_config_push_tenant_time` (`tenantid`, `receivedat`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Config API 推送接收日志';

-- ── 6. 租户心跳 / 版本对账（可选）──────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `ai_tenant_heartbeat` (
  `tenantid`              varchar(64)   NOT NULL COMMENT '租户 Id',
  `tenantcode`            varchar(32)   NOT NULL DEFAULT '',
  `legacycustomerid`      bigint        NULL,
  `provisionversion`      bigint        NOT NULL DEFAULT 0 COMMENT '租户上报的 Provision 版本',
  `regulationversion`     varchar(32)   NOT NULL DEFAULT '' COMMENT '租户最新规则版本',
  `devicecount`           int           NOT NULL DEFAULT 0 COMMENT '注册设备数',
  `lastseenat`            datetime(6)   NOT NULL COMMENT '最近心跳',
  `payloadjson`           json          NULL,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`tenantid`),
  KEY `ix_ai_tenant_heartbeat_customer` (`legacycustomerid`),
  KEY `ix_ai_tenant_heartbeat_seen` (`lastseenat`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户心跳与版本对账';

-- ── 7. LLM 配置种子（示例，密钥由 secretref 管理）────────────────────────────
INSERT INTO `ai_llm_profile` (`id`, `code`, `name`, `providercode`, `modelname`, `endpoint`, `configjson`, `secretref`, `status`, `isdefault`, `remark`, `createby`, `modifyby`)
VALUES
  (815380418030001, 'DefaultDistill', '默认蒸馏模型', 'openai-compatible', 'gpt-4o-mini', '', '{"temperature":0.3,"maxTokens":2048}', '', 1, 1, '占位；实施时替换 endpoint/secretref', 0, 0)
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `modelname` = VALUES(`modelname`);
