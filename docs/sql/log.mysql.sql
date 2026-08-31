/*
  NXAI 日志库 · SysLogDb（login_log / operation_log）
  独立库建议名：nxai_syslog（与业务库隔离）
  对应实体：NXAI.Shared.Repository.DapperEntities.LoginLog / OperationLog
  可重复执行
*/
SET NAMES utf8mb4;

CREATE TABLE IF NOT EXISTS `login_log` (
  `id` bigint NOT NULL COMMENT '主键',
  `device` varchar(256) NOT NULL DEFAULT '' COMMENT '登录设备',
  `message` varchar(1024) NOT NULL DEFAULT '' COMMENT '消息',
  `succeed` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否成功',
  `statuscode` int NOT NULL DEFAULT 0 COMMENT 'HTTP 状态码',
  `userid` bigint NOT NULL DEFAULT 0 COMMENT '用户 Id',
  `account` varchar(64) NOT NULL DEFAULT '' COMMENT '账号',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '姓名',
  `remoteipaddress` varchar(64) NOT NULL DEFAULT '' COMMENT '客户端 IP',
  `executiontime` int NOT NULL DEFAULT 0 COMMENT '耗时(ms)',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT '创建时间',
  PRIMARY KEY (`id`),
  KEY `ix_login_log_userid_createtime` (`userid`, `createtime`),
  KEY `ix_login_log_account_createtime` (`account`, `createtime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='登录日志';

CREATE TABLE IF NOT EXISTS `operation_log` (
  `id` bigint NOT NULL COMMENT '主键',
  `classname` varchar(256) NOT NULL DEFAULT '' COMMENT 'Controller 类名',
  `logname` varchar(128) NOT NULL DEFAULT '' COMMENT '业务日志名',
  `logtype` varchar(64) NOT NULL DEFAULT '' COMMENT '日志类型',
  `message` mediumtext NULL COMMENT '详情',
  `method` varchar(128) NOT NULL DEFAULT '' COMMENT '方法名',
  `succeed` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否成功',
  `userid` bigint NOT NULL DEFAULT 0 COMMENT '操作人 Id',
  `account` varchar(64) NOT NULL DEFAULT '' COMMENT '账号',
  `name` varchar(64) NOT NULL DEFAULT '' COMMENT '姓名',
  `remoteipaddress` varchar(64) NOT NULL DEFAULT '' COMMENT '客户端 IP',
  `executiontime` int NOT NULL DEFAULT 0 COMMENT '耗时(ms)',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT '创建时间',
  PRIMARY KEY (`id`),
  KEY `ix_operation_log_userid_createtime` (`userid`, `createtime`),
  KEY `ix_operation_log_classname_createtime` (`classname`, `createtime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='操作日志';
