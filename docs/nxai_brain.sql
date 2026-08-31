/*
 Navicat Premium Data Transfer

 Source Server         : 本地sql
 Source Server Type    : MySQL
 Source Server Version : 50733
 Source Host           : localhost:3306
 Source Schema         : nxai_brain

 Target Server Type    : MySQL
 Target Server Version : 50733
 File Encoding         : 65001

 Date: 30/07/2026 09:51:19
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for ai_config_push_receipt
-- ----------------------------
DROP TABLE IF EXISTS `ai_config_push_receipt`;
CREATE TABLE `ai_config_push_receipt`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `receipttype` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=regulation_snapshot 2=device_registry',
  `snapshotid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '快照或请求 Id',
  `version` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `tenantid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `legacycustomerid` bigint(20) NULL DEFAULT NULL,
  `sourcehost` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `idempotencykey` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '幂等键 snapshotId:version 等',
  `httpstatus` int(11) NOT NULL DEFAULT 0,
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=accepted 2=rejected 3=duplicate',
  `errormessage` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `receivedat` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_ai_config_push_idempotency`(`idempotencykey`) USING BTREE,
  INDEX `ix_ai_config_push_snapshot`(`snapshotid`) USING BTREE,
  INDEX `ix_ai_config_push_tenant_time`(`tenantid`, `receivedat`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Config API 推送接收日志' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_config_push_receipt
-- ----------------------------

-- ----------------------------
-- Table structure for ai_device_registry
-- ----------------------------
DROP TABLE IF EXISTS `ai_device_registry`;
CREATE TABLE `ai_device_registry`  (
  `deviceid` bigint(20) NOT NULL COMMENT '设备 Id（全局唯一）',
  `tenantid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'central' COMMENT 'central | tenant-{code}',
  `tenantcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '租户编码',
  `legacycustomerid` bigint(20) NULL DEFAULT NULL COMMENT 'Legacy/商业客户 Id',
  `owneruserid` bigint(20) NULL DEFAULT NULL COMMENT 'Portal 拥有者（可空）',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '机型物料 Id',
  `serviceregionid` bigint(20) NULL DEFAULT NULL COMMENT '服务区域 Id',
  `tenantapibaseurl` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '私有化租户 Device API',
  `llmprofilecode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '绑定的 LLM 配置编码',
  `regulationsnapshotref` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '可选：固定快照 Id；空则按优先级动态选取',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=正常 2=停用',
  `registeredat` datetime(6) NULL DEFAULT NULL COMMENT '首次注册时间',
  `lastsyncedat` datetime(6) NULL DEFAULT NULL COMMENT '最近同步时间',
  `payloadjson` json NULL COMMENT '扩展上下文 JSON',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`deviceid`) USING BTREE,
  INDEX `ix_ai_device_registry_tenant`(`tenantid`) USING BTREE,
  INDEX `ix_ai_device_registry_customer`(`legacycustomerid`) USING BTREE,
  INDEX `ix_ai_device_registry_owner`(`owneruserid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'AI 大脑设备注册表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_device_registry
-- ----------------------------

-- ----------------------------
-- Table structure for ai_llm_profile
-- ----------------------------
DROP TABLE IF EXISTS `ai_llm_profile`;
CREATE TABLE `ai_llm_profile`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '配置编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '展示名称',
  `providercode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'openai/azure/deepseek 等',
  `modelname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '模型名',
  `endpoint` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'API 端点',
  `configjson` json NULL COMMENT 'temperature/max_tokens 等（密钥引用不含明文）',
  `secretref` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '密钥引用（Vault/KMS）',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=启用 2=停用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否默认 LLM',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_ai_llm_profile_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'AI 大脑 LLM 配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_llm_profile
-- ----------------------------
INSERT INTO `ai_llm_profile` VALUES (815380418030001, 'DefaultDistill', '默认蒸馏模型', 'openai-compatible', 'gpt-4o-mini', '', '{\"maxTokens\": 2048, \"temperature\": 0.3}', '', 1, 1, '占位；实施时替换 endpoint/secretref', 0, '2026-07-14 10:30:35.190949', 0, '2026-07-14 10:30:35.190949');

-- ----------------------------
-- Table structure for ai_regulation_active_index
-- ----------------------------
DROP TABLE IF EXISTS `ai_regulation_active_index`;
CREATE TABLE `ai_regulation_active_index`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `tenantid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `scopetype` int(11) NOT NULL DEFAULT 0 COMMENT '1=Global 2=Customer 3=Owner',
  `legacycustomerid` bigint(20) NULL DEFAULT NULL COMMENT 'Customer scope',
  `owneruserid` bigint(20) NULL DEFAULT NULL COMMENT 'Owner scope',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '机型；NULL 表示不限机型',
  `snapshotid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '→ ai_regulation_snapshot.snapshotid',
  `version` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `activatedat` datetime(6) NOT NULL COMMENT '生效时间',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_ai_regulation_active_scope`(`tenantid`, `scopetype`, `legacycustomerid`, `owneruserid`, `devicemodelmaterialid`) USING BTREE,
  INDEX `ix_ai_regulation_active_snapshot`(`snapshotid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理快照生效索引（解析优先级辅助）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_regulation_active_index
-- ----------------------------

-- ----------------------------
-- Table structure for ai_regulation_snapshot
-- ----------------------------
DROP TABLE IF EXISTS `ai_regulation_snapshot`;
CREATE TABLE `ai_regulation_snapshot`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `snapshotid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '快照 UUID',
  `version` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本号',
  `tenantid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'central | tenant-{code}',
  `tenantcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `scopetype` int(11) NOT NULL DEFAULT 0 COMMENT '1=Global 2=Customer 3=Owner（预留）',
  `legacycustomerid` bigint(20) NULL DEFAULT NULL COMMENT 'Customer scope 时必填',
  `owneruserid` bigint(20) NULL DEFAULT NULL COMMENT 'Owner scope 时必填',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '机型分支',
  `templateid` bigint(20) NULL DEFAULT NULL COMMENT '源模板 Id（审计用）',
  `templatecode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '源模板编码快照',
  `templatename` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '源模板名称快照',
  `payloadjson` json NOT NULL COMMENT 'RegulationSnapshot 完整 JSON',
  `checksum` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'payload 校验和',
  `publishedat` datetime(6) NOT NULL COMMENT '发布时间',
  `sourcehost` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '推送来源 Host',
  `isactive` tinyint(1) NOT NULL DEFAULT 1 COMMENT '是否可用于解析（旧版可置 0）',
  `supersededby` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '被哪个 snapshotId 替代',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_ai_regulation_snapshot_snapshotid`(`snapshotid`) USING BTREE,
  INDEX `ix_ai_regulation_snapshot_tenant_customer`(`tenantid`, `legacycustomerid`, `publishedat`) USING BTREE,
  INDEX `ix_ai_regulation_snapshot_scope`(`scopetype`, `legacycustomerid`, `devicemodelmaterialid`, `isactive`) USING BTREE,
  INDEX `ix_ai_regulation_snapshot_version`(`tenantid`, `legacycustomerid`, `version`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理方案快照（Brain Config Store）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_regulation_snapshot
-- ----------------------------

-- ----------------------------
-- Table structure for ai_tenant_heartbeat
-- ----------------------------
DROP TABLE IF EXISTS `ai_tenant_heartbeat`;
CREATE TABLE `ai_tenant_heartbeat`  (
  `tenantid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '租户 Id',
  `tenantcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `legacycustomerid` bigint(20) NULL DEFAULT NULL,
  `provisionversion` bigint(20) NOT NULL DEFAULT 0 COMMENT '租户上报的 Provision 版本',
  `regulationversion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '租户最新规则版本',
  `devicecount` int(11) NOT NULL DEFAULT 0 COMMENT '注册设备数',
  `lastseenat` datetime(6) NOT NULL COMMENT '最近心跳',
  `payloadjson` json NULL,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`tenantid`) USING BTREE,
  INDEX `ix_ai_tenant_heartbeat_customer`(`legacycustomerid`) USING BTREE,
  INDEX `ix_ai_tenant_heartbeat_seen`(`lastseenat`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '租户心跳与版本对账' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of ai_tenant_heartbeat
-- ----------------------------

SET FOREIGN_KEY_CHECKS = 1;
