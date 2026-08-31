/*
  NXAI 平台业务库 · V1.0（终态整合）
  建议库名：nxai（Central / ERP + Customer + Devices + Portal）
  约定：列名全小写；跨模块仅逻辑 Id 引用，不加外键；可重复执行。
  System（sys_*）表由 EF Migrations 管理，不在本脚本。

  安装：在空库执行本文件一次即可。
  历史碎片补丁已并入下方区块；请勿再单独执行旧版分脚本。
*/
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;


-- =============================================================================
-- SOURCE: masterdata.mysql.sql
-- =============================================================================
-- =============================================================================
-- NXAI MasterData — 表前缀 md_
-- 模块：NXAI.MasterData
-- =============================================================================

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE IF NOT EXISTS `md_unit` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(16) NOT NULL COMMENT '单位编码',
  `name` varchar(32) NOT NULL COMMENT '单位名称',
  `symbol` varchar(16) NOT NULL DEFAULT '' COMMENT '符号（如 pcs、kg）',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_unit_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='计量单位';

CREATE TABLE IF NOT EXISTS `md_material_category` (
  `id` bigint NOT NULL COMMENT '主键',
  `parentid` bigint NOT NULL DEFAULT 0 COMMENT '上级分类 Id（0 为一级）',
  `code` varchar(32) NOT NULL COMMENT '分类编码',
  `name` varchar(64) NOT NULL COMMENT '分类名称',
  `level` int NOT NULL DEFAULT 0 COMMENT '层级',
  `materialtype` int NULL COMMENT '限制物料类型（MaterialType，可选）',
  `ordinal` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_material_category_code` (`code`),
  KEY `ix_md_material_category_parentid` (`parentid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='物料分类';

CREATE TABLE IF NOT EXISTS `md_supplier` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '供应商编码',
  `name` varchar(128) NOT NULL COMMENT '供应商名称',
  `contactname` varchar(64) NOT NULL DEFAULT '' COMMENT '联系人',
  `mobile` varchar(20) NOT NULL DEFAULT '' COMMENT '联系电话',
  `email` varchar(64) NOT NULL DEFAULT '' COMMENT '邮箱',
  `address` varchar(256) NOT NULL DEFAULT '' COMMENT '地址',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_supplier_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='供应商';

CREATE TABLE IF NOT EXISTS `md_warehouse` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '仓库编码',
  `name` varchar(64) NOT NULL COMMENT '仓库名称',
  `address` varchar(256) NOT NULL DEFAULT '' COMMENT '地址',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_warehouse_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='仓库主档';

CREATE TABLE IF NOT EXISTS `md_material` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '物料编码',
  `name` varchar(128) NOT NULL COMMENT '物料名称',
  `shortname` varchar(64) NOT NULL DEFAULT '' COMMENT '简称',
  `materialtype` int NOT NULL COMMENT '物料类型（MaterialType）',
  `categoryid` bigint NOT NULL COMMENT '分类 Id',
  `spec` varchar(256) NOT NULL DEFAULT '' COMMENT '规格',
  `brand` varchar(64) NOT NULL DEFAULT '' COMMENT '品牌',
  `baseuomid` bigint NOT NULL COMMENT '基本单位 Id',
  `isbatchmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否批次管理',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理',
  `ispurchasable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可采购',
  `isproducible` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可生产',
  `isstockable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可库存',
  `issaleable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可销售',
  `defaultsupplierid` bigint NULL COMMENT '默认供应商 Id',
  `shelflifedays` int NULL COMMENT '保质期（天）',
  `safetystockqty` decimal(18,4) NULL COMMENT '安全库存参考值',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_material_code` (`code`),
  KEY `ix_md_material_categoryid` (`categoryid`),
  KEY `ix_md_material_materialtype` (`materialtype`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='物料主档';

CREATE TABLE IF NOT EXISTS `md_customer` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '客户编码',
  `name` varchar(128) NOT NULL COMMENT '显示名称',
  `customertype` tinyint NOT NULL DEFAULT 1 COMMENT '客户类型：1=B端 2=C端',
  `customerkind` tinyint NOT NULL DEFAULT 2 COMMENT '客户种类：1=代理 2=门店 3=企业 4=C端个人',
  `parentcustomerid` bigint NULL COMMENT '上级客户 Id',
  `mobile` varchar(20) NOT NULL DEFAULT '' COMMENT '手机号',
  `contactname` varchar(64) NOT NULL DEFAULT '' COMMENT '联系人',
  `email` varchar(64) NOT NULL DEFAULT '' COMMENT '邮箱',
  `regioncode` varchar(12) NOT NULL DEFAULT '' COMMENT '地区编码',
  `address` varchar(256) NOT NULL DEFAULT '' COMMENT '地址',
  `customerstatus` tinyint NOT NULL DEFAULT 1 COMMENT '状态：1=正常 2=休眠 3=冻结 4=关闭',
  `iscustomized` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否定制客户',
  `isprivatedeploy` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否私有化部署',
  `openapienabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否开放 API',
  `adminenabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否开通 Web 客户管理后台',
  `sourcetype` tinyint NOT NULL DEFAULT 1 COMMENT '来源：1=运营创建 2=激活创建 3=建单绑定 4=手工补录',
  `sourceref` varchar(64) NOT NULL DEFAULT '' COMMENT '来源单号/引用',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_customer_code` (`code`),
  KEY `ix_md_customer_parent` (`parentcustomerid`),
  KEY `ix_md_customer_mobile` (`mobile`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='商业客户（B/C、定制、私有化）· 见 customer-unified-model.md';

CREATE TABLE IF NOT EXISTS `reg_medical_dict` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '字典编码',
  `name` varchar(64) NOT NULL COMMENT '字典名称',
  `modality` varchar(16) NOT NULL DEFAULT '' COMMENT '诊测类型 tongue/face/pulse（必填）',
  `cardinality` int NOT NULL DEFAULT 1 COMMENT '1=单值 2=多值',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_medical_dict_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='医疗业务字典';

CREATE TABLE IF NOT EXISTS `reg_medical_dict_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `dictcode` varchar(32) NOT NULL COMMENT '字典编码',
  `label` varchar(64) NOT NULL COMMENT '显示标签',
  `value` varchar(64) NOT NULL COMMENT '值',
  `tagtype` varchar(32) NOT NULL DEFAULT '' COMMENT '标签样式',
  `ordinal` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_medical_dict_item_dict_value` (`dictcode`, `value`),
  KEY `ix_reg_medical_dict_item_dictcode` (`dictcode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='医疗业务字典项';

CREATE TABLE IF NOT EXISTS `reg_output_channel` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '维度编码',
  `name` varchar(64) NOT NULL COMMENT '显示名称',
  `itemtype` int NOT NULL COMMENT 'RegulationTemplateItemType',
  `customerid` bigint NULL COMMENT '客户 Id；NULL=平台默认',
  `sortno` int NOT NULL DEFAULT 10 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_output_channel_scope_code` (`customerid`, `code`),
  UNIQUE KEY `uk_reg_output_channel_scope_itemtype` (`customerid`, `itemtype`),
  KEY `ix_reg_output_channel_customer` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐输出维度';

CREATE TABLE IF NOT EXISTS `reg_diagnosis_match_dimension` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '维度编码',
  `name` varchar(64) NOT NULL COMMENT '维度名称',
  `dictcode` varchar(32) NOT NULL DEFAULT '' COMMENT '关联医疗字典编码',
  `reportfieldkey` varchar(64) NOT NULL DEFAULT '' COMMENT 'AI 报告字段键',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_diagnosis_match_dimension_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='诊断匹配维度';

CREATE TABLE IF NOT EXISTS `reg_diagnosis_match_dimension_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `matchdimensionid` bigint NOT NULL COMMENT '诊断匹配维度 Id',
  `code` varchar(32) NOT NULL COMMENT '子项编码',
  `name` varchar(64) NOT NULL COMMENT '子项名称',
  `matchvalue` varchar(64) NOT NULL DEFAULT '' COMMENT '匹配值',
  `matchlabel` varchar(64) NOT NULL DEFAULT '' COMMENT '显示名',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_diagnosis_match_dimension_item_code` (`code`),
  KEY `ix_reg_diagnosis_match_dimension_item_dimensionid` (`matchdimensionid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='诊断匹配维度子项';

CREATE TABLE IF NOT EXISTS `reg_template` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '模板编码',
  `name` varchar(128) NOT NULL COMMENT '模板名称',
  `scopetype` int NOT NULL COMMENT '作用域（RegulationTemplateScopeType：Global/Customer）',
  `customerid` bigint NULL COMMENT 'Legacy 客户 Id（ScopeType=Customer 时必填）',
  `devicemodelmaterialid` bigint NULL COMMENT '设备型号物料 Id',
  `matchdimensionid` bigint NOT NULL COMMENT '主匹配维度 Id',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否平台兜底模板',
  `version` varchar(16) NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL COMMENT '生效开始时间',
  `effectiveto` datetime(6) NULL COMMENT '生效结束时间',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_template_code` (`code`),
  KEY `ix_reg_template_matchdimensionid` (`matchdimensionid`),
  KEY `ix_reg_template_customerid` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理方案主模板';

CREATE TABLE IF NOT EXISTS `reg_template_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `templateid` bigint NOT NULL COMMENT '主模板 Id',
  `dimensionitemid` bigint NOT NULL COMMENT '平台维度子项 Id',
  `itemtype` int NOT NULL COMMENT '输出类型（RegulationTemplateItemType）',
  `title` varchar(128) NOT NULL DEFAULT '' COMMENT '输出标题',
  `content` varchar(4000) NOT NULL DEFAULT '' COMMENT '预设内容',
  `presetjson` mediumtext NOT NULL COMMENT '结构化预设 JSON（含产品池）',
  `relatedmaterialid` bigint NULL COMMENT '关联物料 Id',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  KEY `ix_reg_template_item_templateid` (`templateid`),
  KEY `ix_reg_template_item_dimensionitemid` (`dimensionitemid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理方案模板输出项';

CREATE TABLE IF NOT EXISTS `md_service_region` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(16) NOT NULL COMMENT '区域编码',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '区域名称',
  `apibaseurl` varchar(256) NOT NULL DEFAULT '' COMMENT 'Device/API Host',
  `portalbaseurl` varchar(256) NOT NULL DEFAULT '' COMMENT 'Portal/H5 Host',
  `appuiprofile` varchar(4000) NOT NULL DEFAULT '' COMMENT 'App UI JSON',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否默认区域',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_service_region_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='服务区域';

-- -----------------------------------------------------------------------------
-- 算法 / ASR 配置（Console 维护，Device/Portal 按服务区域解析）
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `md_algorithm_provider` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT 'Provider 编码',
  `name` varchar(128) NOT NULL DEFAULT '' COMMENT '展示名称',
  `modality` int NOT NULL COMMENT '诊测模态（AlgorithmModality）',
  `endpoint` varchar(512) NOT NULL DEFAULT '' COMMENT '算法服务 URL',
  `configjson` varchar(4000) NOT NULL DEFAULT '' COMMENT '超时/重试/headers 等',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_algorithm_provider_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='算法 Provider';

CREATE TABLE IF NOT EXISTS `md_algorithm_config` (
  `id` bigint NOT NULL COMMENT '主键',
  `serviceregionid` bigint NOT NULL COMMENT '服务区域 Id（→ md_service_region）',
  `modality` int NOT NULL COMMENT '诊测模态',
  `algorithmproviderid` bigint NOT NULL COMMENT 'Provider Id',
  `providercode` varchar(32) NOT NULL DEFAULT '' COMMENT 'Provider 编码快照',
  `providername` varchar(128) NOT NULL DEFAULT '' COMMENT 'Provider 名称快照',
  `endpoint` varchar(512) NOT NULL DEFAULT '' COMMENT 'Endpoint 快照',
  `configjson` varchar(4000) NOT NULL DEFAULT '' COMMENT '配置快照',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '同区域同模态仅一条 Active',
  `effectivefrom` datetime(6) NULL COMMENT '生效开始',
  `effectiveto` datetime(6) NULL COMMENT '生效结束',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_md_algorithm_config_region_modality` (`serviceregionid`, `modality`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='算法切换配置';

CREATE TABLE IF NOT EXISTS `md_asr_config` (
  `id` bigint NOT NULL COMMENT '主键',
  `serviceregionid` bigint NOT NULL COMMENT '服务区域 Id',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '配置名称',
  `wssurl` varchar(512) NOT NULL DEFAULT '' COMMENT 'ASR WSS 地址',
  `httpendpoint` varchar(512) NOT NULL DEFAULT '' COMMENT 'HTTP 校验/回调地址',
  `configjson` varchar(4000) NOT NULL DEFAULT '' COMMENT '扩展配置 JSON',
  `isactive` tinyint(1) NOT NULL DEFAULT 1 COMMENT '该区域启用配置',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_md_asr_config_region` (`serviceregionid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='ASR API 配置';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: product.mysql.sql
-- =============================================================================
-- =============================================================================
-- NXAI Product — 表前缀 pd_
-- 模块：NXAI.Product
-- 前置：masterdata.mysql.sql
-- =============================================================================

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE IF NOT EXISTS `pd_product` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '产品编码',
  `name` varchar(128) NOT NULL DEFAULT '' COMMENT '产品名称',
  `supplysource` int NOT NULL COMMENT '供应来源（ProductSupplySource）',
  `baseuomid` bigint NOT NULL COMMENT '基本单位 Id（→ md_unit）',
  `defaultsupplierid` bigint NULL COMMENT '默认供应商 Id（→ md_supplier）',
  `ispurchasable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可采购',
  `isproducible` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可生产',
  `isstockable` tinyint(1) NOT NULL DEFAULT 1 COMMENT '可库存',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理（可库存成品 SN）',
  `issaleable` tinyint(1) NOT NULL DEFAULT 1 COMMENT '可销售',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_pd_product_code` (`code`),
  KEY `ix_pd_product_supplysource` (`supplysource`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='产品主档';

CREATE TABLE IF NOT EXISTS `pd_bom` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT 'BOM 编码',
  `name` varchar(128) NOT NULL DEFAULT '' COMMENT 'BOM 名称',
  `version` varchar(16) NOT NULL DEFAULT '' COMMENT '版本',
  `bomtype` int NOT NULL COMMENT 'BOM 类型（BomType：Manufacturing / SalesKit）',
  `outputproductid` bigint NULL COMMENT '生产BOM=目标成品；销售套装=可选主品',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否默认版本',
  `effectivefrom` datetime(6) NULL COMMENT '生效开始',
  `effectiveto` datetime(6) NULL COMMENT '生效结束',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_pd_bom_code` (`code`),
  KEY `ix_pd_bom_outputproductid` (`outputproductid`),
  KEY `ix_pd_bom_bomtype` (`bomtype`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='BOM 头';

CREATE TABLE IF NOT EXISTS `pd_bom_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `bomid` bigint NOT NULL COMMENT 'BOM 头 Id',
  `linetype` int NOT NULL COMMENT '行类型（BomLineType）',
  `materialid` bigint NULL COMMENT '物料 Id（→ md_material）',
  `productid` bigint NULL COMMENT '子产品 Id（→ pd_product）',
  `qty` decimal(18,4) NOT NULL COMMENT '用量',
  `uomid` bigint NOT NULL COMMENT '单位 Id（→ md_unit）',
  `lossrate` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '损耗率',
  `isoptional` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否可选',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  KEY `ix_pd_bom_line_bomid` (`bomid`),
  KEY `ix_pd_bom_line_materialid` (`materialid`),
  KEY `ix_pd_bom_line_productid` (`productid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='BOM 明细';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: supplychain.mysql.sql
-- =============================================================================
-- =============================================================================
-- NXAI SupplyChain — 表前缀 sc_
-- 模块：NXAI.SupplyChain
-- 前置：masterdata.mysql.sql、product.mysql.sql
-- =============================================================================

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- -----------------------------------------------------------------------------
-- 采购
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `sc_purchase_order` (
  `id` bigint NOT NULL COMMENT '主键',
  `orderno` varchar(32) NOT NULL COMMENT '采购单号',
  `idempotencykey` varchar(64) NOT NULL COMMENT '创建幂等键',
  `supplierid` bigint NOT NULL COMMENT '供应商 Id（→ md_supplier）',
  `purchasecategory` int NOT NULL DEFAULT 1 COMMENT '采购分类（PurchaseCategory）',
  `orderdate` datetime(6) NOT NULL COMMENT '订单日期',
  `expecteddate` datetime(6) NULL COMMENT '预计到货日期',
  `status` int NOT NULL COMMENT '状态（PurchaseOrderStatus）',
  `totalamount` decimal(18,4) NULL COMMENT '总金额',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `rowversion` timestamp(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6) COMMENT '并发令牌',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_purchase_order_orderno` (`orderno`),
  UNIQUE KEY `uk_sc_purchase_order_idempotencykey` (`idempotencykey`),
  KEY `ix_sc_purchase_order_supplierid_status` (`supplierid`, `status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='采购订单';

CREATE TABLE IF NOT EXISTS `sc_purchase_order_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `purchaseorderid` bigint NOT NULL COMMENT '采购单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `linetype` int NOT NULL DEFAULT 1 COMMENT '行类型（PurchaseOrderLineType）',
  `materialid` bigint NULL COMMENT '物料 Id（→ md_material）',
  `productid` bigint NULL COMMENT '产品 Id（→ pd_product）',
  `qty` decimal(18,4) NOT NULL COMMENT '订购数量',
  `receivedqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '累计已入库数量',
  `uomid` bigint NOT NULL COMMENT '单位 Id（→ md_unit）',
  `unitprice` decimal(18,4) NULL COMMENT '单价',
  `idempotencykey` varchar(64) NULL COMMENT '行级幂等键',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `rowversion` timestamp(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6) COMMENT '并发令牌',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_purchase_order_line_po_lineno` (`purchaseorderid`, `lineno`),
  UNIQUE KEY `uk_sc_purchase_order_line_po_idempotencykey` (`purchaseorderid`, `idempotencykey`),
  KEY `ix_sc_purchase_order_line_purchaseorderid` (`purchaseorderid`),
  KEY `ix_sc_purchase_order_line_po_linetype_material` (`purchaseorderid`, `linetype`, `materialid`),
  KEY `ix_sc_purchase_order_line_po_linetype_product` (`purchaseorderid`, `linetype`, `productid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='采购订单行';

CREATE TABLE IF NOT EXISTS `sc_purchase_return` (
  `id` bigint NOT NULL COMMENT '主键',
  `returnno` varchar(32) NOT NULL COMMENT '退货单号',
  `purchaseorderid` bigint NOT NULL COMMENT '采购单 Id',
  `supplierid` bigint NOT NULL COMMENT '供应商 Id',
  `warehouseid` bigint NOT NULL COMMENT '退货仓库',
  `status` int NOT NULL COMMENT '1=Draft 2=Posted',
  `returndate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_purchase_return_returnno` (`returnno`),
  KEY `ix_sc_purchase_return_purchaseorderid` (`purchaseorderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='采购退货单';

CREATE TABLE IF NOT EXISTS `sc_purchase_return_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `purchasereturnid` bigint NOT NULL COMMENT '退货单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `purchaseorderlineid` bigint NOT NULL COMMENT '采购行 Id',
  `materialid` bigint NULL COMMENT '物料 Id',
  `productid` bigint NULL COMMENT '成品 Id',
  `qty` decimal(18,4) NOT NULL COMMENT '退货数量',
  `uomid` bigint NOT NULL COMMENT '单位',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_purchase_return_line_return_lineno` (`purchasereturnid`, `lineno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='采购退货行';

CREATE TABLE IF NOT EXISTS `sc_purchase_return_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `purchasereturnid` bigint NOT NULL COMMENT '退货单 Id',
  `purchasereturnlineid` bigint NOT NULL COMMENT '退货行 Id',
  `materialid` bigint NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) NOT NULL COMMENT '序列号',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_purchase_return_serial_mat_sn` (`materialid`, `serialno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='采购退货序列号';

-- -----------------------------------------------------------------------------
-- 入库
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `sc_stock_inbound` (
  `id` bigint NOT NULL COMMENT '主键',
  `inboundno` varchar(32) NOT NULL COMMENT '入库单号',
  `inboundtype` int NOT NULL COMMENT '入库类型（StockInboundType）',
  `status` int NOT NULL COMMENT '状态（StockInboundStatus）',
  `warehouseid` bigint NOT NULL COMMENT '入库仓库（→ md_warehouse）',
  `supplierid` bigint NULL COMMENT '供应商 Id（采购入库）',
  `purchaseorderid` bigint NULL COMMENT '采购订单 Id（采购入库时必填，应用层校验）',
  `workorderid` bigint NULL COMMENT '生产工单 Id（生产入库）',
  `inbounddate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_stock_inbound_inboundno` (`inboundno`),
  KEY `ix_sc_stock_inbound_type_status` (`inboundtype`, `status`),
  KEY `ix_sc_stock_inbound_warehouseid` (`warehouseid`),
  KEY `ix_sc_stock_inbound_purchaseorderid` (`purchaseorderid`),
  KEY `ix_sc_stock_inbound_workorderid` (`workorderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='入库单（采购入库 / 生产入库）';

CREATE TABLE IF NOT EXISTS `sc_stock_inbound_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `stockinboundid` bigint NOT NULL COMMENT '入库单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `linetype` int NOT NULL DEFAULT 1 COMMENT '1=物料 2=成品',
  `materialid` bigint NULL COMMENT '物料 Id',
  `productid` bigint NULL COMMENT '产品 Id',
  `qty` decimal(18,4) NOT NULL COMMENT '入库数量',
  `uomid` bigint NOT NULL COMMENT '单位 Id',
  `sourcepurchaseorderlineid` bigint NULL COMMENT '来源采购订单行 Id',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  KEY `ix_sc_stock_inbound_line_stockinboundid` (`stockinboundid`),
  KEY `ix_sc_stock_inbound_line_materialid` (`materialid`),
  KEY `ix_sc_stock_inbound_line_productid` (`productid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='入库单行';

CREATE TABLE IF NOT EXISTS `sc_stock_inbound_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `stockinboundid` bigint NOT NULL COMMENT '入库单 Id',
  `materialid` bigint NULL COMMENT '物料 Id（与 productid 二选一，IsSerialManaged）',
  `productid` bigint NULL COMMENT '成品 Id（与 materialid 二选一，可库存成品 SN）',
  `serialno` varchar(64) NOT NULL COMMENT '序列号',
  `warehouseid` bigint NOT NULL COMMENT '入库仓库',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_stock_inbound_serial_material_serial` (`materialid`, `serialno`),
  UNIQUE KEY `uk_sc_stock_inbound_serial_product_serial` (`productid`, `serialno`),
  KEY `ix_sc_stock_inbound_serial_stockinboundid` (`stockinboundid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='入库序列号（一物一码）';

-- -----------------------------------------------------------------------------
-- 库存
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `sc_inventory_balance` (
  `id` bigint NOT NULL COMMENT '主键',
  `warehouseid` bigint NOT NULL COMMENT '仓库 Id',
  `materialid` bigint NULL COMMENT '物料 Id',
  `productid` bigint NULL COMMENT '产品 Id',
  `qtyonhand` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '现存数量',
  `qtyreserved` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '预留数量',
  `version` int NOT NULL DEFAULT 0 COMMENT '乐观锁版本',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_inventory_balance_wh_material` (`warehouseid`, `materialid`),
  UNIQUE KEY `uk_sc_inventory_balance_wh_product` (`warehouseid`, `productid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='数量库存账';

CREATE TABLE IF NOT EXISTS `sc_inventory_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `materialid` bigint NULL COMMENT '物料 Id（与 productid 二选一）',
  `productid` bigint NULL COMMENT '成品 Id（产品 SN）',
  `serialno` varchar(64) NOT NULL COMMENT '序列号',
  `warehouseid` bigint NOT NULL COMMENT '当前所在仓库',
  `status` int NOT NULL COMMENT '状态（InventorySerialStatus）',
  `stockinboundid` bigint NULL COMMENT '首次入库单 Id',
  `workorderid` bigint NULL COMMENT '关联生产工单 Id',
  `productunitid` bigint NULL COMMENT '生产 Unit Id（→ mfg_product_unit）',
  `lasttransactionid` bigint NULL COMMENT '最近库存流水 Id',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_inventory_serial_material_serial` (`materialid`, `serialno`),
  UNIQUE KEY `uk_sc_inventory_serial_product_serial` (`productid`, `serialno`),
  KEY `ix_sc_inventory_serial_warehouseid_status` (`warehouseid`, `status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='序列号库存档案';

CREATE TABLE IF NOT EXISTS `sc_stock_transaction` (
  `id` bigint NOT NULL COMMENT '主键',
  `transactionno` varchar(32) NULL COMMENT '流水号（可选）',
  `warehouseid` bigint NOT NULL COMMENT '仓库 Id',
  `materialid` bigint NULL COMMENT '物料 Id',
  `productid` bigint NULL COMMENT '产品 Id',
  `transactiontype` int NOT NULL COMMENT '方向（StockTransactionType）',
  `biztype` int NOT NULL COMMENT '业务类型（StockBizType 1-6）',
  `bizdocid` bigint NOT NULL COMMENT '来源单据 Id',
  `bizdoclineid` bigint NULL COMMENT '来源单据行 Id',
  `qty` decimal(18,4) NOT NULL COMMENT '变动数量',
  `serialno` varchar(64) NULL COMMENT '序列号',
  `beforeqty` decimal(18,4) NULL COMMENT '变动前数量快照',
  `afterqty` decimal(18,4) NULL COMMENT '变动后数量快照',
  `transactiontime` datetime(6) NOT NULL COMMENT '业务时间',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  KEY `ix_sc_stock_transaction_material_wh_time` (`materialid`, `warehouseid`, `transactiontime`),
  KEY `ix_sc_stock_transaction_productid` (`productid`),
  KEY `ix_sc_stock_transaction_biz` (`biztype`, `bizdocid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='库存流水';

-- -----------------------------------------------------------------------------
-- 生产退料：已迁至 manufacturing.mysql.sql（mfg_material_return*）
-- 若环境仍使用 sc_material_return*，请执行数据迁移后删除旧表。
-- -----------------------------------------------------------------------------

-- -----------------------------------------------------------------------------
-- 销售出库（实物执行，订单头在 Sales 域）
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `sc_stock_outbound` (
  `id` bigint NOT NULL COMMENT '主键',
  `outboundno` varchar(32) NOT NULL COMMENT '出库单号',
  `outboundtype` int NOT NULL COMMENT '1=Sales',
  `status` int NOT NULL COMMENT '1=Draft 2=Posted 3=Voided',
  `warehouseid` bigint NOT NULL COMMENT '仓库 Id',
  `salesorderid` bigint NULL COMMENT '销售单 Id（→ sal_sales_order）',
  `customerid` bigint NULL COMMENT '商业客户 Id（→ md_customer）',
  `salesorderno` varchar(32) NOT NULL DEFAULT '' COMMENT '销售单号快照',
  `channeltype` int NOT NULL DEFAULT 1 COMMENT '渠道类型快照',
  `channelsource` varchar(64) NOT NULL DEFAULT '' COMMENT '渠道来源快照',
  `externalorderno` varchar(64) NOT NULL DEFAULT '' COMMENT '外部单号快照',
  `deliverymode` int NOT NULL DEFAULT 1 COMMENT '1=快递 2=非快递',
  `consigneename` varchar(64) NOT NULL DEFAULT '' COMMENT '收货人快照',
  `consigneemobile` varchar(20) NOT NULL DEFAULT '' COMMENT '收货手机快照',
  `consigneeregioncode` varchar(12) NOT NULL DEFAULT '' COMMENT '省市区快照',
  `consigneeaddress` varchar(256) NOT NULL DEFAULT '' COMMENT '收货地址快照',
  `outbounddate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_stock_outbound_outboundno` (`outboundno`),
  KEY `ix_sc_stock_outbound_salesorderid` (`salesorderid`),
  KEY `ix_sc_stock_outbound_customerid` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='出库单';

CREATE TABLE IF NOT EXISTS `sc_stock_outbound_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `stockoutboundid` bigint NOT NULL COMMENT '出库单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `salesorderlineid` bigint NULL COMMENT '销售行 Id（→ sal_sales_order_line）',
  `salesorderkitid` bigint NULL COMMENT '销售套装行 Id（→ sal_sales_order_kit）',
  `saleskitbomcode` varchar(32) NOT NULL DEFAULT '' COMMENT '销售套装编码快照',
  `saleskitbomname` varchar(128) NOT NULL DEFAULT '' COMMENT '销售套装名称快照',
  `productid` bigint NOT NULL COMMENT '成品 Id（→ pd_product）',
  `productcode` varchar(32) NOT NULL DEFAULT '' COMMENT '产品编码快照',
  `productname` varchar(128) NOT NULL DEFAULT '' COMMENT '产品名称快照',
  `qty` decimal(18,4) NOT NULL COMMENT '出库数量',
  `kitqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '套装数量快照',
  `uomid` bigint NOT NULL COMMENT '单位 Id（→ md_unit）',
  `uomsymbol` varchar(16) NOT NULL DEFAULT '' COMMENT '单位符号快照',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理快照',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_sc_stock_outbound_line_outboundid` (`stockoutboundid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='出库单行';

CREATE TABLE IF NOT EXISTS `sc_stock_outbound_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `stockoutboundid` bigint NOT NULL COMMENT '出库单 Id',
  `stockoutboundlineid` bigint NOT NULL COMMENT '出库行 Id',
  `productid` bigint NOT NULL COMMENT '成品 Id',
  `serialno` varchar(64) NOT NULL COMMENT '产品 SN',
  `inventoryserialid` bigint NULL COMMENT '→ sc_inventory_serial',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sc_stock_outbound_serial_prod_sn` (`productid`, `serialno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='出库产品 SN';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: manufacturing.mysql.sql
-- =============================================================================
-- =============================================================================
-- NXAI Manufacturing — 表前缀 mfg_
-- 模块：NXAI.Manufacturing
-- 前置：masterdata.mysql.sql、product.mysql.sql、supplychain.mysql.sql
-- =============================================================================

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- -----------------------------------------------------------------------------
-- 工单 / 领料 / 完工
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `mfg_work_order` (
  `id` bigint NOT NULL COMMENT '主键',
  `workorderno` varchar(32) NOT NULL COMMENT '工单号',
  `status` int NOT NULL COMMENT '状态（WorkOrderStatus）',
  `finishedproductid` bigint NOT NULL COMMENT '生产成品 Id（→ pd_product）',
  `bomid` bigint NOT NULL COMMENT '生产 BOM Id（→ pd_bom）',
  `plannedqty` decimal(18,4) NOT NULL COMMENT '计划产量',
  `completedqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '已完工入库累计数量',
  `issuewarehouseid` bigint NOT NULL COMMENT '默认领料仓库',
  `receiptwarehouseid` bigint NOT NULL COMMENT '默认成品入库仓库',
  `plannedstartdate` datetime(6) NULL COMMENT '计划开工日期',
  `plannedenddate` datetime(6) NULL COMMENT '计划完工日期',
  `actualstarttime` datetime(6) NULL COMMENT '实际开工时间',
  `actualendtime` datetime(6) NULL COMMENT '实际完工时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_work_order_workorderno` (`workorderno`),
  KEY `ix_mfg_work_order_status_finishedproductid` (`status`, `finishedproductid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产工单';

CREATE TABLE IF NOT EXISTS `mfg_work_order_issue` (
  `id` bigint NOT NULL COMMENT '主键',
  `issueno` varchar(32) NOT NULL COMMENT '领料单号',
  `workorderid` bigint NOT NULL COMMENT '生产工单 Id',
  `status` int NOT NULL COMMENT '状态（WorkOrderIssueStatus）',
  `warehouseid` bigint NOT NULL COMMENT '发料仓库',
  `issuedate` datetime(6) NOT NULL COMMENT '领料日期',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_work_order_issue_issueno` (`issueno`),
  KEY `ix_mfg_work_order_issue_workorderid` (`workorderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产领料单';

CREATE TABLE IF NOT EXISTS `mfg_work_order_issue_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `workorderissueid` bigint NOT NULL COMMENT '领料单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `materialid` bigint NOT NULL COMMENT '物料 Id（BOM 子件）',
  `bomlineid` bigint NULL COMMENT 'BOM 明细行 Id（→ pd_bom_line）',
  `requiredqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '应领数量',
  `issuedqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '实领数量',
  `uomid` bigint NOT NULL COMMENT '单位 Id',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_work_order_issue_line_issue_lineno` (`workorderissueid`, `lineno`),
  KEY `ix_mfg_work_order_issue_line_workorderissueid` (`workorderissueid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产领料单行（数量）';

CREATE TABLE IF NOT EXISTS `mfg_work_order_issue_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `workorderissueid` bigint NOT NULL COMMENT '领料单 Id',
  `workorderissuelineid` bigint NULL COMMENT '领料行 Id',
  `materialid` bigint NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) NOT NULL COMMENT '序列号',
  `inventoryserialid` bigint NULL COMMENT '序列号库存档案 Id（→ sc_inventory_serial）',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  KEY `ix_mfg_work_order_issue_serial_issueid` (`workorderissueid`),
  KEY `ix_mfg_work_order_issue_serial_material_serial` (`materialid`, `serialno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产领料序列号';

-- -----------------------------------------------------------------------------
-- 生产退料
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `mfg_material_return` (
  `id` bigint NOT NULL COMMENT '主键',
  `returnno` varchar(32) NOT NULL COMMENT '退料单号',
  `workorderid` bigint NOT NULL COMMENT '工单 Id',
  `workorderissueid` bigint NULL COMMENT '原领料单 Id',
  `warehouseid` bigint NOT NULL COMMENT '退入仓库',
  `status` int NOT NULL COMMENT '1=Draft 2=Posted',
  `returndate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_material_return_returnno` (`returnno`),
  KEY `ix_mfg_material_return_workorderid` (`workorderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产退料单';

CREATE TABLE IF NOT EXISTS `mfg_material_return_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `materialreturnid` bigint NOT NULL COMMENT '退料单 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `materialid` bigint NOT NULL COMMENT '物料 Id',
  `qty` decimal(18,4) NOT NULL COMMENT '退料数量',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_material_return_line_return_lineno` (`materialreturnid`, `lineno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产退料行';

CREATE TABLE IF NOT EXISTS `mfg_material_return_serial` (
  `id` bigint NOT NULL COMMENT '主键',
  `materialreturnid` bigint NOT NULL COMMENT '退料单 Id',
  `materialreturnlineid` bigint NOT NULL COMMENT '退料行 Id',
  `materialid` bigint NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) NOT NULL COMMENT '序列号',
  `inventoryserialid` bigint NULL COMMENT '→ sc_inventory_serial',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产退料序列号';

CREATE TABLE IF NOT EXISTS `mfg_work_order_receipt` (
  `id` bigint NOT NULL COMMENT '主键',
  `receiptno` varchar(32) NOT NULL COMMENT '完工单号',
  `workorderid` bigint NOT NULL COMMENT '生产工单 Id',
  `warehouseid` bigint NOT NULL COMMENT '成品入库仓库',
  `receiptqty` decimal(18,4) NOT NULL COMMENT '本次完工数量',
  `receiptdate` datetime(6) NOT NULL COMMENT '完工日期',
  `stockinboundid` bigint NULL COMMENT '过账后关联 sc_stock_inbound',
  `status` int NOT NULL COMMENT '状态（WorkOrderReceiptStatus）',
  `postedtime` datetime(6) NULL COMMENT '过账时间',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_work_order_receipt_receiptno` (`receiptno`),
  KEY `ix_mfg_work_order_receipt_workorderid` (`workorderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产完工入库单';

-- -----------------------------------------------------------------------------
-- 产线 Unit（单台追溯）
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `mfg_product_unit` (
  `id` bigint NOT NULL COMMENT '主键',
  `workorderid` bigint NOT NULL COMMENT '工单 Id',
  `productid` bigint NOT NULL COMMENT '成品 Id（→ pd_product）',
  `bomid` bigint NOT NULL COMMENT '生产 BOM Id（→ pd_bom）',
  `productsn` varchar(64) NULL COMMENT '产品 SN（封盖时系统生成）',
  `lifecyclestatus` int NOT NULL COMMENT 'ProductUnitLifecycleStatus',
  `hardwareprofilejson` json NULL COMMENT '麦克风/扬声器/电量等手选能力',
  `testpassedtime` datetime(6) NULL COMMENT '末次测试通过时间',
  `sealedtime` datetime(6) NULL COMMENT '封盖时间',
  `stockinboundid` bigint NULL COMMENT '成品入库单 Id',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_mfg_product_unit_productsn` (`productsn`),
  KEY `ix_mfg_product_unit_workorderid_status` (`workorderid`, `lifecyclestatus`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='生产单元（单台）';

CREATE TABLE IF NOT EXISTS `mfg_product_unit_component` (
  `id` bigint NOT NULL COMMENT '主键',
  `productunitid` bigint NOT NULL COMMENT 'Unit Id',
  `bomlineid` bigint NULL COMMENT 'BOM 行 Id（→ pd_bom_line）',
  `componenttype` int NOT NULL COMMENT '1=Mainboard 2=Sensor（遗留，新数据可为 0）',
  `materialid` bigint NOT NULL COMMENT '物料 Id',
  `componentsn` varchar(64) NOT NULL COMMENT '物料 SN',
  `inventoryserialid` bigint NULL COMMENT '→ sc_inventory_serial',
  `isactive` tinyint(1) NOT NULL DEFAULT 1 COMMENT '换件后旧记录 false',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_mfg_product_unit_component_unitid` (`productunitid`),
  KEY `ix_mfg_product_unit_component_sn` (`materialid`, `componentsn`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Unit 关键件绑定';

CREATE TABLE IF NOT EXISTS `mfg_product_unit_test` (
  `id` bigint NOT NULL COMMENT '主键',
  `productunitid` bigint NOT NULL COMMENT 'Unit Id',
  `testround` int NOT NULL COMMENT '测试轮次',
  `passed` tinyint(1) NOT NULL COMMENT '是否通过',
  `failreason` varchar(512) NOT NULL DEFAULT '' COMMENT '失败原因',
  `testedtime` datetime(6) NOT NULL COMMENT '测试时间',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_mfg_product_unit_test_unitid` (`productunitid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Unit 测试记录';

CREATE TABLE IF NOT EXISTS `mfg_product_unit_rework` (
  `id` bigint NOT NULL COMMENT '主键',
  `productunitid` bigint NOT NULL COMMENT 'Unit Id',
  `componenttype` int NOT NULL COMMENT '更换部件类型',
  `oldcomponentsn` varchar(64) NOT NULL COMMENT '旧 SN',
  `newcomponentsn` varchar(64) NOT NULL COMMENT '新 SN',
  `materialreturnid` bigint NULL COMMENT '生产退料单 Id',
  `reason` varchar(512) NOT NULL DEFAULT '' COMMENT '换件原因',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_mfg_product_unit_rework_unitid` (`productunitid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Unit 换件记录';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: sales.mysql.sql
-- =============================================================================
-- =============================================================================
-- NXAI Sales — 表前缀 sal_
-- 模块：NXAI.Sales
-- 前置：masterdata.mysql.sql、product.mysql.sql
-- 说明：销售订单为商业承诺；实物出库见 supplychain.mysql.sql（sc_stock_outbound）
-- =============================================================================

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE IF NOT EXISTS `sal_sales_order` (
  `id` bigint NOT NULL COMMENT '主键',
  `orderno` varchar(32) NOT NULL COMMENT '销售单号',
  `idempotencykey` varchar(64) NOT NULL COMMENT '幂等键',
  `serviceregionid` bigint NOT NULL COMMENT '服务区域 Id（→ md_service_region）',
  `customerid` bigint NULL COMMENT '商业客户 Id（→ md_customer）',
  `orderdate` datetime(6) NOT NULL COMMENT '订单日期',
  `status` int NOT NULL COMMENT 'SalesOrderStatus',
  `channeltype` int NOT NULL DEFAULT 1 COMMENT '渠道类型：1=线下 2=电商 3=小程序 4=代理',
  `channelsource` varchar(64) NOT NULL DEFAULT '' COMMENT '渠道来源（门店/店铺编码）',
  `externalorderno` varchar(64) NOT NULL DEFAULT '' COMMENT '外部平台订单号',
  `deliverymode` int NOT NULL DEFAULT 1 COMMENT '1=快递 2=非快递/自提',
  `consigneename` varchar(64) NOT NULL DEFAULT '' COMMENT '收货人',
  `consigneemobile` varchar(20) NOT NULL DEFAULT '' COMMENT '收货手机',
  `consigneeregioncode` varchar(12) NOT NULL DEFAULT '' COMMENT '省市区编码',
  `consigneeaddress` varchar(256) NOT NULL DEFAULT '' COMMENT '收货地址',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `currency` varchar(8) NOT NULL DEFAULT 'CNY' COMMENT '币种',
  `totalamount` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '订单金额合计',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sal_sales_order_orderno` (`orderno`),
  UNIQUE KEY `uk_sal_sales_order_idempotencykey` (`idempotencykey`),
  KEY `ix_sal_sales_order_serviceregionid` (`serviceregionid`),
  KEY `ix_sal_sales_order_customerid` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='销售订单';

CREATE TABLE IF NOT EXISTS `sal_sales_order_kit` (
  `id` bigint NOT NULL COMMENT '主键',
  `salesorderid` bigint NOT NULL COMMENT '销售单 Id',
  `kitlineno` int NOT NULL COMMENT '套装行号',
  `saleskitbomid` bigint NOT NULL COMMENT '销售套装 BOM Id',
  `kitqty` decimal(18,4) NOT NULL COMMENT '套装数量',
  `saleskitbomcode` varchar(32) NOT NULL DEFAULT '' COMMENT '套装编码快照',
  `saleskitbomname` varchar(128) NOT NULL DEFAULT '' COMMENT '套装名称快照',
  `saleskitbomversion` varchar(16) NOT NULL DEFAULT '' COMMENT '套装版本快照',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sal_sales_order_kit_so_lineno` (`salesorderid`, `kitlineno`),
  KEY `ix_sal_sales_order_kit_bomid` (`saleskitbomid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='销售订单套装行';

CREATE TABLE IF NOT EXISTS `sal_sales_order_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `salesorderid` bigint NOT NULL COMMENT '销售单 Id',
  `salesorderkitid` bigint NULL COMMENT '来源套装行 Id',
  `bomlineid` bigint NULL COMMENT '来源 BOM 明细 Id',
  `lineno` int NOT NULL COMMENT '行号',
  `productid` bigint NOT NULL COMMENT '成品 Id（→ pd_product）',
  `productcode` varchar(32) NOT NULL DEFAULT '' COMMENT '产品编码快照',
  `productname` varchar(128) NOT NULL DEFAULT '' COMMENT '产品名称快照',
  `qty` decimal(18,4) NOT NULL COMMENT '数量',
  `uomid` bigint NOT NULL COMMENT '单位',
  `uomsymbol` varchar(16) NOT NULL DEFAULT '' COMMENT '单位符号快照',
  `uomname` varchar(64) NOT NULL DEFAULT '' COMMENT '单位名称快照',
  `unitprice` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '成交单价',
  `lineamount` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '行金额',
  `shippedqty` decimal(18,4) NOT NULL DEFAULT 0 COMMENT '已出库数量',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_sal_sales_order_line_so_lineno` (`salesorderid`, `lineno`),
  KEY `ix_sal_sales_order_line_kit` (`salesorderkitid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='销售订单行';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: devices.mysql.sql
-- =============================================================================
/*
  NXAI.Devices — 设备档案（dev_device）
  实体：NXAI.Devices.Domain.Aggregates.Device : EfFullAuditEntity
  前置：product / manufacturing / supplychain（逻辑 Id 引用，无物理外键）
*/
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE IF NOT EXISTS `dev_device` (
  `id`                    BIGINT        NOT NULL COMMENT '雪花 Id',
  `productsn`             VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '成品 SN',
  `androidmainboardsn`    VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '安卓主板 SN',
  `pulsemainboardsn`      VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '脉诊主板 SN',
  `productid`             BIGINT        NOT NULL COMMENT '成品 Id（→ pd_product）',
  `productunitid`         BIGINT        NULL COMMENT '生产 Unit Id（→ mfg_product_unit）',
  `stockinboundid`        BIGINT        NULL COMMENT '生产入库单 Id（→ sc_stock_inbound）',
  `hardwareprofilejson`   VARCHAR(4000) NOT NULL DEFAULT '{}' COMMENT '硬件能力快照 JSON',
  `usageenabled`          TINYINT(1)    NOT NULL DEFAULT 0 COMMENT '是否已开启使用',
  `usageenabledat`        DATETIME(6)   NULL COMMENT '开启使用时间',
  `stockoutboundid`       BIGINT        NULL COMMENT '销售出库单 Id（→ sc_stock_outbound）',
  `activated`             TINYINT(1)    NOT NULL DEFAULT 0 COMMENT '是否已客户激活',
  `activatedat`           DATETIME(6)   NULL COMMENT '客户激活时间',
  `serviceregionid`       BIGINT        NULL COMMENT '服务区域 Id（→ md_service_region）',
  `customerid`            BIGINT        NULL COMMENT '商业客户 Id（→ md_customer）',
  `legacycustomerid`      BIGINT        NULL COMMENT 'Legacy B 端客户 Id（→ md_customer，过渡）',
  `devicestatus`          INT           NOT NULL DEFAULT 1 COMMENT '设备状态',
  `authtoken`             VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '设备登录 Token',
  `remark`                VARCHAR(256)  NOT NULL DEFAULT '' COMMENT '备注',
  `createby`              BIGINT        NOT NULL DEFAULT 0,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              BIGINT        NOT NULL DEFAULT 0,
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_dev_device_productsn` (`productsn`),
  UNIQUE KEY `uk_dev_device_boards` (`androidmainboardsn`, `pulsemainboardsn`),
  KEY `ix_dev_device_serviceregion` (`serviceregionid`),
  KEY `ix_dev_device_legacycustomerid` (`legacycustomerid`),
  KEY `ix_dev_device_usageenabled` (`usageenabled`, `devicestatus`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='设备档案';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: devices_domain.mysql.sql
-- =============================================================================
/*
  =============================================================================
  NXAI.Devices 域 — 一键建表（MySQL 8+）
  =============================================================================

  对齐 EntityInfo 已映射实体：
    dev_device              ← Device
    dev_patient             ← Patient
    dx_diagnosis_route      ← DiagnosisRoute（PK 列 routeid）
    dx_tongue_diagnosis     ← TongueDiagnosis
    dx_face_diagnosis       ← FaceDiagnosis
    dx_face_diagnosis_subject ← FaceDiagnosisSubject
    dx_pulse_diagnosis      ← PulseDiagnosis

  约定：
    - 列名全小写（EF UseLowerCaseNamingConvention）
    - 无物理外键，仅逻辑 Id 引用
    - 诊测 status：0=草稿 2=成功 3=失败 101=识别中

  可选 P2+：face_diagnosis_distill.mysql.sql

  用法：
    mysql -u root -p nxai < docs/sql/devices_domain.mysql.sql
  =============================================================================
*/
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- dev_device
CREATE TABLE IF NOT EXISTS `dev_device` (
  `id`                    BIGINT        NOT NULL COMMENT '雪花 Id',
  `productsn`             VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '成品 SN',
  `androidmainboardsn`    VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '安卓主板 SN',
  `pulsemainboardsn`      VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '脉诊主板 SN',
  `productid`             BIGINT        NOT NULL COMMENT '成品 Id',
  `productunitid`         BIGINT        NULL,
  `stockinboundid`        BIGINT        NULL,
  `hardwareprofilejson`   VARCHAR(4000) NOT NULL DEFAULT '{}',
  `usageenabled`          TINYINT(1)    NOT NULL DEFAULT 0,
  `usageenabledat`        DATETIME(6)   NULL,
  `stockoutboundid`       BIGINT        NULL,
  `activated`             TINYINT(1)    NOT NULL DEFAULT 0,
  `activatedat`           DATETIME(6)   NULL,
  `serviceregionid`       BIGINT        NULL,
  `legacycustomerid`      BIGINT        NULL COMMENT 'Legacy B 端客户 Id',
  `devicestatus`          INT           NOT NULL DEFAULT 1,
  `authtoken`             VARCHAR(64)   NOT NULL DEFAULT '',
  `remark`                VARCHAR(256)  NOT NULL DEFAULT '',
  `createby`              BIGINT        NOT NULL DEFAULT 0,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              BIGINT        NOT NULL DEFAULT 0,
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_dev_device_productsn` (`productsn`),
  UNIQUE KEY `uk_dev_device_boards` (`androidmainboardsn`, `pulsemainboardsn`),
  KEY `ix_dev_device_serviceregion` (`serviceregionid`),
  KEY `ix_dev_device_legacycustomerid` (`legacycustomerid`),
  KEY `ix_dev_device_usageenabled` (`usageenabled`, `devicestatus`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='设备档案';

-- dev_patient
CREATE TABLE IF NOT EXISTS `dev_patient` (
  `id`           BIGINT       NOT NULL,
  `patientname`  VARCHAR(64)  NOT NULL DEFAULT '',
  `gender`       VARCHAR(16)  NOT NULL DEFAULT '',
  `age`          INT          NULL,
  `deviceid`     BIGINT       NOT NULL,
  `createby`     BIGINT       NOT NULL DEFAULT 0,
  `createtime`   DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`     BIGINT       NOT NULL DEFAULT 0,
  `modifytime`   DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_dev_patient_deviceid` (`deviceid`, `createtime` DESC)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='就诊人';

-- dx_diagnosis_route
CREATE TABLE IF NOT EXISTS `dx_diagnosis_route` (
  `routeid`               BIGINT        NOT NULL,
  `modality`              VARCHAR(16)   NOT NULL,
  `storage`               INT           NOT NULL DEFAULT 1,
  `newid`                 BIGINT        NULL,
  `deviceid`              BIGINT        NULL,
  `algorithm`             VARCHAR(64)   NULL,
  `status`                INT           NULL,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  `legacyidbigint`        BIGINT        NULL,
  `legacyidvarchar`       VARCHAR(64)   NULL,
  `legacyschema`          VARCHAR(64)   NULL,
  `vendorrecordid`        VARCHAR(64)   NULL,
  `title`                 VARCHAR(256)  NULL,
  `healthscore`           DECIMAL(10,2) NULL,
  PRIMARY KEY (`routeid`),
  UNIQUE KEY `uk_dx_diagnosis_route_newid` (`newid`),
  KEY `ix_dx_diagnosis_route_device` (`deviceid`, `createtime` DESC),
  KEY `ix_dx_diagnosis_route_modality_status` (`modality`, `status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='诊测查询路由';

-- dx_tongue_diagnosis
CREATE TABLE IF NOT EXISTS `dx_tongue_diagnosis` (
  `id`                    BIGINT        NOT NULL,
  `deviceid`              BIGINT        NOT NULL,
  `serviceregionid`       BIGINT        NOT NULL,
  `serviceregionname`     VARCHAR(128)  NOT NULL DEFAULT '',
  `algorithmid`           BIGINT        NOT NULL,
  `status`                INT           NOT NULL DEFAULT 0,
  `patientid`             BIGINT        NOT NULL,
  `bodypartid`            BIGINT        NOT NULL,
  `imagefront`            VARCHAR(512)  NOT NULL,
  `imagebottom`           VARCHAR(512)  NOT NULL DEFAULT '',
  `platformid`            VARCHAR(64)   NOT NULL DEFAULT '',
  `platformstatus`        VARCHAR(32)   NOT NULL DEFAULT '',
  `failreason`            VARCHAR(512)  NOT NULL DEFAULT '',
  `reportrawjson`         MEDIUMTEXT    NULL,
  `remark`                VARCHAR(256)  NOT NULL DEFAULT '',
  `completedat`           DATETIME(6)   NULL,
  `createby`              BIGINT        NOT NULL DEFAULT 0,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              BIGINT        NOT NULL DEFAULT 0,
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_dx_tongue_diagnosis_device` (`deviceid`, `createtime` DESC),
  KEY `ix_dx_tongue_diagnosis_patient` (`patientid`),
  KEY `ix_dx_tongue_diagnosis_status` (`status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='舌诊主记录';

-- dx_face_diagnosis
CREATE TABLE IF NOT EXISTS `dx_face_diagnosis` (
  `id`                    BIGINT        NOT NULL,
  `deviceid`              BIGINT        NOT NULL,
  `serviceregionid`       BIGINT        NOT NULL,
  `serviceregionname`     VARCHAR(128)  NOT NULL DEFAULT '',
  `algorithmid`           BIGINT        NOT NULL,
  `status`                INT           NOT NULL DEFAULT 0,
  `patientid`             BIGINT        NOT NULL,
  `bodypartid`            BIGINT        NOT NULL,
  `imagefront`            VARCHAR(512)  NOT NULL,
  `imageleft`             VARCHAR(512)  NOT NULL DEFAULT '',
  `imageright`            VARCHAR(512)  NOT NULL DEFAULT '',
  `platformid`            VARCHAR(64)   NOT NULL DEFAULT '',
  `platformstatus`        VARCHAR(32)   NOT NULL DEFAULT '',
  `failreason`            VARCHAR(512)  NOT NULL DEFAULT '',
  `reportrawjson`         MEDIUMTEXT    NULL,
  `remark`                VARCHAR(256)  NOT NULL DEFAULT '',
  `completedat`           DATETIME(6)   NULL,
  `createby`              BIGINT        NOT NULL DEFAULT 0,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              BIGINT        NOT NULL DEFAULT 0,
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_dx_face_diagnosis_device` (`deviceid`, `createtime` DESC),
  KEY `ix_dx_face_diagnosis_patient` (`patientid`),
  KEY `ix_dx_face_diagnosis_status` (`status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='面诊主记录';

-- dx_face_diagnosis_subject
CREATE TABLE IF NOT EXISTS `dx_face_diagnosis_subject` (
  `id`                    BIGINT        NOT NULL,
  `faceid`                BIGINT        NOT NULL,
  `sortorder`             INT           NOT NULL DEFAULT 0,
  `subjectid`             VARCHAR(64)   NOT NULL DEFAULT '',
  `subjecttitle`          VARCHAR(512)  NOT NULL DEFAULT '',
  `subjecttype`           INT           NOT NULL DEFAULT 1,
  `answertext`            VARCHAR(512)  NOT NULL DEFAULT '',
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_dx_face_subject_face` (`faceid`),
  KEY `ix_dx_face_subject_face_sort` (`faceid`, `sortorder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='面诊答题';

-- dx_pulse_diagnosis
CREATE TABLE IF NOT EXISTS `dx_pulse_diagnosis` (
  `id`                    BIGINT        NOT NULL,
  `deviceid`              BIGINT        NOT NULL,
  `serviceregionid`       BIGINT        NOT NULL,
  `serviceregionname`     VARCHAR(128)  NOT NULL DEFAULT '',
  `algorithmid`           BIGINT        NOT NULL,
  `status`                INT           NOT NULL DEFAULT 0,
  `patientid`             BIGINT        NOT NULL,
  `bodypartid`            BIGINT        NOT NULL,
  `pulsepayloadjson`      MEDIUMTEXT    NOT NULL,
  `pulseleftjson`         MEDIUMTEXT    NULL,
  `pulserightjson`        MEDIUMTEXT    NULL,
  `platformid`            VARCHAR(64)   NOT NULL DEFAULT '',
  `platformstatus`        VARCHAR(32)   NOT NULL DEFAULT '',
  `failreason`            VARCHAR(512)  NOT NULL DEFAULT '',
  `reportrawjson`         MEDIUMTEXT    NULL,
  `remark`                VARCHAR(256)  NOT NULL DEFAULT '',
  `completedat`           DATETIME(6)   NULL,
  `createby`              BIGINT        NOT NULL DEFAULT 0,
  `createtime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              BIGINT        NOT NULL DEFAULT 0,
  `modifytime`            DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_dx_pulse_diagnosis_device` (`deviceid`, `createtime` DESC),
  KEY `ix_dx_pulse_diagnosis_patient` (`patientid`),
  KEY `ix_dx_pulse_diagnosis_status` (`status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='脉诊主记录';

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: face_diagnosis_distill.mysql.sql
-- =============================================================================
/*
  NXAI.Devices — 面诊蒸馏子表（P2+ 预留）
  域模型：FaceConstitution / FaceAdvice 等（当前 EF 未映射，报告仍写 dx_face_diagnosis.reportrawjson）

  前置：face_diagnosis.mysql.sql
  约定：faceid = dx_face_diagnosis.id
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `dx_face_constitution` (
  `id`                    BIGINT        NOT NULL COMMENT '雪花 Id',
  `faceid`                BIGINT        NOT NULL COMMENT '面诊主记录 Id',
  `code`                  VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '体质编码',
  `name`                  VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '体质名称',
  `level`                 VARCHAR(32)   NOT NULL DEFAULT '' COMMENT '等级',
  `score`                 DECIMAL(10,2) NOT NULL DEFAULT 0 COMMENT '评分',
  `features`              MEDIUMTEXT    NULL COMMENT '特征',
  `commondiseases`        MEDIUMTEXT    NULL COMMENT '常见病',
  `conditioning`          MEDIUMTEXT    NULL COMMENT '调理建议摘要',
  `sortorder`             INT           NOT NULL DEFAULT 0 COMMENT '排序',
  PRIMARY KEY (`id`),
  KEY `ix_dx_face_constitution_face` (`faceid`, `sortorder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='面诊体质（P2+）';

CREATE TABLE IF NOT EXISTS `dx_face_advice` (
  `id`                    BIGINT        NOT NULL COMMENT '雪花 Id',
  `faceid`                BIGINT        NOT NULL COMMENT '面诊主记录 Id',
  `bucket`                VARCHAR(32)   NOT NULL COMMENT 'diet|exercise|sleep|emotion|...',
  `title`                 VARCHAR(256)  NOT NULL DEFAULT '' COMMENT '标题',
  `content`               MEDIUMTEXT    NOT NULL COMMENT '内容',
  `kind`                  VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '细分类',
  `sort`                  INT           NOT NULL DEFAULT 0 COMMENT '排序',
  PRIMARY KEY (`id`),
  KEY `ix_dx_face_advice_face_bucket` (`faceid`, `bucket`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='面诊调理建议（P2+）';


-- =============================================================================
-- SOURCE: portal.mysql.sql
-- =============================================================================
/*
  NXAI.Portal — 数字平台小程序（表前缀 portal_）
  模块：NXAI.Portal（规划 D1）
  前置：masterdata.mysql.sql · product.mysql.sql · devices.mysql.sql
  设计说明：docs/portal-data-model.md

  约定：
  - 拥有者 portal_user · 检测者 portal_subject 分表；同一人通过 portal_subject.portaluserid 关联
  - V1/V2：产品能力见 portal_product_profile；拥有者账户档位见 portal_user.originportalgeneration
  - 设备激活写 dev_device.owneruserid；代际快照见 portal_device_activation
  - 跨模块逻辑 Id，不加物理外键
*/
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- -----------------------------------------------------------------------------
-- 1. 设备拥有者（小程序登录主体 · 谁激活谁拥有）
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `portal_user` (
  `id`                      BIGINT        NOT NULL COMMENT '雪花 Id',
  `mobile`                  VARCHAR(20)   NOT NULL DEFAULT '' COMMENT '手机号（业务唯一，可空串占位待绑）',
  `nickname`                VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '昵称',
  `avatarurl`               VARCHAR(512)  NOT NULL DEFAULT '' COMMENT '头像 URL',
  `gender`                  TINYINT       NOT NULL DEFAULT 0 COMMENT '性别：0=未知 1=男 2=女',
  `wxopenid`                VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '微信 OpenId（小程序）',
  `wxunionid`               VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '微信 UnionId（跨端统一，优先唯一）',
  `userstatus`              TINYINT       NOT NULL DEFAULT 1 COMMENT '状态：1=正常 2=冻结 3=注销',
  `originportalgeneration`  TINYINT       NOT NULL DEFAULT 2 COMMENT '账户注册代际：1=V1(第一代迁移/注册) 2=V2(第二代原生)',
  `ownerprofilejson`        VARCHAR(2000) NOT NULL DEFAULT '{}' COMMENT '拥有者扩展属性 JSON（UI偏好、运营标签等，非功能开关主来源）',
  `legacycustomerid`        BIGINT        NULL COMMENT 'Legacy 迁移对照（→ md_customer.id，过渡字段，可空）',
  `firstactivateddeviceid`  BIGINT        NULL COMMENT '首次激活设备 Id（→ dev_device.id）',
  `firstactivatedat`        DATETIME(6)   NULL COMMENT '首次激活时间',
  `registrationsource`      TINYINT       NOT NULL DEFAULT 1 COMMENT '注册来源：1=小程序微信 2=Legacy迁移 3=运营补录',
  `lastlogintime`           DATETIME(6)   NULL COMMENT '最近登录时间',
  `remark`                  VARCHAR(512)  NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted`               TINYINT(1)    NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby`                BIGINT        NOT NULL DEFAULT 0,
  `createtime`              DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`                BIGINT        NOT NULL DEFAULT 0,
  `modifytime`              DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_portal_user_wxunionid` (`wxunionid`),
  KEY `ix_portal_user_wxopenid` (`wxopenid`),
  KEY `ix_portal_user_mobile` (`mobile`),
  KEY `ix_portal_user_legacycustomerid` (`legacycustomerid`),
  KEY `ix_portal_user_originportalgeneration` (`originportalgeneration`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='小程序设备拥有者';

-- -----------------------------------------------------------------------------
-- 2. 检测者 / 使用者（报告主体 · 与拥有者分权限）
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `portal_subject` (
  `id`                BIGINT        NOT NULL COMMENT '雪花 Id',
  `subjectname`       VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '姓名/称呼',
  `gender`            TINYINT       NOT NULL DEFAULT 0 COMMENT '性别：0=未知 1=男 2=女',
  `birthday`          DATE          NULL COMMENT '出生日期',
  `mobile`            VARCHAR(20)   NOT NULL DEFAULT '' COMMENT '手机号（可选）',
  `idcardhash`        VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '证件号哈希（可选，不落明文）',
  `portaluserid`      BIGINT        NULL COMMENT '关联拥有者（同一人兼 Owner 时填写 → portal_user.id）',
  `wxopenid`          VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '微信 OpenId（扫码看报告时可选绑定）',
  `subjectstatus`     TINYINT       NOT NULL DEFAULT 1 COMMENT '状态：1=正常 2=冻结 3=归档',
  `sourcetype`        TINYINT       NOT NULL DEFAULT 1 COMMENT '来源：1=拥有者建档 2=扫码自助 3=设备端创建 4=Legacy迁移',
  `sourceref`         VARCHAR(64)   NOT NULL DEFAULT '' COMMENT '来源引用（设备Id/会话Id等）',
  `remark`            VARCHAR(512)  NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted`         TINYINT(1)    NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby`          BIGINT        NOT NULL DEFAULT 0,
  `createtime`        DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`          BIGINT        NOT NULL DEFAULT 0,
  `modifytime`        DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_portal_subject_portaluserid` (`portaluserid`),
  KEY `ix_portal_subject_mobile` (`mobile`),
  KEY `ix_portal_subject_wxopenid` (`wxopenid`),
  KEY `ix_portal_subject_sourcetype` (`sourcetype`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='小程序检测者/使用者';

-- -----------------------------------------------------------------------------
-- 3. 检测者与设备侧就诊人映射（Portal Subject ↔ dev_patient）
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `portal_subject_patient` (
  `id`              BIGINT        NOT NULL COMMENT '雪花 Id',
  `portalsubjectid` BIGINT        NOT NULL COMMENT '→ portal_subject.id',
  `deviceid`        BIGINT        NOT NULL COMMENT '→ dev_device.id',
  `patientid`       BIGINT        NOT NULL COMMENT '→ dev_patient.id',
  `isprimary`       TINYINT(1)    NOT NULL DEFAULT 1 COMMENT '是否该设备上的主映射',
  `createtime`      DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_portal_subject_patient_device` (`portalsubjectid`, `deviceid`, `patientid`),
  KEY `ix_portal_subject_patient_patientid` (`patientid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='检测者与设备就诊人映射';

-- -----------------------------------------------------------------------------
-- 4. 产品小程序代际与能力（V1 / V2 功能矩阵 · 按产品而非按人）
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `portal_product_profile` (
  `id`                  BIGINT        NOT NULL COMMENT '雪花 Id',
  `productid`           BIGINT        NOT NULL COMMENT '→ pd_product.id',
  `portalgeneration`    TINYINT       NOT NULL DEFAULT 1 COMMENT '小程序代际：1=V1 2=V2',
  `capabilitiesjson`    VARCHAR(4000) NOT NULL DEFAULT '[]' COMMENT '能力码列表 JSON 数组，见 portal-data-model.md',
  `minmpversion`        VARCHAR(16)   NOT NULL DEFAULT '' COMMENT '最低小程序版本（可选）',
  `portaluijson`        VARCHAR(2000) NOT NULL DEFAULT '{}' COMMENT 'UI 配置 JSON（Tab、入口开关等）',
  `status`              TINYINT(1)    NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark`              VARCHAR(512)  NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted`           TINYINT(1)    NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby`            BIGINT        NOT NULL DEFAULT 0,
  `createtime`          DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`            BIGINT        NOT NULL DEFAULT 0,
  `modifytime`          DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_portal_product_profile_productid` (`productid`),
  KEY `ix_portal_product_profile_generation` (`portalgeneration`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='产品小程序代际与能力配置';

-- -----------------------------------------------------------------------------
-- 5. 设备激活记录（拥有关系审计 · 激活时代际快照）
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `portal_device_activation` (
  `id`                      BIGINT        NOT NULL COMMENT '雪花 Id',
  `deviceid`                BIGINT        NOT NULL COMMENT '→ dev_device.id',
  `portaluserid`            BIGINT        NOT NULL COMMENT '→ portal_user.id',
  `productid`               BIGINT        NOT NULL COMMENT '激活时产品 Id 快照',
  `portalgeneration`        TINYINT       NOT NULL DEFAULT 1 COMMENT '激活时代际快照：1=V1 2=V2',
  `activationchannel`       TINYINT       NOT NULL DEFAULT 1 COMMENT '渠道：1=小程序蓝牙 2=小程序扫码 3=Legacy迁移 4=运营代激活',
  `activatedat`             DATETIME(6)   NOT NULL COMMENT '激活时间',
  `releasedat`              DATETIME(6)   NULL COMMENT '解绑/转让时间（可空）',
  `releasereason`           VARCHAR(256)  NOT NULL DEFAULT '' COMMENT '解绑原因',
  `isactive`                TINYINT(1)    NOT NULL DEFAULT 1 COMMENT '是否当前有效拥有关系',
  `createtime`              DATETIME(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_portal_device_activation_device_active` (`deviceid`, `isactive`),
  KEY `ix_portal_device_activation_user` (`portaluserid`, `isactive`),
  KEY `ix_portal_device_activation_activatedat` (`activatedat` DESC)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='设备激活与拥有关系记录';

-- -----------------------------------------------------------------------------
-- 6. dev_device 扩展：新轨拥有者
-- -----------------------------------------------------------------------------
-- 若列已存在请跳过对应语句
SET @db := DATABASE();

SET @sql := IF(
  (SELECT COUNT(*) FROM information_schema.COLUMNS
   WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'dev_device' AND COLUMN_NAME = 'owneruserid') = 0,
  'ALTER TABLE `dev_device` ADD COLUMN `owneruserid` BIGINT NULL COMMENT ''小程序拥有者 Id（→ portal_user.id）'' AFTER `legacycustomerid`',
  'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql := IF(
  (SELECT COUNT(*) FROM information_schema.COLUMNS
   WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'dev_device' AND COLUMN_NAME = 'ownerportalgeneration') = 0,
  'ALTER TABLE `dev_device` ADD COLUMN `ownerportalgeneration` TINYINT NULL COMMENT ''当前拥有者激活时代际：1=V1 2=V2'' AFTER `owneruserid`',
  'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql := IF(
  (SELECT COUNT(*) FROM information_schema.STATISTICS
   WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'dev_device' AND INDEX_NAME = 'ix_dev_device_owneruserid') = 0,
  'ALTER TABLE `dev_device` ADD KEY `ix_dev_device_owneruserid` (`owneruserid`)',
  'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- dev_patient 可选扩展：关联 Portal 检测者
SET @sql := IF(
  (SELECT COUNT(*) FROM information_schema.COLUMNS
   WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'dev_patient' AND COLUMN_NAME = 'portalsubjectid') = 0,
  'ALTER TABLE `dev_patient` ADD COLUMN `portalsubjectid` BIGINT NULL COMMENT ''Portal 检测者 Id（→ portal_subject.id）'' AFTER `deviceid`',
  'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql := IF(
  (SELECT COUNT(*) FROM information_schema.STATISTICS
   WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'dev_patient' AND INDEX_NAME = 'ix_dev_patient_portalsubjectid') = 0,
  'ALTER TABLE `dev_patient` ADD KEY `ix_dev_patient_portalsubjectid` (`portalsubjectid`)',
  'SELECT 1');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET FOREIGN_KEY_CHECKS = 1;


-- =============================================================================
-- SOURCE: customer_unified_model.mysql.sql
-- =============================================================================
/*
  统一客户模型 — 主表开关 + 扩展表
  见 docs/customer-unified-model.md v1.1
  可重复执行
*/
SET NAMES utf8mb4;

-- ── 1. md_customer：仅开关/状态 ─────────────────────────────────────────
SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'iscustomized'), 'SELECT 1', 'ALTER TABLE `md_customer` ADD COLUMN `iscustomized` tinyint(1) NOT NULL DEFAULT 0 COMMENT ''是否定制客户'' AFTER `customerstatus`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'isprivatedeploy'), 'SELECT 1', 'ALTER TABLE `md_customer` ADD COLUMN `isprivatedeploy` tinyint(1) NOT NULL DEFAULT 0 COMMENT ''是否私有化部署'' AFTER `iscustomized`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'openapienabled'), 'SELECT 1', 'ALTER TABLE `md_customer` ADD COLUMN `openapienabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT ''是否开放 API'' AFTER `isprivatedeploy`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'adminenabled'), 'SELECT 1', 'ALTER TABLE `md_customer` ADD COLUMN `adminenabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT ''是否开通 Web 客户管理后台'' AFTER `openapienabled`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 若曾误加 v1.0 列，可按需手工 DROP（脚本不自动删列，避免丢数据）
-- deploymentmode, apionly, privateapibaseurl

-- ── 2. 私有化扩展（1:1）──────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_private_deploy` (
  `customerid`            bigint        NOT NULL COMMENT '→ md_customer.id',
  `apibaseurl`            varchar(256)  NOT NULL DEFAULT '' COMMENT '客户侧业务 API 根地址',
  `serverhost`            varchar(128)  NOT NULL DEFAULT '' COMMENT '部署服务器主机',
  `serverport`            int           NULL COMMENT '部署端口',
  `provisionapikeyhash`   varchar(128)  NOT NULL DEFAULT '' COMMENT 'Provision/AI Config 鉴权密钥哈希',
  `dbsecretref`           varchar(128)  NOT NULL DEFAULT '' COMMENT '数据库连接密钥引用',
  `syncstatus`            tinyint       NOT NULL DEFAULT 0 COMMENT '0=未知 1=正常 2=失败',
  `lastsynctime`          datetime(6)   NULL COMMENT '最近快照同步时间',
  `configjson`            json          NULL COMMENT '其它部署参数',
  `remark`                varchar(512)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`customerid`),
  KEY `ix_md_customer_private_deploy_sync` (`syncstatus`, `lastsynctime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户私有化部署扩展（主表 isprivatedeploy=1）';

-- ── 3. API 密钥（1:N）────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_api_key` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL COMMENT '→ md_customer.id',
  `keyprefix`             varchar(16)   NOT NULL DEFAULT '' COMMENT '密钥可读前缀',
  `keyhash`               varchar(128)  NOT NULL DEFAULT '' COMMENT '密钥哈希',
  `allowedmodalities`     varchar(256)  NOT NULL DEFAULT '' COMMENT '允许模态 JSON 或位图字符串',
  `dailylimit`            int           NOT NULL DEFAULT 0 COMMENT '日调用上限，0=不限',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=启用 2=停用',
  `expiretime`            datetime(6)   NULL COMMENT '过期时间',
  `remark`                varchar(256)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_md_customer_api_key_customerid` (`customerid`),
  KEY `ix_md_customer_api_key_prefix` (`keyprefix`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户 API 密钥（主表 openapienabled=1）';

-- ── 4. API 调用记录（1:N，预留）──────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_api_call_log` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL,
  `apikeyid`              bigint        NULL COMMENT '→ md_customer_api_key.id',
  `requestid`             varchar(64)   NOT NULL DEFAULT '' COMMENT '链路 Id',
  `apipath`               varchar(128)  NOT NULL DEFAULT '',
  `modality`              varchar(32)   NOT NULL DEFAULT '',
  `httpstatus`            int           NOT NULL DEFAULT 0,
  `latencyms`             int           NOT NULL DEFAULT 0,
  `billable`              tinyint(1)    NOT NULL DEFAULT 1 COMMENT '是否参与计费',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_md_customer_api_call_log_customer_time` (`customerid`, `createtime`),
  KEY `ix_md_customer_api_call_log_requestid` (`requestid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户 API 调用记录';

-- ── 5. 计费模式字典 ──────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_billing_mode` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `code`                  varchar(32)   NOT NULL COMMENT '模式编码',
  `name`                  varchar(64)   NOT NULL COMMENT '模式名称',
  `ruletype`              tinyint       NOT NULL DEFAULT 1 COMMENT '1=预付费余额 2=按次 3=包月 等',
  `configjson`            json          NULL COMMENT '默认规则参数',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=启用',
  `remark`                varchar(256)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_customer_billing_mode_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户计费模式（平台字典）';

-- ── 6. 客户计费账户（余额快照，1:1）──────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_billing_account` (
  `customerid`            bigint        NOT NULL COMMENT '→ md_customer.id',
  `billingmodeid`         bigint        NULL COMMENT '→ md_customer_billing_mode.id',
  `balance`               decimal(18,4) NOT NULL DEFAULT 0.0000 COMMENT '当前余额（预留）',
  `currency`              varchar(8)    NOT NULL DEFAULT 'CNY',
  `creditlimit`           decimal(18,4) NOT NULL DEFAULT 0.0000 COMMENT '信用额度，可选',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=正常 2=冻结',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`customerid`),
  KEY `ix_md_customer_billing_account_mode` (`billingmodeid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户计费账户';

-- ── 7. 余额流水（充值/扣费/调整）──────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_balance_transaction` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL,
  `txntype`               tinyint       NOT NULL COMMENT '1=充值 2=扣费 3=调整',
  `amount`                decimal(18,4) NOT NULL COMMENT '正=入账 负=出账',
  `balanceafter`          decimal(18,4) NOT NULL COMMENT '交易后余额',
  `refno`                 varchar(64)   NOT NULL DEFAULT '' COMMENT '外部单号/请求 Id',
  `remark`                varchar(256)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_md_customer_balance_txn_customer_time` (`customerid`, `createtime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户余额流水';

-- ── 8. 客户登录账号（1:N）────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `md_customer_account` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL,
  `loginname`             varchar(64)   NOT NULL DEFAULT '' COMMENT 'Web 登录名',
  `passwordhash`          varchar(128)  NOT NULL DEFAULT '',
  `openid`                varchar(64)   NOT NULL DEFAULT '' COMMENT '微信 OpenId',
  `unionid`               varchar(64)   NOT NULL DEFAULT '',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=正常 2=停用',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_md_customer_account_customerid` (`customerid`),
  KEY `ix_md_customer_account_loginname` (`loginname`),
  KEY `ix_md_customer_account_openid` (`openid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户登录账号（非主档）';

-- ── 9. dev_device.customerid ─────────────────────────────────────────────
SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'dev_device' AND COLUMN_NAME = 'customerid'), 'SELECT 1', 'ALTER TABLE `dev_device` ADD COLUMN `customerid` bigint NULL COMMENT ''商业客户 Id（→ md_customer）'' AFTER `serviceregionid`, ADD KEY `ix_dev_device_customerid` (`customerid`)'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

UPDATE `dev_device`
SET `customerid` = `legacycustomerid`
WHERE `customerid` IS NULL AND `legacycustomerid` IS NOT NULL AND `legacycustomerid` > 0;

-- ── 10. 计费模式种子（可选）──────────────────────────────────────────────
INSERT INTO `md_customer_billing_mode` (`id`, `code`, `name`, `ruletype`, `configjson`, `status`, `remark`, `createby`, `modifyby`)
VALUES
  (815380417030001, 'PrepaidBalance', '预付费余额', 1, NULL, 1, '按余额扣减', 0, 0),
  (815380417030002, 'PerRequest', '按次计费', 2, NULL, 1, '每次 API 调用扣费', 0, 0),
  (815380417030003, 'MonthlyFlat', '包月 flat', 3, NULL, 1, '按月固定费用', 0, 0)
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `ruletype` = VALUES(`ruletype`);


-- =============================================================================
-- SOURCE: customer_private_deploy_ai.mysql.sql
-- =============================================================================
/*
  平台 Central · 客户私有化 AI Provision 扩展列
  补丁 md_customer_private_deploy：引用 aiRegionConfig + 下发镜像元数据

  见 docs/customer-unified-model.md
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'tenantcode'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `tenantcode` varchar(32) NOT NULL DEFAULT '''' COMMENT ''租户编码'' AFTER `customerid`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'serviceregionid'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `serviceregionid` bigint NOT NULL DEFAULT 0 COMMENT ''→ md_service_region.id'' AFTER `tenantcode`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'integrationbaseurl'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `integrationbaseurl` varchar(256) NOT NULL DEFAULT '''' COMMENT ''NXAI.Integration 根地址'' AFTER `apibaseurl`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'brainbaseurl'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `brainbaseurl` varchar(256) NOT NULL DEFAULT '''' COMMENT ''AI 大脑 API 根地址'' AFTER `integrationbaseurl`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'uploadbaseurl'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `uploadbaseurl` varchar(256) NOT NULL DEFAULT '''' COMMENT ''上传服务根地址'' AFTER `brainbaseurl`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'llmprofilecode'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `llmprofilecode` varchar(32) NOT NULL DEFAULT '''' COMMENT ''→ ai_llm_profile.code'' AFTER `uploadbaseurl`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'provisionversion'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `provisionversion` bigint NOT NULL DEFAULT 0 COMMENT ''Provision 版本号'' AFTER `llmprofilecode`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'runtimeconfigjson'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `runtimeconfigjson` json NULL COMMENT ''下发镜像 JSON（算法快照汇总等）'' AFTER `provisionversion`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND COLUMN_NAME = 'lastprovisiontime'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD COLUMN `lastprovisiontime` datetime(6) NULL COMMENT ''最近 Provision 到租户库时间'' AFTER `runtimeconfigjson`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer_private_deploy' AND INDEX_NAME = 'ix_md_customer_private_deploy_region'), 'SELECT 1', 'ALTER TABLE `md_customer_private_deploy` ADD KEY `ix_md_customer_private_deploy_region` (`serviceregionid`)'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: customer_outbound_customerid.mysql.sql
-- =============================================================================
/*
  销售/出库绑定商业客户 Id
  见 docs/customer-unified-model.md §7
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'sal_sales_order' AND COLUMN_NAME = 'customerid'), 'SELECT 1', 'ALTER TABLE `sal_sales_order` ADD COLUMN `customerid` bigint NULL COMMENT ''商业客户 Id（→ md_customer）'' AFTER `serviceregionid`, ADD KEY `ix_sal_sales_order_customerid` (`customerid`)'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'sc_stock_outbound' AND COLUMN_NAME = 'customerid'), 'SELECT 1', 'ALTER TABLE `sc_stock_outbound` ADD COLUMN `customerid` bigint NULL COMMENT ''商业客户 Id（→ md_customer，来自销售单）'' AFTER `salesorderid`, ADD KEY `ix_sc_stock_outbound_customerid` (`customerid`)'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: r1_5_legacy_customer.mysql.sql
-- =============================================================================
/*
  R1.5 — Legacy 客户与 Customer 专属调理（平稳过渡）
  已有库执行本脚本；新库见 masterdata.mysql.sql / devices.mysql.sql 已合并字段。
*/
SET NAMES utf8mb4;

-- 1. 历史客户主档（Legacy B 端）
CREATE TABLE IF NOT EXISTS `md_customer` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '客户编码',
  `name` varchar(128) NOT NULL COMMENT '显示名称',
  `customertype` tinyint NOT NULL DEFAULT 1 COMMENT '客户类型：1=B端 2=C端',
  `customerkind` tinyint NOT NULL DEFAULT 2 COMMENT '客户种类：1=代理 2=门店 3=企业 4=C端个人',
  `parentcustomerid` bigint NULL COMMENT '上级客户 Id',
  `mobile` varchar(20) NOT NULL DEFAULT '' COMMENT '手机号',
  `contactname` varchar(64) NOT NULL DEFAULT '' COMMENT '联系人',
  `email` varchar(64) NOT NULL DEFAULT '' COMMENT '邮箱',
  `regioncode` varchar(12) NOT NULL DEFAULT '' COMMENT '地区编码',
  `address` varchar(256) NOT NULL DEFAULT '' COMMENT '地址',
  `customerstatus` tinyint NOT NULL DEFAULT 1 COMMENT '状态：1=正常 2=休眠 3=冻结 4=关闭',
  `sourcetype` tinyint NOT NULL DEFAULT 1 COMMENT '来源：1=运营创建 2=激活创建 3=建单绑定 4=手工补录',
  `sourceref` varchar(64) NOT NULL DEFAULT '' COMMENT '来源单号/引用',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_customer_code` (`code`),
  KEY `ix_md_customer_parent` (`parentcustomerid`),
  KEY `ix_md_customer_mobile` (`mobile`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='历史客户档案（Legacy B 端）';

-- 1b. 已有 md_customer 表补列（老库/历史导入；可重复执行）
-- 亦可单独执行 r1_5_md_customer_column_patch.mysql.sql
SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'sourcetype'
    ),
    'SELECT 1',
    'ALTER TABLE `md_customer` ADD COLUMN `sourcetype` tinyint NOT NULL DEFAULT 1 COMMENT ''来源：1=运营创建 2=激活创建 3=建单绑定 4=手工补录'' AFTER `customerstatus`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'sourceref'
    ),
    'SELECT 1',
    'ALTER TABLE `md_customer` ADD COLUMN `sourceref` varchar(64) NOT NULL DEFAULT '''' COMMENT ''来源单号/引用'' AFTER `sourcetype`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- 2. 调理模板：客户专属
-- 若列已存在会报错，请按需注释
ALTER TABLE `reg_template`
  ADD COLUMN `customerid` bigint NULL COMMENT 'Legacy 客户 Id（ScopeType=Customer 时必填）' AFTER `scopetype`,
  ADD KEY `ix_reg_template_customerid` (`customerid`);

-- 3. 设备：Legacy 客户绑定
ALTER TABLE `dev_device`
  ADD COLUMN `legacycustomerid` bigint NULL COMMENT 'Legacy B 端客户 Id（过渡）' AFTER `serviceregionid`,
  ADD KEY `ix_dev_device_legacycustomerid` (`legacycustomerid`);


-- =============================================================================
-- SOURCE: r1_5_md_customer_column_patch.mysql.sql
-- =============================================================================
/*
  md_customer 列补丁 — 老库/历史导入表可能缺少 R1.5 字段
  可重复执行；修复 api/customer/Customers/options 报 Unknown column 'm.sourceref'
*/
SET NAMES utf8mb4;

-- sourcetype
SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'sourcetype'
    ),
    'SELECT 1',
    'ALTER TABLE `md_customer` ADD COLUMN `sourcetype` tinyint NOT NULL DEFAULT 1 COMMENT ''来源：1=运营创建 2=激活创建 3=建单绑定 4=手工补录'' AFTER `customerstatus`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- sourceref
SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'md_customer' AND COLUMN_NAME = 'sourceref'
    ),
    'SELECT 1',
    'ALTER TABLE `md_customer` ADD COLUMN `sourceref` varchar(64) NOT NULL DEFAULT '''' COMMENT ''来源单号/引用'' AFTER `sourcetype`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: medical_dict_extend.mysql.sql
-- =============================================================================
-- 医疗字典扩展：modality / cardinality（可重复执行）
-- 报错 Unknown column 'm.cardinality' 时执行本脚本

SET @db = DATABASE();

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'reg_medical_dict' AND COLUMN_NAME = 'modality'
    ),
    'SELECT ''skip modality''',
    'ALTER TABLE `reg_medical_dict` ADD COLUMN `modality` varchar(16) NOT NULL DEFAULT '''' COMMENT ''适用诊测 tongue/face/pulse，空=不限'' AFTER `name`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'reg_medical_dict' AND COLUMN_NAME = 'cardinality'
    ),
    'SELECT ''skip cardinality''',
    'ALTER TABLE `reg_medical_dict` ADD COLUMN `cardinality` int NOT NULL DEFAULT 1 COMMENT ''1=单值 2=多值'' AFTER `modality`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- 若曾执行旧版含 reportfieldkey 的脚本可保留该列；未执行则忽略


-- =============================================================================
-- SOURCE: regulation_strategy_v2.mysql.sql
-- =============================================================================
/*
  调理规则 v2 — 多维度 / 多模态 / 策略+规则
  见 docs/regulation-multi-dimension-design.md
  可重复执行（ALTER 用 information_schema 判断）
*/
SET NAMES utf8mb4;

-- ── 1. 扩展诊断匹配维度 ───────────────────────────────────────────────────
SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_diagnosis_match_dimension' AND COLUMN_NAME = 'modality'), 'SELECT 1', 'ALTER TABLE `reg_diagnosis_match_dimension` ADD COLUMN `modality` varchar(16) NOT NULL DEFAULT '''' COMMENT ''tongue|face|pulse|derived'' AFTER `reportfieldkey`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_diagnosis_match_dimension' AND COLUMN_NAME = 'cardinality'), 'SELECT 1', 'ALTER TABLE `reg_diagnosis_match_dimension` ADD COLUMN `cardinality` tinyint NOT NULL DEFAULT 1 COMMENT ''1=single 2=multiple'' AFTER `modality`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_diagnosis_match_dimension' AND COLUMN_NAME = 'valuesource'), 'SELECT 1', 'ALTER TABLE `reg_diagnosis_match_dimension` ADD COLUMN `valuesource` tinyint NOT NULL DEFAULT 1 COMMENT ''1=vendor 2=llm 3=computed'' AFTER `cardinality`'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql = (SELECT IF(EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_diagnosis_match_dimension' AND COLUMN_NAME = 'parentdimensionid'), 'SELECT 1', 'ALTER TABLE `reg_diagnosis_match_dimension` ADD COLUMN `parentdimensionid` bigint NULL COMMENT ''派生维度父 Id'' AFTER `valuesource`, ADD KEY `ix_reg_diagnosis_match_dimension_parent` (`parentdimensionid`)'));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- ── 2. 调理策略（v2 主表）────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `reg_strategy` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `code`                  varchar(32)   NOT NULL COMMENT '策略编码',
  `name`                  varchar(128)  NOT NULL COMMENT '策略名称',
  `scopetype`             int           NOT NULL COMMENT '1=Global 2=Customer',
  `customerid`            bigint        NULL COMMENT 'Customer scope',
  `devicemodelmaterialid` bigint        NULL COMMENT '机型分支',
  `pipelinetype`          tinyint       NOT NULL DEFAULT 1 COMMENT '1=DirectMatch 2=PulsePattern 3=PulseOrgan 4=LlmFromPulse 5=Composite',
  `capabilityconfigjson`  json          NULL COMMENT '模态能力：modalities/combinationMode',
  `llmconfigjson`         json          NULL COMMENT 'LLM 步骤配置（pipelineType=4）',
  `isactive`              tinyint(1)    NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault`             tinyint(1)    NOT NULL DEFAULT 0 COMMENT 'Global 兜底',
  `version`               varchar(32)   NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom`         datetime(6)   NULL,
  `effectiveto`           datetime(6)   NULL,
  `status`                tinyint(1)    NOT NULL DEFAULT 1,
  `remark`                varchar(512)  NOT NULL DEFAULT '',
  `isdeleted`             tinyint(1)    NOT NULL DEFAULT 0,
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_strategy_code` (`code`),
  KEY `ix_reg_strategy_customer` (`customerid`, `isactive`),
  KEY `ix_reg_strategy_pipeline` (`pipelinetype`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理策略 v2';

-- ── 3. 匹配规则 ───────────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `reg_match_rule` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `strategyid`            bigint        NOT NULL COMMENT '→ reg_strategy.id',
  `code`                  varchar(32)   NOT NULL DEFAULT '' COMMENT '规则编码',
  `name`                  varchar(128)  NOT NULL DEFAULT '' COMMENT '规则名称',
  `priority`              int           NOT NULL DEFAULT 100 COMMENT '越小越优先',
  `matchmode`             tinyint       NOT NULL DEFAULT 1 COMMENT '1=any 2=all 3=first',
  `conditionsjson`        json          NOT NULL COMMENT '条件数组',
  `status`                tinyint(1)    NOT NULL DEFAULT 1,
  `remark`                varchar(256)  NOT NULL DEFAULT '',
  `isdeleted`             tinyint(1)    NOT NULL DEFAULT 0,
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_match_rule_strategy` (`strategyid`, `priority`),
  KEY `ix_reg_match_rule_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理匹配规则 v2';

-- ── 4. 规则输出 ───────────────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `reg_rule_output` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `ruleid`                bigint        NOT NULL COMMENT '→ reg_match_rule.id',
  `itemtype`              int           NOT NULL DEFAULT 1 COMMENT 'RegulationTemplateItemType',
  `title`                 varchar(128)  NOT NULL DEFAULT '',
  `content`               mediumtext    NOT NULL COMMENT '富文本 HTML',
  `presetjson`            mediumtext NOT NULL COMMENT '结构化预设 JSON（含产品池）',
  `relatedmaterialid`     bigint        NULL COMMENT '关联物料',
  `sortno`                int           NOT NULL DEFAULT 0,
  `status`                tinyint(1)    NOT NULL DEFAULT 1,
  `isdeleted`             tinyint(1)    NOT NULL DEFAULT 0,
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_rule_output_rule` (`ruleid`, `sortno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理规则输出 v2';

-- ── 5. 维度种子（示例）────────────────────────────────────────────────────
INSERT INTO `reg_diagnosis_match_dimension` (`id`, `code`, `name`, `dictcode`, `reportfieldkey`, `modality`, `cardinality`, `valuesource`, `sortno`, `status`, `remark`, `createby`, `modifyby`)
VALUES
  (815380420010001, 'constitution_tongue', '体质(舌)', 'constitution', 'tongue.constitution', 'tongue', 1, 1, 10, 1, '舌诊体质', 0, 0),
  (815380420010002, 'coating_color', '苔色', 'coating_color', 'tongue.coatingColor', 'tongue', 1, 1, 20, 1, '舌诊苔色', 0, 0),
  (815380420010003, 'constitution_face', '体质(面)', 'constitution', 'face.constitution', 'face', 1, 1, 30, 1, '面诊体质', 0, 0),
  (815380420010004, 'complexion', '面色', 'complexion', 'face.complexion', 'face', 1, 1, 40, 1, '面诊面色', 0, 0),
  (815380420010005, 'pulse_pattern', '脉象', 'pulse_pattern', 'pulse.patterns', 'pulse', 2, 1, 50, 1, '脉诊脉象(多值)', 0, 0),
  (815380420010006, 'pulse_organ', '脉象器官', 'pulse_organ', 'pulse.organs', 'pulse', 2, 1, 60, 1, '脉象对应器官', 0, 0),
  (815380420010007, 'constitution_derived', '推导体质', 'constitution', 'derived.constitution', 'derived', 1, 2, 70, 1, 'LLM 从脉象推导', 0, 0)
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `modality` = VALUES(`modality`), `cardinality` = VALUES(`cardinality`), `valuesource` = VALUES(`valuesource`), `reportfieldkey` = VALUES(`reportfieldkey`);


-- =============================================================================
-- SOURCE: regulation_output_channel.mysql.sql
-- =============================================================================
/*
  调理推荐输出维度（平台维护矩阵列：理疗/食疗/产品等）
  可重复执行
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `reg_output_channel` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '维度编码',
  `name` varchar(64) NOT NULL COMMENT '显示名称',
  `itemtype` int NOT NULL COMMENT 'RegulationTemplateItemType',
  `customerid` bigint NULL COMMENT '客户 Id；NULL=平台默认',
  `sortno` int NOT NULL DEFAULT 10 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_output_channel_scope_code` (`customerid`, `code`),
  UNIQUE KEY `uk_reg_output_channel_scope_itemtype` (`customerid`, `itemtype`),
  KEY `ix_reg_output_channel_customer` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐输出维度';

-- 已有旧表时补 customerid 列与索引（CREATE IF NOT EXISTS 不会改已有表结构）
SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND COLUMN_NAME = 'customerid'
    ),
    'SELECT ''skip customerid''',
    'ALTER TABLE `reg_output_channel` ADD COLUMN `customerid` bigint NULL COMMENT ''客户 Id；NULL=平台默认'' AFTER `itemtype`, ADD KEY `ix_reg_output_channel_customer` (`customerid`)'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @drop_item = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_itemtype'),
    'ALTER TABLE `reg_output_channel` DROP INDEX `uk_reg_output_channel_itemtype`',
    'SELECT 1'
  )
);
PREPARE stmt FROM @drop_item;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @drop_code = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_code'),
    'ALTER TABLE `reg_output_channel` DROP INDEX `uk_reg_output_channel_code`',
    'SELECT 1'
  )
);
PREPARE stmt FROM @drop_code;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @add_code = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_scope_code'),
    'SELECT 1',
    'ALTER TABLE `reg_output_channel` ADD UNIQUE KEY `uk_reg_output_channel_scope_code` (`customerid`, `code`)'
  )
);
PREPARE stmt FROM @add_code;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @add_type = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_scope_itemtype'),
    'SELECT 1',
    'ALTER TABLE `reg_output_channel` ADD UNIQUE KEY `uk_reg_output_channel_scope_itemtype` (`customerid`, `itemtype`)'
  )
);
PREPARE stmt FROM @add_type;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- 默认三列（可按需调整名称/排序；已存在则跳过）
INSERT INTO `reg_output_channel` (`id`, `code`, `name`, `itemtype`, `sortno`, `status`, `remark`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (920442132821761001, 'physical_therapy', '理疗', 6, 10, 1, '', 0, 0, NOW(6), 0, NOW(6)),
  (920442132821761002, 'food_therapy', '食疗', 2, 20, 1, '', 0, 0, NOW(6), 0, NOW(6)),
  (920442132821761003, 'product', '产品', 1, 30, 1, '', 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `sortno` = VALUES(`sortno`), `status` = VALUES(`status`);
-- 种子 Id 为 18 位雪花值；API 须以 string 返回 id，否则 JS 会丢精度（如 761001→761000）


-- =============================================================================
-- SOURCE: reg_output_channel_customer.mysql.sql
-- =============================================================================
/*
  输出维度按客户配置：reg_output_channel.customerid
  NULL = 平台默认（未单独配置的客户沿用）
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND COLUMN_NAME = 'customerid'
    ),
    'SELECT ''skip customerid''',
    'ALTER TABLE `reg_output_channel` ADD COLUMN `customerid` bigint NULL COMMENT ''客户 Id；NULL=平台默认'' AFTER `itemtype`, ADD KEY `ix_reg_output_channel_customer` (`customerid`)'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

-- 重建唯一约束：同一客户（或平台默认）下 itemtype / code 不重复
SET @drop_item = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_itemtype'),
    'ALTER TABLE `reg_output_channel` DROP INDEX `uk_reg_output_channel_itemtype`',
    'SELECT 1'
  )
);
PREPARE stmt FROM @drop_item;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @drop_code = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_code'),
    'ALTER TABLE `reg_output_channel` DROP INDEX `uk_reg_output_channel_code`',
    'SELECT 1'
  )
);
PREPARE stmt FROM @drop_code;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @add_code = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_scope_code'),
    'SELECT 1',
    'ALTER TABLE `reg_output_channel` ADD UNIQUE KEY `uk_reg_output_channel_scope_code` (`customerid`, `code`)'
  )
);
PREPARE stmt FROM @add_code;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @add_type = (
  SELECT IF(
    EXISTS(SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_output_channel' AND INDEX_NAME = 'uk_reg_output_channel_scope_itemtype'),
    'SELECT 1',
    'ALTER TABLE `reg_output_channel` ADD UNIQUE KEY `uk_reg_output_channel_scope_itemtype` (`customerid`, `itemtype`)'
  )
);
PREPARE stmt FROM @add_type;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: regulation_entitlement.mysql.sql
-- =============================================================================
/*
  调理推荐收费包 / 权益订单 / 权益授予（Console 手动开单，后续对接 mall_order）
  可重复执行
  见 docs/regulation-config-pluggable-design.md §11
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `reg_entitlement_sku` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT 'SKU 编码',
  `name` varchar(64) NOT NULL COMMENT '名称',
  `price` decimal(18,2) NOT NULL DEFAULT 0 COMMENT '标价（元，Console 展示；在线支付后续用）',
  `durationdays` int NOT NULL DEFAULT 365 COMMENT '默认有效天数',
  `entitlementspecjson` json NOT NULL COMMENT '权益规格模板',
  `stackpolicy` int NOT NULL DEFAULT 2 COMMENT '1=Replace 2=Extend 3=Upgrade',
  `sortno` int NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '上架状态',
  `skuscope` int NOT NULL DEFAULT 2 COMMENT '1=Platform 2=Customer',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_entitlement_sku_code` (`code`),
  KEY `ix_reg_entitlement_sku_status` (`status`, `sortno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐收费包 SKU';

CREATE TABLE IF NOT EXISTS `reg_entitlement_order` (
  `id` bigint NOT NULL COMMENT '主键',
  `orderno` varchar(32) NOT NULL COMMENT '订单号',
  `customerid` bigint NOT NULL COMMENT '客户 Id',
  `source` int NOT NULL DEFAULT 1 COMMENT '1=Console 2=MiniProgram 3=Mall',
  `status` int NOT NULL DEFAULT 2 COMMENT '1=Draft 2=Paid 3=Cancelled 4=Refunded',
  `totalamount` decimal(18,2) NOT NULL DEFAULT 0 COMMENT '订单金额',
  `currency` varchar(8) NOT NULL DEFAULT 'CNY' COMMENT '币种',
  `mallorderid` bigint NULL COMMENT '未来 mall_order.id',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `paidtime` datetime(6) NULL COMMENT '支付/确认时间',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_entitlement_order_no` (`orderno`),
  KEY `ix_reg_entitlement_order_customer` (`customerid`, `createtime`),
  KEY `ix_reg_entitlement_order_status` (`status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐权益订单';

CREATE TABLE IF NOT EXISTS `reg_entitlement_order_line` (
  `id` bigint NOT NULL COMMENT '主键',
  `orderid` bigint NOT NULL COMMENT '订单 Id',
  `skuid` bigint NOT NULL COMMENT 'SKU Id',
  `skucode` varchar(32) NOT NULL COMMENT 'SKU 编码快照',
  `skuname` varchar(64) NOT NULL COMMENT 'SKU 名称快照',
  `quantity` int NOT NULL DEFAULT 1 COMMENT '数量（周期倍数）',
  `unitprice` decimal(18,2) NOT NULL DEFAULT 0 COMMENT '单价快照',
  `amount` decimal(18,2) NOT NULL DEFAULT 0 COMMENT '行金额',
  `durationdays` int NOT NULL DEFAULT 365 COMMENT '每份有效天数快照',
  `entitlementspecjson` json NOT NULL COMMENT '权益规格快照',
  `stackpolicy` int NOT NULL DEFAULT 2 COMMENT '叠加策略快照',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_entitlement_order_line_order` (`orderid`),
  KEY `ix_reg_entitlement_order_line_sku` (`skuid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐权益订单明细';

CREATE TABLE IF NOT EXISTS `reg_entitlement_grant` (
  `id` bigint NOT NULL COMMENT '主键',
  `customerid` bigint NOT NULL COMMENT '客户 Id',
  `skuid` bigint NOT NULL COMMENT 'SKU Id',
  `orderid` bigint NULL COMMENT '来源订单',
  `orderlineid` bigint NULL COMMENT '来源订单行',
  `specjson` json NOT NULL COMMENT '权益规格快照',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL COMMENT '过期时间；NULL=永久',
  `status` int NOT NULL DEFAULT 1 COMMENT '1=Active 2=Expired 3=Revoked',
  `source` int NOT NULL DEFAULT 1 COMMENT '来源渠道',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_entitlement_grant_customer` (`customerid`, `status`, `expireat`),
  KEY `ix_reg_entitlement_grant_order` (`orderid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐权益授予';

-- 示例 SKU（可按需调整或删除）
INSERT INTO `reg_entitlement_sku` (
  `id`, `code`, `name`, `price`, `durationdays`, `entitlementspecjson`, `stackpolicy`, `sortno`, `status`, `skuscope`, `remark`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES
(
  920442132821771001, 'reg_basic', '调理基础版（平台）', 0.00, 365,
  JSON_OBJECT(
    'maxPoolSizePerCell', 5,
    'maxPickCount', 2,
    'allowedPickModes', JSON_ARRAY('random'),
    'allowWeight', false,
    'allowCustomPool', true
  ),
  2, 10, 1, 1, '平台专属：池 5 条、随机 2',
  0, NOW(6), 0, NOW(6)
),
(
  920442132821771002, 'reg_pro', '调理专业版（客户）', 0.00, 365,
  JSON_OBJECT(
    'maxPoolSizePerCell', 20,
    'maxPickCount', 5,
    'allowedPickModes', JSON_ARRAY('random', 'weighted', 'rotate'),
    'allowWeight', true,
    'allowCustomPool', true
  ),
  2, 20, 1, 2, '客户售卖：池 20 条、随机 5、权重',
  0, NOW(6), 0, NOW(6)
)
ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`),
  `skuscope` = VALUES(`skuscope`),
  `entitlementspecjson` = VALUES(`entitlementspecjson`),
  `remark` = VALUES(`remark`);


-- =============================================================================
-- SOURCE: regulation_entitlement_platform.mysql.sql
-- =============================================================================
/*
  平台默认调理权益配置（单例：选择启用的收费包 SKU 作为平台默认方案配额）
  可重复执行
  见 docs/regulation-config-pluggable-design.md §11
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `reg_entitlement_platform_config` (
  `id` bigint NOT NULL COMMENT '固定 1',
  `defaultskuid` bigint NULL COMMENT '平台默认收费包 SKU Id',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理推荐平台默认权益（单例）';

INSERT INTO `reg_entitlement_platform_config` (`id`, `defaultskuid`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES (1, 920442132821771001, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE
  `defaultskuid` = IFNULL(`defaultskuid`, VALUES(`defaultskuid`));


-- =============================================================================
-- SOURCE: regulation_entitlement_sku_scope.mysql.sql
-- =============================================================================
/*
  收费包 SKU 作用域：1=平台专属（客户不可见/不可开单） 2=客户售卖
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1 FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'reg_entitlement_sku'
        AND COLUMN_NAME = 'skuscope'
    ),
    'SELECT ''skip skuscope''',
    'ALTER TABLE `reg_entitlement_sku` ADD COLUMN `skuscope` int NOT NULL DEFAULT 2 COMMENT ''1=Platform 2=Customer'' AFTER `status`'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

UPDATE `reg_entitlement_sku`
SET `skuscope` = 1
WHERE `code` IN ('reg_basic', 'reg_platform', 'reg_platform_default')
  OR `id` = 920442132821771001;

UPDATE `reg_entitlement_sku`
SET `skuscope` = 2
WHERE `code` IN ('reg_pro', 'reg_customer')
  OR `id` = 920442132821771002;


-- =============================================================================
-- SOURCE: regulation_rule_output_content_expand.mysql.sql
-- =============================================================================
/*
  规则输出 content 扩容以支持富文本 HTML
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1
      FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'reg_rule_output'
        AND COLUMN_NAME = 'content'
        AND CHARACTER_MAXIMUM_LENGTH < 65535
    ),
    'ALTER TABLE `reg_rule_output` MODIFY COLUMN `content` mediumtext NOT NULL COMMENT ''富文本 HTML''',
    'SELECT 1'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: regulation_rule_output_preset_expand.mysql.sql
-- =============================================================================
/*
  规则输出 presetjson 扩容：产品池 JSON 含多条图文，varchar(4000) 会被截断导致刷新后产品丢失
  可重复执行
*/
SET NAMES utf8mb4;

SET @sql = (
  SELECT IF(
    EXISTS(
      SELECT 1
      FROM information_schema.COLUMNS
      WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'reg_rule_output'
        AND COLUMN_NAME = 'presetjson'
        AND DATA_TYPE IN ('varchar', 'char')
    ),
    'ALTER TABLE `reg_rule_output` MODIFY COLUMN `presetjson` mediumtext NOT NULL COMMENT ''结构化预设 JSON（含产品池）''',
    'SELECT 1'
  )
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;


-- =============================================================================
-- SOURCE: llm_profile.mysql.sql
-- =============================================================================
/*
  LLM 模型目录 + 平台默认 + 客户绑定（Central / Customer 库）
  与收费包同构：目录可多台本地/云端 LLM；按客户决定用哪套；未绑定时走平台默认。
  Brain 运行时表 ai_llm_profile 由保存时同步（可选）或手工对齐 code。
  可重复执行
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `reg_llm_profile` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '模型编码（→ Brain ai_llm_profile.code）',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '展示名称',
  `providercode` varchar(32) NOT NULL DEFAULT '' COMMENT 'openai/azure/deepseek/local 等',
  `modelname` varchar(64) NOT NULL DEFAULT '' COMMENT '模型名',
  `endpoint` varchar(512) NOT NULL DEFAULT '' COMMENT 'API 端点（本地多实例填不同地址）',
  `configjson` json NULL COMMENT 'temperature/max_tokens 等',
  `secretref` varchar(128) NOT NULL DEFAULT '' COMMENT '密钥引用或占位（勿存明文到文档）',
  `sortno` int NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_llm_profile_code` (`code`),
  KEY `ix_reg_llm_profile_status` (`status`, `sortno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='LLM 模型目录';

CREATE TABLE IF NOT EXISTS `reg_llm_platform_config` (
  `id` bigint NOT NULL COMMENT '主键，固定 1',
  `defaultprofileid` bigint NULL COMMENT '平台默认 → reg_llm_profile.id',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='平台默认 LLM';

CREATE TABLE IF NOT EXISTS `reg_llm_customer_binding` (
  `id` bigint NOT NULL COMMENT '主键',
  `customerid` bigint NOT NULL COMMENT '客户 Id',
  `profileid` bigint NOT NULL COMMENT '→ reg_llm_profile.id',
  `status` int NOT NULL DEFAULT 1 COMMENT '1=Active 2=Revoked',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL COMMENT '过期；NULL=永久',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_llm_binding_customer` (`customerid`, `status`),
  KEY `ix_reg_llm_binding_profile` (`profileid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户 LLM 绑定（类权益 Grant）';

INSERT INTO `reg_llm_platform_config` (`id`, `defaultprofileid`, `createby`, `modifyby`)
VALUES (1, NULL, 0, 0)
ON DUPLICATE KEY UPDATE `id` = `id`;

INSERT INTO `reg_llm_profile` (
  `id`, `code`, `name`, `providercode`, `modelname`, `endpoint`, `configjson`, `secretref`, `sortno`, `status`, `remark`, `createby`, `modifyby`
) VALUES (
  815380418030101, 'DefaultDistill', '默认蒸馏模型', 'openai-compatible', 'gpt-4o-mini', '',
  '{"temperature":0.3,"maxTokens":2048}', '', 10, 1, '占位；可改成任意本地/云端实例', 0, 0
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`),
  `modelname` = VALUES(`modelname`);

-- LLM 提示词目录（按营业域配置；发布调理快照时打入 Payload.LlmPrompt → Brain 调用 LLM 使用）
CREATE TABLE IF NOT EXISTS `reg_llm_prompt` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '提示词编码',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '展示名称',
  `businessdomain` varchar(64) NOT NULL DEFAULT '' COMMENT '营业域（如 clinic/pharmacy/wellness）',
  `systemprompt` mediumtext NOT NULL COMMENT '系统提示词',
  `userprompttemplate` mediumtext NOT NULL COMMENT '用户提示词模板（可含 {{pulse}}/{{facts}} 占位）',
  `sortno` int NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_llm_prompt_code` (`code`),
  KEY `ix_reg_llm_prompt_domain` (`businessdomain`, `status`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='LLM 提示词目录（营业域差异化）';

CREATE TABLE IF NOT EXISTS `reg_llm_prompt_customer_binding` (
  `id` bigint NOT NULL COMMENT '主键',
  `customerid` bigint NOT NULL COMMENT '客户 Id',
  `promptid` bigint NOT NULL COMMENT '→ reg_llm_prompt.id',
  `status` int NOT NULL DEFAULT 1 COMMENT '1=Active 2=Revoked',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL COMMENT '过期；NULL=永久',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_reg_llm_prompt_binding_customer` (`customerid`, `status`),
  KEY `ix_reg_llm_prompt_binding_prompt` (`promptid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='客户 LLM 提示词绑定（覆盖平台默认）';

SET @sql = (SELECT IF(
  EXISTS(SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'reg_llm_platform_config' AND COLUMN_NAME = 'defaultpromptid'),
  'SELECT 1',
  'ALTER TABLE `reg_llm_platform_config` ADD COLUMN `defaultpromptid` bigint NULL COMMENT ''平台默认提示词 → reg_llm_prompt.id'' AFTER `defaultprofileid`'
));
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

INSERT INTO `reg_llm_prompt` (
  `id`, `code`, `name`, `businessdomain`, `systemprompt`, `userprompttemplate`, `sortno`, `status`, `remark`, `createby`, `modifyby`
) VALUES (
  815380418030201, 'DefaultClinicPrompt', '默认门诊域提示词', 'clinic',
  '你是中医调理助手。请根据脉象与体质相关事实，输出简洁、可运营配置匹配的体质标签。',
  '脉象事实：{{pulse}}\n其它字段：{{facts}}\n请给出一个体质衍生标签。',
  10, 1, '占位；按客户营业域改写后绑定客户', 0, 0
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`),
  `businessdomain` = VALUES(`businessdomain`);


-- =============================================================================
-- SOURCE: regulation_drop_v1_template.mysql.sql
-- =============================================================================
/*
  下线 v1 调理模板 Console 菜单
  sys_menu 使用 visible（1=显示 0=隐藏），无 status 字段
  执行后请重新登录 Console，或清理菜单缓存
*/
SET NAMES utf8mb4;

-- 1) 移除角色-菜单关联
DELETE FROM `sys_role_menu_relation`
WHERE `menuid` IN (
  920442132821721,
  920442132821722,
  920442132821723,
  920442132821724,
  920442132821725,
  920442132821726,
  920442132821727
);

-- 2) 删除菜单（先按钮后主菜单，亦可一次 IN）
DELETE FROM `sys_menu`
WHERE `id` IN (
  920442132821722,
  920442132821723,
  920442132821724,
  920442132821725,
  920442132821726,
  920442132821727
);

DELETE FROM `sys_menu`
WHERE `id` = 920442132821721;

-- 若希望保留记录仅隐藏，可改用：
-- UPDATE `sys_menu` SET `visible` = 0, `modifytime` = NOW(6) WHERE `id` IN (...);

-- 可选：确认无数据后删除 v1 业务表
-- DROP TABLE IF EXISTS `reg_template_item`;
-- DROP TABLE IF EXISTS `reg_template`;


-- =============================================================================
-- SOURCE: medical_dict_seed.mysql.sql
-- =============================================================================
-- 医疗字典【可选】示例数据 — Console 也可完全自行新建，不依赖本脚本
-- 依赖：masterdata.mysql.sql；若未执行 medical_dict_extend.mysql.sql 请先执行

-- ── 1. 医疗字典 ─────────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict` (`id`, `code`, `name`, `modality`, `cardinality`, `remark`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420030001, 'constitution', '体质', '', 1, '九种体质及常见表述', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030002, 'syndrome', '证候', '', 1, '常见证候结论', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030003, 'coating_color', '苔色', 'tongue', 1, '舌诊苔色', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030004, 'coating_quality', '苔质', 'tongue', 1, '舌诊苔质', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030005, 'tongue_color', '舌色', 'tongue', 1, '舌诊舌色', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030006, 'complexion', '面色', 'face', 1, '面诊面色', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030007, 'pulse_pattern', '脉象', 'pulse', 2, '脉诊脉象（可多值）', 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420030008, 'pulse_organ', '脉象对应器官', 'pulse', 2, '脉象关联脏腑', 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `modality` = VALUES(`modality`), `cardinality` = VALUES(`cardinality`),
  `remark` = VALUES(`remark`), `status` = VALUES(`status`);

-- ── 2. 字典项：体质 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031001, 'constitution', '平和质', '平和质', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031002, 'constitution', '气虚质', '气虚质', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031003, 'constitution', '阳虚质', '阳虚质', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031004, 'constitution', '阴虚质', '阴虚质', '', 4, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031005, 'constitution', '痰湿质', '痰湿质', '', 5, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031006, 'constitution', '湿热质', '湿热质', '', 6, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031007, 'constitution', '血瘀质', '血瘀质', '', 7, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031008, 'constitution', '气郁质', '气郁质', '', 8, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031009, 'constitution', '特禀质', '特禀质', '', 9, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 3. 字典项：证候（示例） ─────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031101, 'syndrome', '脾虚证', '脾虚证', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031102, 'syndrome', '肾阳虚衰证', '肾阳虚衰证', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031103, 'syndrome', '肝郁气滞证', '肝郁气滞证', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031104, 'syndrome', '气血两虚证', '气血两虚证', '', 4, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 4. 字典项：苔色 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031201, 'coating_color', '白苔', '白苔', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031202, 'coating_color', '黄苔', '黄苔', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031203, 'coating_color', '灰黑苔', '灰黑苔', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031204, 'coating_color', '少苔', '少苔', '', 4, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031205, 'coating_color', '无苔', '无苔', '', 5, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 5. 字典项：苔质 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031301, 'coating_quality', '薄苔', '薄苔', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031302, 'coating_quality', '厚苔', '厚苔', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031303, 'coating_quality', '腻苔', '腻苔', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031304, 'coating_quality', '燥苔', '燥苔', '', 4, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 6. 字典项：舌色 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031401, 'tongue_color', '淡白舌', '淡白舌', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031402, 'tongue_color', '淡红舌', '淡红舌', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031403, 'tongue_color', '红舌', '红舌', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031404, 'tongue_color', '紫舌', '紫舌', '', 4, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 7. 字典项：面色 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031501, 'complexion', '面色萎黄', '面色萎黄', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031502, 'complexion', '面色苍白', '面色苍白', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031503, 'complexion', '面色潮红', '面色潮红', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031504, 'complexion', '面色晦暗', '面色晦暗', '', 4, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 8. 字典项：脉象 ─────────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031601, 'pulse_pattern', '浮脉', '浮脉', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031602, 'pulse_pattern', '沉脉', '沉脉', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031603, 'pulse_pattern', '迟脉', '迟脉', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031604, 'pulse_pattern', '数脉', '数脉', '', 4, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031605, 'pulse_pattern', '滑脉', '滑脉', '', 5, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031606, 'pulse_pattern', '细脉', '细脉', '', 6, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031607, 'pulse_pattern', '弦脉', '弦脉', '', 7, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031608, 'pulse_pattern', '涩脉', '涩脉', '', 8, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- ── 9. 字典项：脉象器官 ─────────────────────────────────────────────────────
INSERT INTO `reg_medical_dict_item` (`id`, `dictcode`, `label`, `value`, `tagtype`, `ordinal`, `status`, `isdeleted`, `createby`, `createtime`, `modifyby`, `modifytime`)
VALUES
  (815380420031701, 'pulse_organ', '心', '心', '', 1, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031702, 'pulse_organ', '肝', '肝', '', 2, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031703, 'pulse_organ', '脾', '脾', '', 3, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031704, 'pulse_organ', '肺', '肺', '', 4, 1, 0, 0, NOW(6), 0, NOW(6)),
  (815380420031705, 'pulse_organ', '肾', '肾', '', 5, 1, 0, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `label` = VALUES(`label`), `ordinal` = VALUES(`ordinal`), `status` = VALUES(`status`);

-- 推荐类型请在 Console「推荐类型」页绑定医疗字典后自动同步；无需 SQL 写死。


-- =============================================================================
-- SOURCE: customer_console_menu.mysql.sql
-- =============================================================================
-- =============================================================================
-- 客户域 Console 菜单与按钮权限（sys_menu + sys_role_menu_relation）
-- 组件路径对应 client/src/views/{component}.vue
-- 菜单 id 段：920442132821701–747（15 位，与现有顶级菜单如 654442132821701 同位数）
-- 执行前请确认 id 不与现有 sys_menu 冲突；默认授予 roleid=1（超级管理员）
-- 执行后需清理菜单缓存或重启 Host
-- =============================================================================
SET NAMES utf8mb4;

-- 一级目录：客户中心
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821701, 0, '[0]', '客户中心', '', 'CustomerCenter', '/customer', 'CATALOG', 'Layout',
  1, 'customer-list', 'user', 0, 1, '', 45,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `routepath` = VALUES(`routepath`), `component` = VALUES(`component`),
  `redirect` = VALUES(`redirect`), `icon` = VALUES(`icon`), `ordinal` = VALUES(`ordinal`);

-- 历史客户
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821711, 920442132821701, '[0][920442132821701]', '历史客户', 'customer-search', 'CustomerList', 'customer-list', 'MENU', 'customer/customer/index',
  1, '', 'peoples', 1, 0, '', 1,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821712, 920442132821711, '[0][920442132821701][920442132821711]', '新增客户', 'customer-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821713, 920442132821711, '[0][920442132821701][920442132821711]', '修改客户', 'customer-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821714, 920442132821711, '[0][920442132821701][920442132821711]', '删除客户', 'customer-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- 调理模板（v1 已废弃，请用 regulation_strategy_menu.mysql.sql；勿再插入）
-- 见 regulation_drop_v1_template.mysql.sql 下线旧菜单

-- 匹配维度
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821731, 920442132821701, '[0][920442132821701]', '推荐类型', 'diagnosis-dimension-search', 'DiagnosisMatchDimension', 'diagnosis-match-dimension', 'MENU', 'customer/diagnosis-match-dimension/index',
  1, '', 'connection', 1, 0, '', 3,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821732, 920442132821731, '[0][920442132821701][920442132821731]', '新增维度', 'diagnosis-dimension-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821733, 920442132821731, '[0][920442132821701][920442132821731]', '修改维度', 'diagnosis-dimension-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821734, 920442132821731, '[0][920442132821701][920442132821731]', '删除维度', 'diagnosis-dimension-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821735, 920442132821731, '[0][920442132821701][920442132821731]', '新增子项', 'diagnosis-dimension-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821736, 920442132821731, '[0][920442132821701][920442132821731]', '修改子项', 'diagnosis-dimension-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6)),
(920442132821737, 920442132821731, '[0][920442132821701][920442132821731]', '删除子项', 'diagnosis-dimension-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- 医疗字典
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821741, 920442132821701, '[0][920442132821701]', '医疗字典', 'medical-dict-search', 'MedicalDict', 'medical-dict', 'MENU', 'customer/medical-dict/index',
  1, '', 'collection', 1, 0, '', 4,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821742, 920442132821741, '[0][920442132821701][920442132821741]', '新增字典', 'medical-dict-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821743, 920442132821741, '[0][920442132821701][920442132821741]', '修改字典', 'medical-dict-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821744, 920442132821741, '[0][920442132821701][920442132821741]', '删除字典', 'medical-dict-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821745, 920442132821741, '[0][920442132821701][920442132821741]', '新增字典项', 'medical-dict-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821746, 920442132821741, '[0][920442132821701][920442132821741]', '修改字典项', 'medical-dict-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6)),
(920442132821747, 920442132821741, '[0][920442132821701][920442132821741]', '删除字典项', 'medical-dict-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- 授予超级管理员角色（roleid=1，请按环境修改）
INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 1000, 1, `id`
FROM `sys_menu`
WHERE `id` BETWEEN 920442132821701 AND 920442132821747;


-- =============================================================================
-- SOURCE: customer_menus_fix.mysql.sql
-- =============================================================================
/*
  客户中心菜单一键修复（可重复执行）
  问题：旧版 regulation_strategy_menu 与医疗字典共用 id=741，导致菜单互盖、侧边栏看不到。

  执行后请：退出 Console 重新登录（或重启 Host 清菜单/权限缓存）

  ⚠ Windows 请勿用 PowerShell 管道执行本脚本（会乱码）。请用 Navicat / DataGrip /：
     mysql --default-character-set=utf8mb4 -u... -p... 库名 < customer_menus_fix.mysql.sql
  若已乱码，再执行 customer_menus_name_fix.mysql.sql

  预期侧边栏（客户中心）：
    - 历史客户
    - 推荐方案        → regulation-strategy
    - 推荐类型        → diagnosis-match-dimension（超管维护）
    - 输出维度        → regulation-output-channel（超管维护矩阵列）
    - 收费包          → regulation-entitlement-sku
    - 权益订单        → regulation-entitlement-order（手动开单）
    - 医疗字典

  注意：sys_menu.perm 最长 32 字符，收费包/权益订单权限码使用 regulation-ent-* 前缀。
*/
SET NAMES utf8mb4;

-- ── 1. 客户中心目录 ─────────────────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821701, 0, '[0]', '客户中心', '', 'CustomerCenter', '/customer', 'CATALOG', 'Layout',
  1, 'customer-list', 'user', 0, 1, '', 45,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `visible` = 1, `routepath` = VALUES(`routepath`), `component` = VALUES(`component`);

-- ── 2. 恢复医疗字典（id=741，曾被推荐方案脚本覆盖）────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821741, 920442132821701, '[0][920442132821701]', '医疗字典', 'medical-dict-search', 'MedicalDict', 'medical-dict', 'MENU', 'customer/medical-dict/index',
  1, '', 'collection', 1, 0, '', 4,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '医疗字典', `component` = 'customer/medical-dict/index', `perm` = 'medical-dict-search',
  `routepath` = 'medical-dict', `visible` = 1;

-- 恢复医疗字典按钮（742-747）
INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821742, 920442132821741, '[0][920442132821701][920442132821741]', '新增字典', 'medical-dict-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821743, 920442132821741, '[0][920442132821701][920442132821741]', '修改字典', 'medical-dict-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821744, 920442132821741, '[0][920442132821701][920442132821741]', '删除字典', 'medical-dict-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821745, 920442132821741, '[0][920442132821701][920442132821741]', '新增字典项', 'medical-dict-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821746, 920442132821741, '[0][920442132821701][920442132821741]', '修改字典项', 'medical-dict-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6)),
(920442132821747, 920442132821741, '[0][920442132821701][920442132821741]', '删除字典项', 'medical-dict-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`), `parentid` = 920442132821741;

-- 若 741 曾被改成推荐方案，删除挂在 741 下的错误 regulation 按钮（保留医疗字典按钮）
DELETE FROM `sys_role_menu_relation`
WHERE `menuid` IN (
  SELECT `id` FROM (
    SELECT `id` FROM `sys_menu`
    WHERE `parentid` = 920442132821741
      AND `perm` LIKE 'regulation-strategy%'
  ) t
);
DELETE FROM `sys_menu`
WHERE `parentid` = 920442132821741 AND `perm` LIKE 'regulation-strategy%';

-- ── 3. 推荐类型（731）──────────────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821731, 920442132821701, '[0][920442132821701]', '推荐类型', 'diagnosis-dimension-search', 'DiagnosisMatchDimension', 'diagnosis-match-dimension', 'MENU', 'customer/diagnosis-match-dimension/index',
  1, '', 'connection', 1, 0, '', 3,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '推荐类型', `component` = 'customer/diagnosis-match-dimension/index', `visible` = 1;

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821732, 920442132821731, '[0][920442132821701][920442132821731]', '新增推荐类型', 'diagnosis-dimension-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821733, 920442132821731, '[0][920442132821701][920442132821731]', '修改推荐类型', 'diagnosis-dimension-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821734, 920442132821731, '[0][920442132821701][920442132821731]', '删除推荐类型', 'diagnosis-dimension-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821735, 920442132821731, '[0][920442132821701][920442132821731]', '新增诊断结果', 'diagnosis-dimension-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821736, 920442132821731, '[0][920442132821701][920442132821731]', '修改诊断结果', 'diagnosis-dimension-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6)),
(920442132821737, 920442132821731, '[0][920442132821701][920442132821731]', '删除诊断结果', 'diagnosis-dimension-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- ── 3b. 输出维度（761）──────────────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821761, 920442132821701, '[0][920442132821701]', '输出维度', 'regulation-output-channel-search', 'RegulationOutputChannel', 'regulation-output-channel', 'MENU', 'customer/regulation-output-channel/index',
  1, '', 'grid', 1, 0, '', 5,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '输出维度', `component` = 'customer/regulation-output-channel/index', `visible` = 1;

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821762, 920442132821761, '[0][920442132821701][920442132821761]', '新增输出维度', 'regulation-output-channel-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821763, 920442132821761, '[0][920442132821701][920442132821761]', '修改输出维度', 'regulation-output-channel-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821764, 920442132821761, '[0][920442132821701][920442132821761]', '删除输出维度', 'regulation-output-channel-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- ── 3c. 收费包 SKU（771）────────────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821771, 920442132821701, '[0][920442132821701]', '收费包', 'regulation-ent-sku-search', 'RegulationEntitlementSku', 'regulation-entitlement-sku', 'MENU', 'customer/regulation-entitlement-sku/index',
  1, '', 'money', 1, 0, '', 6,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '收费包', `component` = 'customer/regulation-entitlement-sku/index', `visible` = 1;

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821772, 920442132821771, '[0][920442132821701][920442132821771]', '新增收费包', 'regulation-ent-sku-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821773, 920442132821771, '[0][920442132821701][920442132821771]', '修改收费包', 'regulation-ent-sku-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821774, 920442132821771, '[0][920442132821701][920442132821771]', '删除收费包', 'regulation-ent-sku-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- ── 3d. 权益订单（781）────────────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821781, 920442132821701, '[0][920442132821701]', '权益订单', 'regulation-ent-order-search', 'RegulationEntitlementOrder', 'regulation-entitlement-order', 'MENU', 'customer/regulation-entitlement-order/index',
  1, '', 'shopping-cart', 1, 0, '', 7,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '权益订单', `component` = 'customer/regulation-entitlement-order/index', `visible` = 1;

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821782, 920442132821781, '[0][920442132821701][920442132821781]', '手动开单', 'regulation-ent-order-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821783, 920442132821781, '[0][920442132821701][920442132821781]', '撤销权益', 'regulation-ent-grant-revoke', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- ── 4. 推荐方案（751，独立 ID）──────────────────────────────────────────
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821751, 920442132821701, '[0][920442132821701]', '推荐方案', 'regulation-strategy-search', 'RegulationStrategy', 'regulation-strategy', 'MENU', 'customer/regulation-strategy/index',
  1, '', 'guide', 1, 0, '', 2,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = '推荐方案', `component` = 'customer/regulation-strategy/index', `visible` = 1;

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821752, 920442132821751, '[0][920442132821701][920442132821751]', '新增方案', 'regulation-strategy-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821753, 920442132821751, '[0][920442132821701][920442132821751]', '修改方案', 'regulation-strategy-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821754, 920442132821751, '[0][920442132821701][920442132821751]', '删除方案', 'regulation-strategy-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821755, 920442132821751, '[0][920442132821701][920442132821751]', '发布方案', 'regulation-strategy-publish', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821756, 920442132821751, '[0][920442132821701][920442132821751]', '高级规则', 'regulation-strategy-advanced', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`), `parentid` = 920442132821751;

-- 清理误用 741 作为推荐方案主菜单的脏数据（仅删 perm 为 regulation-strategy-search 且 id=741 的错行，上面已覆盖为医疗字典）
-- 若存在孤立的旧 regulation 主菜单（其他 id），可按 perm 查：
-- SELECT id,name,component FROM sys_menu WHERE perm='regulation-strategy-search' AND id <> 920442132821751;

-- ── 5. 授予超级管理员 roleid=1 ───────────────────────────────────────────
INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 1000, 1, `id`
FROM `sys_menu`
WHERE `id` IN (
  920442132821701, 920442132821711, 920442132821712, 920442132821713, 920442132821714,
  920442132821731, 920442132821732, 920442132821733, 920442132821734, 920442132821735, 920442132821736, 920442132821737,
  920442132821741, 920442132821742, 920442132821743, 920442132821744, 920442132821745, 920442132821746, 920442132821747,
  920442132821751, 920442132821752, 920442132821753, 920442132821754, 920442132821755, 920442132821756,
  920442132821761, 920442132821762, 920442132821763, 920442132821764,
  920442132821771, 920442132821772, 920442132821773, 920442132821774,
  920442132821781, 920442132821782, 920442132821783
);

-- ── 6. 已有「输出维度」菜单的角色，补授增删改按钮（可重复执行）────────────
INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT DISTINCT m.id + r.roleid * 10000, r.roleid, m.id
FROM (SELECT DISTINCT roleid FROM `sys_role_menu_relation` WHERE menuid = 920442132821761) r
CROSS JOIN `sys_menu` m
WHERE m.id IN (920442132821762, 920442132821763, 920442132821764);


-- =============================================================================
-- SOURCE: customer_menus_name_fix.mysql.sql
-- =============================================================================
/*
  修复客户中心菜单中文名称乱码（可重复执行）
  请用 Navicat / DataGrip / mysql --default-character-set=utf8mb4 执行，勿用 PowerShell 管道。
*/
SET NAMES utf8mb4;

UPDATE `sys_menu` SET `name` = '客户中心' WHERE `id` = 920442132821701;

UPDATE `sys_menu` SET `name` = '历史客户' WHERE `id` = 920442132821711;
UPDATE `sys_menu` SET `name` = '新增客户' WHERE `id` = 920442132821712;
UPDATE `sys_menu` SET `name` = '修改客户' WHERE `id` = 920442132821713;
UPDATE `sys_menu` SET `name` = '删除客户' WHERE `id` = 920442132821714;

UPDATE `sys_menu` SET `name` = '推荐类型' WHERE `id` = 920442132821731;
UPDATE `sys_menu` SET `name` = '新增推荐类型' WHERE `id` = 920442132821732;
UPDATE `sys_menu` SET `name` = '修改推荐类型' WHERE `id` = 920442132821733;
UPDATE `sys_menu` SET `name` = '删除推荐类型' WHERE `id` = 920442132821734;
UPDATE `sys_menu` SET `name` = '新增诊断结果' WHERE `id` = 920442132821735;
UPDATE `sys_menu` SET `name` = '修改诊断结果' WHERE `id` = 920442132821736;
UPDATE `sys_menu` SET `name` = '删除诊断结果' WHERE `id` = 920442132821737;

UPDATE `sys_menu` SET `name` = '医疗字典' WHERE `id` = 920442132821741;
UPDATE `sys_menu` SET `name` = '新增字典' WHERE `id` = 920442132821742;
UPDATE `sys_menu` SET `name` = '修改字典' WHERE `id` = 920442132821743;
UPDATE `sys_menu` SET `name` = '删除字典' WHERE `id` = 920442132821744;
UPDATE `sys_menu` SET `name` = '新增字典项' WHERE `id` = 920442132821745;
UPDATE `sys_menu` SET `name` = '修改字典项' WHERE `id` = 920442132821746;
UPDATE `sys_menu` SET `name` = '删除字典项' WHERE `id` = 920442132821747;

UPDATE `sys_menu` SET `name` = '推荐方案' WHERE `id` = 920442132821751;
UPDATE `sys_menu` SET `name` = '新增方案' WHERE `id` = 920442132821752;
UPDATE `sys_menu` SET `name` = '修改方案' WHERE `id` = 920442132821753;
UPDATE `sys_menu` SET `name` = '删除方案' WHERE `id` = 920442132821754;
UPDATE `sys_menu` SET `name` = '发布方案' WHERE `id` = 920442132821755;
UPDATE `sys_menu` SET `name` = '高级规则' WHERE `id` = 920442132821756;

UPDATE `sys_menu` SET `name` = '输出维度' WHERE `id` = 920442132821761;
UPDATE `sys_menu` SET `name` = '新增输出维度' WHERE `id` = 920442132821762;
UPDATE `sys_menu` SET `name` = '修改输出维度' WHERE `id` = 920442132821763;
UPDATE `sys_menu` SET `name` = '删除输出维度' WHERE `id` = 920442132821764;


-- =============================================================================
-- SOURCE: regulation_strategy_menu.mysql.sql
-- =============================================================================
-- 推荐方案 v2 Console 菜单（客户中心下，ID 段 751-756，避免与医疗字典 741 冲突）
SET NAMES utf8mb4;

INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821751, 920442132821701, '[0][920442132821701]', '推荐方案', 'regulation-strategy-search', 'RegulationStrategy', 'regulation-strategy', 'MENU', 'customer/regulation-strategy/index',
  1, '', 'guide', 1, 0, '', 2,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`),
  `routepath` = VALUES(`routepath`), `parentid` = VALUES(`parentid`), `parentids` = VALUES(`parentids`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821752, 920442132821751, '[0][920442132821701][920442132821751]', '新增方案', 'regulation-strategy-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821753, 920442132821751, '[0][920442132821701][920442132821751]', '修改方案', 'regulation-strategy-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821754, 920442132821751, '[0][920442132821701][920442132821751]', '删除方案', 'regulation-strategy-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821755, 920442132821751, '[0][920442132821701][920442132821751]', '发布方案', 'regulation-strategy-publish', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6)),
(920442132821756, 920442132821751, '[0][920442132821701][920442132821751]', '高级规则', 'regulation-strategy-advanced', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`), `parentid` = VALUES(`parentid`);

INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 2000, 1, `id`
FROM `sys_menu`
WHERE `id` BETWEEN 920442132821751 AND 920442132821756;


-- =============================================================================
-- SOURCE: regulation_strategy_menu_ux.mysql.sql
-- =============================================================================
-- 推荐方案菜单 UX 补丁（可重复执行，配合 customer_menus_fix.mysql.sql）
SET NAMES utf8mb4;

UPDATE `sys_menu` SET `name` = '推荐方案' WHERE `id` = 920442132821751;
UPDATE `sys_menu` SET `name` = '推荐类型' WHERE `id` = 920442132821731;

INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT 920442132821756 + 2000, 1, 920442132821756
FROM DUAL;


-- =============================================================================
-- SOURCE: diagnosis_dimension_menu_rename.mysql.sql
-- =============================================================================
-- 匹配维度菜单更名为「推荐类型」（超级管理员维护，可重复执行）
SET NAMES utf8mb4;

UPDATE `sys_menu` SET `name` = '推荐类型' WHERE `id` = 920442132821731;

UPDATE `sys_menu` SET `name` = '新增推荐类型' WHERE `id` = 920442132821732;
UPDATE `sys_menu` SET `name` = '修改推荐类型' WHERE `id` = 920442132821733;
UPDATE `sys_menu` SET `name` = '删除推荐类型' WHERE `id` = 920442132821734;
UPDATE `sys_menu` SET `name` = '新增诊断结果' WHERE `id` = 920442132821735;
UPDATE `sys_menu` SET `name` = '修改诊断结果' WHERE `id` = 920442132821736;
UPDATE `sys_menu` SET `name` = '删除诊断结果' WHERE `id` = 920442132821737;


-- =============================================================================
-- SOURCE: llm_profile_menu.mysql.sql
-- =============================================================================
/*
  LLM 模型菜单（客户中心）
  可重复执行；perm 控制在 32 字内
*/
SET NAMES utf8mb4;

INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821791, 920442132821701, '[0][920442132821701]', 'LLM 模型', 'llm-profile-search', 'LlmProfile', 'llm-profile', 'MENU', 'customer/llm-profile/index',
  1, '', 'cpu', 1, 0, '', 8,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = 'LLM 模型', `component` = 'customer/llm-profile/index', `visible` = 1, `perm` = 'llm-profile-search';

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821792, 920442132821791, '[0][920442132821701][920442132821791]', '新增模型', 'llm-profile-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821793, 920442132821791, '[0][920442132821701][920442132821791]', '修改模型', 'llm-profile-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821794, 920442132821791, '[0][920442132821701][920442132821791]', '删除模型', 'llm-profile-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821795, 920442132821791, '[0][920442132821701][920442132821791]', '绑定客户', 'llm-profile-bind', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 1000, 1, `id`
FROM `sys_menu`
WHERE `id` IN (
  920442132821791, 920442132821792, 920442132821793, 920442132821794, 920442132821795
);


-- =============================================================================
-- SOURCE: llm_prompt_menu.mysql.sql
-- =============================================================================
/*
  LLM 提示词菜单（客户中心 · 营业域差异化）
  可重复执行；perm 控制在 32 字内
*/
SET NAMES utf8mb4;

INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132821801, 920442132821701, '[0][920442132821701]', 'LLM 提示词', 'llm-prompt-search', 'LlmPrompt', 'llm-prompt', 'MENU', 'customer/llm-prompt/index',
  1, '', 'edit', 1, 0, '', 9,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = 'LLM 提示词', `component` = 'customer/llm-prompt/index', `visible` = 1, `perm` = 'llm-prompt-search';

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132821802, 920442132821801, '[0][920442132821701][920442132821801]', '新增提示词', 'llm-prompt-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132821803, 920442132821801, '[0][920442132821701][920442132821801]', '修改提示词', 'llm-prompt-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6)),
(920442132821804, 920442132821801, '[0][920442132821701][920442132821801]', '删除提示词', 'llm-prompt-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3, 0, NOW(6), 0, NOW(6)),
(920442132821805, 920442132821801, '[0][920442132821701][920442132821801]', '绑定客户', 'llm-prompt-bind', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 1000, 1, `id`
FROM `sys_menu`
WHERE `id` IN (
  920442132821801, 920442132821802, 920442132821803, 920442132821804, 920442132821805
);


-- =============================================================================
-- SOURCE: tenant_private_deploy.mysql.sql
-- =============================================================================
/*
  私有化租户库 · 安装清单（裁剪版 ERP + 租户镜像 + 规则编辑）

  建议库名：nxai_tenant_{code}（与客户 Device Host 同库）

  安装顺序（在空库上依次执行）：
  1. masterdata.mysql.sql 中仅「规则/字典/维度」相关表 — 见 tenant_regulation_bundle.mysql.sql
  2. devices.mysql.sql
  3. devices_domain.mysql.sql（或 patient + diagnosis_route + tongue/face/pulse 分脚本）
  4. tenant_runtime.mysql.sql（tn_* 平台下发镜像 + Outbox）

  不包含：Sales / SupplyChain / Manufacturing / 平台 aiRegionConfig 主数据表
  算法/Integration/Brain 端点由平台 Provision 写入 tn_runtime_config / tn_algorithm_snapshot

  见 docs/customer-unified-model.md · docs/ai-regulation-config-sync.md
*/
SET NAMES utf8mb4;

-- 本文件为安装说明占位；实际 DDL 见各子脚本。
-- 执行示例：
--   mysql -u root -p nxai_tenant_demo < docs/sql/tenant_regulation_bundle.mysql.sql
--   mysql -u root -p nxai_tenant_demo < docs/sql/devices.mysql.sql
--   mysql -u root -p nxai_tenant_demo < docs/sql/devices_domain.mysql.sql
--   mysql -u root -p nxai_tenant_demo < docs/sql/tenant_runtime.mysql.sql

SELECT 'tenant_private_deploy: run tenant_regulation_bundle + devices + devices_domain + tenant_runtime' AS install_hint;


-- =============================================================================
-- SOURCE: tenant_regulation_bundle.mysql.sql
-- =============================================================================
/*
  私有化租户 · 规则/推荐产品编辑域（reg_* 子集）
  客户在租户 Console 自行维护；发布时组装 RegulationSnapshot 推 AI 大脑

  表与平台 Central masterdata 结构一致，便于复用 NXAI.Customer 模块
  可重复执行
*/
SET NAMES utf8mb4;

-- 自 masterdata.mysql.sql 抽取：医疗字典、匹配维度、调理模板
-- 若已执行完整 masterdata.mysql.sql 可跳过本脚本

CREATE TABLE IF NOT EXISTS `reg_medical_dict` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '字典编码',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '字典名称',
  `dicttype` int NOT NULL DEFAULT 0 COMMENT '字典类型',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_medical_dict_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='医疗业务字典';

CREATE TABLE IF NOT EXISTS `reg_medical_dict_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `dictcode` varchar(32) NOT NULL COMMENT '字典编码',
  `value` varchar(64) NOT NULL DEFAULT '' COMMENT '字典项值',
  `label` varchar(128) NOT NULL DEFAULT '' COMMENT '显示名',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_medical_dict_item_dict_value` (`dictcode`, `value`),
  KEY `ix_reg_medical_dict_item_dictcode` (`dictcode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='医疗业务字典项';

CREATE TABLE IF NOT EXISTS `reg_diagnosis_match_dimension` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '维度编码',
  `name` varchar(64) NOT NULL COMMENT '维度名称',
  `dictcode` varchar(32) NOT NULL DEFAULT '' COMMENT '关联医疗字典编码',
  `reportfieldkey` varchar(64) NOT NULL DEFAULT '' COMMENT 'AI 报告字段键',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_diagnosis_match_dimension_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='诊断匹配维度';

CREATE TABLE IF NOT EXISTS `reg_diagnosis_match_dimension_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `matchdimensionid` bigint NOT NULL COMMENT '诊断匹配维度 Id',
  `code` varchar(32) NOT NULL COMMENT '子项编码',
  `name` varchar(64) NOT NULL COMMENT '子项名称',
  `matchvalue` varchar(64) NOT NULL DEFAULT '' COMMENT '匹配值',
  `matchlabel` varchar(64) NOT NULL DEFAULT '' COMMENT '显示名',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_diagnosis_match_dimension_item_code` (`code`),
  KEY `ix_reg_diagnosis_match_dimension_item_dimensionid` (`matchdimensionid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='诊断匹配维度子项';

CREATE TABLE IF NOT EXISTS `reg_template` (
  `id` bigint NOT NULL COMMENT '主键',
  `code` varchar(32) NOT NULL COMMENT '模板编码',
  `name` varchar(128) NOT NULL COMMENT '模板名称',
  `scopetype` int NOT NULL COMMENT '作用域（RegulationTemplateScopeType：Global/Customer）',
  `customerid` bigint NULL COMMENT 'Legacy 客户 Id（ScopeType=Customer 时必填）',
  `devicemodelmaterialid` bigint NULL COMMENT '设备型号物料 Id',
  `matchdimensionid` bigint NOT NULL COMMENT '主匹配维度 Id',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否平台兜底模板',
  `version` varchar(16) NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL COMMENT '生效开始时间',
  `effectiveto` datetime(6) NULL COMMENT '生效结束时间',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_reg_template_code` (`code`),
  KEY `ix_reg_template_matchdimensionid` (`matchdimensionid`),
  KEY `ix_reg_template_customerid` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理方案主模板';

CREATE TABLE IF NOT EXISTS `reg_template_item` (
  `id` bigint NOT NULL COMMENT '主键',
  `templateid` bigint NOT NULL COMMENT '主模板 Id',
  `dimensionitemid` bigint NOT NULL COMMENT '平台维度子项 Id',
  `itemtype` int NOT NULL COMMENT '输出类型（RegulationTemplateItemType）',
  `title` varchar(128) NOT NULL DEFAULT '' COMMENT '输出标题',
  `content` varchar(4000) NOT NULL DEFAULT '' COMMENT '预设内容',
  `presetjson` mediumtext NOT NULL COMMENT '结构化预设 JSON（含产品池）',
  `relatedmaterialid` bigint NULL COMMENT '关联物料 Id',
  `sortno` int NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`),
  KEY `ix_reg_template_item_templateid` (`templateid`),
  KEY `ix_reg_template_item_dimensionitemid` (`dimensionitemid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理方案模板输出项';

-- 租户侧本地客户主档占位（仅规则 scope 引用；可与平台 customerId 对齐）
CREATE TABLE IF NOT EXISTS `md_customer` (
  `id` bigint NOT NULL COMMENT '主键（与平台 md_customer.id 对齐）',
  `code` varchar(32) NOT NULL DEFAULT '' COMMENT '客户编码',
  `name` varchar(128) NOT NULL DEFAULT '' COMMENT '客户名称',
  `customerstatus` tinyint NOT NULL DEFAULT 1 COMMENT '状态',
  `iscustomized` tinyint(1) NOT NULL DEFAULT 0,
  `isprivatedeploy` tinyint(1) NOT NULL DEFAULT 1,
  `remark` varchar(512) NOT NULL DEFAULT '',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_md_customer_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户本地客户占位（Provision 写入 id/code/name）';


-- =============================================================================
-- SOURCE: tenant_runtime.mysql.sql
-- =============================================================================
/*
  私有化租户 · 平台下发运行时镜像（tn_*）
  见 docs/customer-unified-model.md · docs/ai-regulation-config-sync.md

  用途：
  - 平台 Provision 写入；租户 Device Host 只读查询
  - 诊测时组装 algorithmSnapshot、Brain/Integration 端点
  - 不替代 reg_*（规则内容由客户在租户库自行维护）

  约定：单库 MySQL；列名全小写；逻辑 Id 引用，不加外键
  可重复执行
*/
SET NAMES utf8mb4;

-- ── 1. 租户运行时总表（1 行 / 租户实例，customerid 为平台商业客户 Id）────────
CREATE TABLE IF NOT EXISTS `tn_runtime_config` (
  `id`                    bigint        NOT NULL COMMENT '主键（可与 customerid 相同或独立）',
  `customerid`            bigint        NOT NULL COMMENT '平台商业客户 Id（→ md_customer.id）',
  `tenantcode`            varchar(32)   NOT NULL DEFAULT '' COMMENT '租户编码（Provision 标识）',
  `serviceregionid`       bigint        NOT NULL DEFAULT 0 COMMENT '绑定的服务区域（平台 aiRegionConfig）',
  `serviceregioncode`     varchar(16)   NOT NULL DEFAULT '' COMMENT '服务区域编码快照',
  `apibaseurl`            varchar(256)  NOT NULL DEFAULT '' COMMENT '本租户 Device/API 根地址',
  `integrationbaseurl`    varchar(256)  NOT NULL DEFAULT '' COMMENT '平台 NXAI.Integration 根地址',
  `brainbaseurl`          varchar(256)  NOT NULL DEFAULT '' COMMENT '平台 AI 大脑 API 根地址',
  `uploadbaseurl`         varchar(256)  NOT NULL DEFAULT '' COMMENT '上传服务根地址（可选）',
  `llmprofilecode`        varchar(32)   NOT NULL DEFAULT '' COMMENT 'LLM 配置编码（Brain 侧解析）',
  `llmconfigjson`         json          NULL COMMENT 'LLM 参数快照（temperature 等）',
  `provisionversion`      bigint        NOT NULL DEFAULT 0 COMMENT 'Provision 版本号（递增）',
  `provisionedat`         datetime(6)   NULL COMMENT '最近一次 Provision 时间',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=正常 2=停用',
  `remark`                varchar(512)  NOT NULL DEFAULT '',
  `createby`              bigint        NOT NULL DEFAULT 0,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby`              bigint        NOT NULL DEFAULT 0,
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tn_runtime_config_customerid` (`customerid`),
  KEY `ix_tn_runtime_config_tenantcode` (`tenantcode`),
  KEY `ix_tn_runtime_config_region` (`serviceregionid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户运行时配置（平台 Provision 镜像）';

-- ── 2. 算法快照（按模态；Device 诊测组 algorithmSnapshot）────────────────────
CREATE TABLE IF NOT EXISTS `tn_algorithm_snapshot` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL COMMENT '平台商业客户 Id',
  `modality`              int           NOT NULL COMMENT '诊测模态 1舌 2面 3脉 4穴位',
  `configid`              bigint        NOT NULL DEFAULT 0 COMMENT '平台 md_algorithm_config.id 快照',
  `providerid`            bigint        NOT NULL DEFAULT 0 COMMENT '平台 md_algorithm_provider.id 快照',
  `providercode`          varchar(32)   NOT NULL DEFAULT '' COMMENT 'Provider 编码',
  `providername`          varchar(128)  NOT NULL DEFAULT '' COMMENT 'Provider 名称快照',
  `endpoint`              varchar(512)  NOT NULL DEFAULT '' COMMENT '厂商 Endpoint 快照',
  `configjson`            varchar(4000) NOT NULL DEFAULT '{}' COMMENT '扩展配置（含 credentials 等）',
  `snapshotjson`          json          NOT NULL COMMENT '完整 algorithmSnapshot JSON（Integration 请求体字段）',
  `provisionversion`      bigint        NOT NULL DEFAULT 0 COMMENT '对应 tn_runtime_config.provisionversion',
  `isactive`              tinyint(1)    NOT NULL DEFAULT 1 COMMENT '当前模态是否生效',
  `effectivefrom`         datetime(6)   NULL COMMENT '生效开始',
  `effectiveto`           datetime(6)   NULL COMMENT '生效结束',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tn_algorithm_snapshot_customer_modality` (`customerid`, `modality`),
  KEY `ix_tn_algorithm_snapshot_provider` (`providercode`),
  KEY `ix_tn_algorithm_snapshot_version` (`customerid`, `provisionversion`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户算法快照（平台下发，Device 只读）';

-- ── 3. ASR 快照（可选，按区域下发）──────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `tn_asr_snapshot` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL COMMENT '平台商业客户 Id',
  `configid`              bigint        NOT NULL DEFAULT 0 COMMENT '平台 md_asr_config.id 快照',
  `name`                  varchar(64)   NOT NULL DEFAULT '' COMMENT '配置名称',
  `wssurl`                varchar(512)  NOT NULL DEFAULT '' COMMENT 'WSS 地址',
  `httpendpoint`          varchar(512)  NOT NULL DEFAULT '' COMMENT 'HTTP 端点',
  `configjson`            varchar(4000) NOT NULL DEFAULT '{}',
  `snapshotjson`          json          NULL COMMENT '完整 ASR 配置 JSON',
  `provisionversion`      bigint        NOT NULL DEFAULT 0,
  `isactive`              tinyint(1)    NOT NULL DEFAULT 1,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tn_asr_snapshot_customer` (`customerid`),
  KEY `ix_tn_asr_snapshot_version` (`customerid`, `provisionversion`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户 ASR 快照（平台下发）';

-- ── 4. Provision 同步日志 ───────────────────────────────────────────────────
CREATE TABLE IF NOT EXISTS `tn_provision_log` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL,
  `provisionversion`      bigint        NOT NULL DEFAULT 0 COMMENT '本次版本号',
  `sourcetype`            tinyint       NOT NULL DEFAULT 1 COMMENT '1=平台推送 2=手工导入',
  `sourcehost`            varchar(128)  NOT NULL DEFAULT '' COMMENT '平台 Host 标识',
  `payloadchecksum`       varchar(128)  NOT NULL DEFAULT '' COMMENT '下发包 checksum',
  `status`                tinyint       NOT NULL DEFAULT 1 COMMENT '1=成功 2=失败 3=部分成功',
  `errormessage`          varchar(512)  NOT NULL DEFAULT '',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  KEY `ix_tn_provision_log_customer_time` (`customerid`, `createtime`),
  KEY `ix_tn_provision_log_version` (`customerid`, `provisionversion`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='租户 Provision 同步日志';

-- ── 5. 调理规则发布 Outbox（租户 → AI 大脑）──────────────────────────────────
CREATE TABLE IF NOT EXISTS `tn_regulation_publish_outbox` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `customerid`            bigint        NOT NULL COMMENT '平台商业客户 Id',
  `templateid`            bigint        NOT NULL DEFAULT 0 COMMENT '源 reg_template.id',
  `snapshotid`            varchar(64)   NOT NULL DEFAULT '' COMMENT '生成的 snapshotId（UUID）',
  `version`               varchar(32)   NOT NULL DEFAULT '' COMMENT '版本号 yyyyMMddHHmmss 等',
  `scopetype`             int           NOT NULL DEFAULT 0 COMMENT 'RegulationTemplateScopeType',
  `payloadjson`           json          NOT NULL COMMENT 'RegulationSnapshot 完整 JSON',
  `checksum`              varchar(128)  NOT NULL DEFAULT '' COMMENT 'sha256 等',
  `brainbaseurl`          varchar(256)  NOT NULL DEFAULT '' COMMENT '推送目标 Brain 根地址',
  `pushstatus`            tinyint       NOT NULL DEFAULT 0 COMMENT '0=待推送 1=成功 2=失败 3=重试中',
  `retrycount`            int           NOT NULL DEFAULT 0,
  `nextretrytime`         datetime(6)   NULL,
  `lasterrormessage`      varchar(512)  NOT NULL DEFAULT '',
  `publishedat`           datetime(6)   NULL COMMENT '规则发布业务时间',
  `pushedat`              datetime(6)   NULL COMMENT 'Brain 确认接收时间',
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tn_regulation_outbox_snapshotid` (`snapshotid`),
  KEY `ix_tn_regulation_outbox_push` (`pushstatus`, `nextretrytime`),
  KEY `ix_tn_regulation_outbox_customer` (`customerid`, `createtime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='调理规则快照推送 Outbox（租户侧）';

-- ── 6. DeviceRegistry 推送 Outbox（租户 → AI 大脑）──────────────────────────
CREATE TABLE IF NOT EXISTS `tn_device_registry_outbox` (
  `id`                    bigint        NOT NULL COMMENT '主键',
  `deviceid`              bigint        NOT NULL COMMENT '设备 Id',
  `customerid`            bigint        NOT NULL COMMENT '平台商业客户 Id',
  `tenantcode`            varchar(32)   NOT NULL DEFAULT '',
  `devicemodelmaterialid` bigint        NULL COMMENT '机型物料 Id',
  `tenantapibaseurl`      varchar(256)  NOT NULL DEFAULT '',
  `payloadjson`           json          NOT NULL COMMENT 'DeviceRegistry PATCH 请求体',
  `pushstatus`            tinyint       NOT NULL DEFAULT 0 COMMENT '0=待推送 1=成功 2=失败',
  `retrycount`            int           NOT NULL DEFAULT 0,
  `nextretrytime`         datetime(6)   NULL,
  `lasterrormessage`      varchar(512)  NOT NULL DEFAULT '',
  `pushedat`              datetime(6)   NULL,
  `createtime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime`            datetime(6)   NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_tn_device_registry_outbox_deviceid` (`deviceid`),
  KEY `ix_tn_device_registry_outbox_push` (`pushstatus`, `nextretrytime`),
  KEY `ix_tn_device_registry_outbox_customer` (`customerid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='设备注册推送 Outbox（租户 → Brain DeviceRegistry）';

SET FOREIGN_KEY_CHECKS = 1;
