/*
 Navicat Premium Data Transfer

 Source Server         : 本地sql
 Source Server Type    : MySQL
 Source Server Version : 50733
 Source Host           : localhost:3306
 Source Schema         : nx_devices_erp

 Target Server Type    : MySQL
 Target Server Version : 50733
 File Encoding         : 65001

 Date: 30/07/2026 09:51:12
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for cap.published
-- ----------------------------
DROP TABLE IF EXISTS `cap.published`;
CREATE TABLE `cap.published`  (
  `Id` bigint(20) NOT NULL,
  `Version` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Name` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Content` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Retries` int(11) NULL DEFAULT NULL,
  `Added` datetime(0) NOT NULL,
  `ExpiresAt` datetime(0) NULL DEFAULT NULL,
  `StatusName` varchar(40) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_Version_ExpiresAt_StatusName`(`Version`, `ExpiresAt`, `StatusName`) USING BTREE,
  INDEX `IX_ExpiresAt_StatusName`(`ExpiresAt`, `StatusName`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of cap.published
-- ----------------------------

-- ----------------------------
-- Table structure for cap.received
-- ----------------------------
DROP TABLE IF EXISTS `cap.received`;
CREATE TABLE `cap.received`  (
  `Id` bigint(20) NOT NULL,
  `Version` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Name` varchar(400) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Group` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Content` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Retries` int(11) NULL DEFAULT NULL,
  `Added` datetime(0) NOT NULL,
  `ExpiresAt` datetime(0) NULL DEFAULT NULL,
  `StatusName` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_Version_ExpiresAt_StatusName`(`Version`, `ExpiresAt`, `StatusName`) USING BTREE,
  INDEX `IX_ExpiresAt_StatusName`(`ExpiresAt`, `StatusName`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of cap.received
-- ----------------------------
INSERT INTO `cap.received` VALUES (416362965904945153, '1.0.0.0', 'nxai.diagnosis.analyze.requested', 'cap.integration-host.dev.1.0.0.0', '{\"Headers\":{\"cap-callback-name\":null,\"cap-corr-id\":\"4424566572436746242\",\"cap-corr-seq\":\"0\",\"cap-msg-id\":\"4424566572436746242\",\"cap-msg-name\":\"nxai.diagnosis.analyze.requested\",\"cap-msg-type\":\"DeviceAnalyzeRequestedMessage\",\"cap-senttime\":\"07/24/2026 11:56:25\",\"cap-msg-group\":\"cap.integration-host.dev.1.0.0.0\",\"cap-exec-instance-id\":\"DESKTOP-5M5QSL5\",\"cap-exception\":\"SubscriberNotFoundException--\\u003EMessage (Name:nxai.diagnosis.analyze.requested,Group:cap.integration-host.dev.1.0.0.0) can not be found subscriber.\\r\\n see: https://github.com/dotnetcore/CAP/issues/63\"},\"Value\":{\"RequestId\":\"5db05a72b4964f1e9d24da33a14ac7a0\",\"SessionId\":830259950293061,\"DeviceId\":815370652161285,\"Modality\":\"face\",\"Action\":\"analyze\",\"Images\":{\"Front\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/71b0dd61bb644fac99af34cf07535325.jpg\",\"Bottom\":null,\"Left\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/423af21ffb9042f487b306bd9c9ff96f.jpg\",\"Right\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/968859bb8bcb4a69a881e5bf5924b412.jpg\"},\"Gender\":null,\"PulsePayload\":null,\"AlgorithmSnapshot\":{\"ProviderId\":815427852752133,\"ProviderCode\":\"AL-Face\",\"Modality\":2,\"Endpoint\":\"\",\"ConfigJson\":\"{}\",\"VendorType\":\"AL-Face\",\"Credentials\":{\"Key\":\"\",\"Secret\":\"\"}},\"PublishedAt\":\"2026-07-24T03:56:25.2575461Z\"}}', 51, '2026-07-24 15:59:03', '2026-08-08 15:59:03', 'Failed');
INSERT INTO `cap.received` VALUES (2172766758743830529, '1.0.0.0', 'nxai.diagnosis.analyze.requested', 'cap.integration-host.dev.1.0.0.0', '{\"Headers\":{\"cap-callback-name\":null,\"cap-corr-id\":\"4424566572436746242\",\"cap-corr-seq\":\"0\",\"cap-msg-id\":\"4424566572436746242\",\"cap-msg-name\":\"nxai.diagnosis.analyze.requested\",\"cap-msg-type\":\"DeviceAnalyzeRequestedMessage\",\"cap-senttime\":\"07/24/2026 11:56:25\",\"cap-msg-group\":\"cap.integration-host.dev.1.0.0.0\",\"cap-exec-instance-id\":\"DESKTOP-5M5QSL5\",\"cap-exception\":\"SubscriberNotFoundException--\\u003EMessage (Name:nxai.diagnosis.analyze.requested,Group:cap.integration-host.dev.1.0.0.0) can not be found subscriber.\\r\\n see: https://github.com/dotnetcore/CAP/issues/63\"},\"Value\":{\"RequestId\":\"5db05a72b4964f1e9d24da33a14ac7a0\",\"SessionId\":830259950293061,\"DeviceId\":815370652161285,\"Modality\":\"face\",\"Action\":\"analyze\",\"Images\":{\"Front\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/71b0dd61bb644fac99af34cf07535325.jpg\",\"Bottom\":null,\"Left\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/423af21ffb9042f487b306bd9c9ff96f.jpg\",\"Right\":\"https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/968859bb8bcb4a69a881e5bf5924b412.jpg\"},\"Gender\":null,\"PulsePayload\":null,\"AlgorithmSnapshot\":{\"ProviderId\":815427852752133,\"ProviderCode\":\"AL-Face\",\"Modality\":2,\"Endpoint\":\"\",\"ConfigJson\":\"{}\",\"VendorType\":\"AL-Face\",\"Credentials\":{\"Key\":\"\",\"Secret\":\"\"}},\"PublishedAt\":\"2026-07-24T03:56:25.2575461Z\"}}', 51, '2026-07-24 11:56:25', '2026-08-08 11:56:25', 'Failed');

-- ----------------------------
-- Table structure for dev_device
-- ----------------------------
DROP TABLE IF EXISTS `dev_device`;
CREATE TABLE `dev_device`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `productsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '成品 SN',
  `androidmainboardsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '安卓主板 SN',
  `pulsemainboardsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '脉诊主板 SN',
  `productid` bigint(20) NOT NULL COMMENT '成品 Id',
  `productunitid` bigint(20) NULL DEFAULT NULL COMMENT '生产 Unit Id',
  `stockinboundid` bigint(20) NULL DEFAULT NULL COMMENT '生产入库单 Id',
  `hardwareprofilejson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '{}' COMMENT '硬件能力快照 JSON',
  `usageenabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否已开启使用（销售出库后）',
  `usageenabledat` datetime(6) NULL DEFAULT NULL COMMENT '开启使用时间',
  `stockoutboundid` bigint(20) NULL DEFAULT NULL COMMENT '开通使用的出库单 Id',
  `activated` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否已客户激活',
  `activatedat` datetime(6) NULL DEFAULT NULL COMMENT '客户激活时间',
  `serviceregionid` bigint(20) NULL DEFAULT NULL COMMENT '服务区域 Id',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT '商业客户 Id（→ md_customer）',
  `devicestatus` int(11) NOT NULL DEFAULT 1 COMMENT '设备状态 DeviceStatus',
  `authtoken` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '当前设备登录标识',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `legacycustomerid` bigint(20) NULL DEFAULT NULL COMMENT 'Legacy B 端客户 Id（→ md_customer，过渡）',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_dev_device_boards`(`androidmainboardsn`, `pulsemainboardsn`) USING BTREE,
  UNIQUE INDEX `uk_dev_device_productsn`(`productsn`) USING BTREE,
  INDEX `ix_dev_device_usageenabled`(`usageenabled`, `devicestatus`) USING BTREE,
  INDEX `ix_dev_device_customerid`(`customerid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '设备档案' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dev_device
-- ----------------------------
INSERT INTO `dev_device` VALUES (815370652161285, 'PU202606120001', 'N001-001', 'N002-001', 812970988631301, 815365004985605, 815370650952965, '{\"speaker\": true, \"microphone\": true, \"batteryMonitor\": true}', 1, '2026-06-12 11:55:31.829800', 815380417025285, 0, NULL, 1, NULL, 1, 'f9c96905152c48d9aad8cb3b84482ece', '', 1000000000000, '2026-06-12 10:11:42.674189', 1000000000000, '2026-06-16 14:42:58.020668', NULL);

-- ----------------------------
-- Table structure for dev_patient
-- ----------------------------
DROP TABLE IF EXISTS `dev_patient`;
CREATE TABLE `dev_patient`  (
  `id` bigint(20) NOT NULL,
  `patientname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `gender` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `age` int(11) NULL DEFAULT NULL,
  `deviceid` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_dev_patient_deviceid`(`deviceid`, `createtime`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '就诊人' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dev_patient
-- ----------------------------
INSERT INTO `dev_patient` VALUES (816863785166085, 'snow', '男', 25, 815370652161285, 1000000000000, '2026-06-16 15:27:17.602332', 1000000000000, '2026-06-16 15:27:17.604588');

-- ----------------------------
-- Table structure for dx_diagnosis_route
-- ----------------------------
DROP TABLE IF EXISTS `dx_diagnosis_route`;
CREATE TABLE `dx_diagnosis_route`  (
  `routeid` bigint(20) NOT NULL,
  `modality` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `storage` int(11) NOT NULL DEFAULT 1,
  `newid` bigint(20) NULL DEFAULT NULL,
  `deviceid` bigint(20) NULL DEFAULT NULL,
  `algorithm` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `status` int(11) NULL DEFAULT NULL,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  `legacyidbigint` bigint(20) NULL DEFAULT NULL,
  `legacyidvarchar` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `legacyschema` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `vendorrecordid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `title` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `healthscore` decimal(10, 2) NULL DEFAULT NULL,
  PRIMARY KEY (`routeid`) USING BTREE,
  UNIQUE INDEX `uk_dx_diagnosis_route_newid`(`newid`) USING BTREE,
  INDEX `ix_dx_diagnosis_route_device`(`deviceid`, `createtime`) USING BTREE,
  INDEX `ix_dx_diagnosis_route_modality_status`(`modality`, `status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '诊测查询路由' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dx_diagnosis_route
-- ----------------------------
INSERT INTO `dx_diagnosis_route` VALUES (816868432143621, 'face', 1, 816868432143621, 815370652161285, 'AL-Face', 0, '2026-06-16 07:46:11.623196', '2026-06-16 07:46:11.623232', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (816875111830789, 'face', 1, 816875111830789, 815370652161285, 'AL-Face', 0, '2026-06-16 08:13:22.485328', '2026-06-16 08:13:22.485361', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (816886233736453, 'face', 1, 816886233736453, 815370652161285, 'AL-Face', 0, '2026-06-16 08:58:37.796557', '2026-06-16 08:58:37.796590', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (817125352756485, 'face', 1, 817125352756485, 815370652161285, 'AL-Face', 3, '2026-06-17 01:11:36.499452', '2026-06-17 01:11:36.886661', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (817126223955205, 'face', 1, 817126223955205, 815370652161285, 'AL-Face', 3, '2026-06-17 01:15:09.184359', '2026-06-17 01:15:09.702649', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (817126556140805, 'face', 1, 817126556140805, 815370652161285, 'AL-Face', 3, '2026-06-17 01:16:30.143975', '2026-06-17 01:16:51.033172', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (817130722088197, 'face', 1, 817130722088197, 815370652161285, 'AL-Face', 3, '2026-06-17 01:33:27.373132', '2026-06-17 01:42:16.587034', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (817132961539333, 'face', 1, 817132961539333, 815370652161285, 'AL-Face', 0, '2026-06-17 01:42:34.024322', '2026-06-17 01:42:34.024413', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (830249505321029, 'face', 1, 830249505321029, 815370652161285, 'AL-Face', 3, '2026-07-24 03:13:55.290001', '2026-07-24 03:47:34.470368', NULL, NULL, NULL, NULL, NULL, NULL);
INSERT INTO `dx_diagnosis_route` VALUES (830259950293061, 'face', 1, 830259950293061, 815370652161285, 'AL-Face', 3, '2026-07-24 03:56:25.241796', '2026-07-24 03:56:32.109955', NULL, NULL, NULL, NULL, NULL, NULL);

-- ----------------------------
-- Table structure for dx_face_diagnosis
-- ----------------------------
DROP TABLE IF EXISTS `dx_face_diagnosis`;
CREATE TABLE `dx_face_diagnosis`  (
  `id` bigint(20) NOT NULL,
  `deviceid` bigint(20) NOT NULL,
  `serviceregionid` bigint(20) NOT NULL,
  `serviceregionname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `algorithmid` bigint(20) NOT NULL,
  `status` int(11) NOT NULL DEFAULT 0,
  `patientid` bigint(20) NOT NULL,
  `bodypartid` bigint(20) NOT NULL,
  `imagefront` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `imageleft` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `imageright` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `platformid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `platformstatus` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `failreason` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `reportrawjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `completedat` datetime(6) NULL DEFAULT NULL,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_dx_face_diagnosis_device`(`deviceid`, `createtime`) USING BTREE,
  INDEX `ix_dx_face_diagnosis_patient`(`patientid`) USING BTREE,
  INDEX `ix_dx_face_diagnosis_status`(`status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '面诊主记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dx_face_diagnosis
-- ----------------------------
INSERT INTO `dx_face_diagnosis` VALUES (816868432143621, 815370652161285, 1, '中国大陆', 816868413887749, 101, 816863785166085, 0, 'http://www.baidu.com', '', '', '', '', '', NULL, '', NULL, 1000000000000, '2026-06-16 15:46:11.618464', 1000000000000, '2026-06-16 15:46:11.681804');
INSERT INTO `dx_face_diagnosis` VALUES (816875111830789, 815370652161285, 1, '中国大陆', 816868413887749, 101, 816863785166085, 0, 'http://www.baidu.com', '', '', '', '', '', NULL, '', NULL, 1000000000000, '2026-06-16 16:13:22.432185', 1000000000000, '2026-06-16 16:13:22.538358');
INSERT INTO `dx_face_diagnosis` VALUES (816886233736453, 815370652161285, 1, '中国大陆', 816868413887749, 101, 816863785166085, 0, 'http://www.baidu.com', '', '', '', '', '', NULL, '', NULL, 1000000000000, '2026-06-16 16:58:37.743933', 1000000000000, '2026-06-16 16:58:37.847318');
INSERT INTO `dx_face_diagnosis` VALUES (817125352756485, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'http://www.baidu.com', '', '', 'stub-face-817125352756485', 'completed', '', '{\"meta\":{\"recordId\":\"817125352756485\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-06-17T01:11:36.6750256Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"0b8cf762f02343ecacf2b3dc48ff2fd2\",\"sessionId\":817125352756485}}', '', '2026-06-17 01:11:36.676604', 1000000000000, '2026-06-17 09:11:36.426995', 1000000000000, '2026-06-17 09:11:36.877257');
INSERT INTO `dx_face_diagnosis` VALUES (817126223955205, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'http://www.baidu.com', '', '', 'stub-face-817126223955205', 'completed', '', '{\"meta\":{\"recordId\":\"817126223955205\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-06-17T01:15:09.3524842Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"151da4f9516b4b43904f8dc6dfc1bd93\",\"sessionId\":817126223955205}}', '', '2026-06-17 01:15:09.353666', 1000000000000, '2026-06-17 09:15:09.125339', 1000000000000, '2026-06-17 09:15:09.698162');
INSERT INTO `dx_face_diagnosis` VALUES (817126556140805, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'http://www.baidu.com', '', '', 'stub-face-817126556140805', 'completed', '', '{\"meta\":{\"recordId\":\"817126556140805\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-06-17T01:16:33.9349011Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"a9ca56dde96b46f5bc4d8e05d0d19687\",\"sessionId\":817126556140805}}', '', '2026-06-17 01:16:50.992447', 1000000000000, '2026-06-17 09:16:30.140967', 1000000000000, '2026-06-17 09:16:51.029710');
INSERT INTO `dx_face_diagnosis` VALUES (817130722088197, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'http://www.baidu.com', '', '', 'stub-face-817130722088197', 'completed', '', '{\"meta\":{\"recordId\":\"817130722088197\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-06-17T01:42:12.4052665Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"ab6a37e2f5854fc3851cff392117f137\",\"sessionId\":817130722088197}}', '', '2026-06-17 01:42:12.407258', 1000000000000, '2026-06-17 09:33:27.303838', 1000000000000, '2026-06-17 09:42:16.379625');
INSERT INTO `dx_face_diagnosis` VALUES (817132961539333, 815370652161285, 1, '中国大陆', 816868413887749, 101, 816863785166085, 0, 'http://www.baidu.com', '', '', '', '', '', NULL, '', NULL, 1000000000000, '2026-06-17 09:42:34.005465', 1000000000000, '2026-06-17 09:42:34.066885');
INSERT INTO `dx_face_diagnosis` VALUES (830249505321029, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/71b0dd61bb644fac99af34cf07535325.jpg', 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/423af21ffb9042f487b306bd9c9ff96f.jpg', 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/968859bb8bcb4a69a881e5bf5924b412.jpg', 'stub-face-830249505321029', 'completed', '', '{\"meta\":{\"recordId\":\"830249505321029\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-07-24T03:28:44.7457526Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"376bca785f2c4b1e84203483ed6cbee9\",\"sessionId\":830249505321029}}', 'string', '2026-07-24 03:29:07.509122', 1000000000000, '2026-07-24 11:13:55.219604', 1000000000000, '2026-07-24 11:47:34.265979');
INSERT INTO `dx_face_diagnosis` VALUES (830259950293061, 815370652161285, 1, '中国大陆', 816868413887749, 2, 816863785166085, 0, 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/71b0dd61bb644fac99af34cf07535325.jpg', 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/423af21ffb9042f487b306bd9c9ff96f.jpg', 'https://hyj-ehos.oss-cn-guangzhou.aliyuncs.com/upload/20250412/968859bb8bcb4a69a881e5bf5924b412.jpg', 'stub-face-830259950293061', 'completed', '', '{\"meta\":{\"recordId\":\"830259950293061\",\"type\":\"face\",\"algorithm\":\"AL-Face\",\"algorithmVersion\":null,\"success\":true,\"code\":\"STUB_OK\",\"message\":\"AI Integration stub result (no vendor call)\",\"logId\":null,\"createTime\":\"2026-07-24T03:56:29.2942891Z\",\"score\":null,\"images\":null},\"summary\":{\"result\":\"completed\",\"mainConclusion\":\"[face] \\u8054\\u8C03 Stub \\u56FA\\u5B9A\\u7ED3\\u8BBA\",\"mainOrgan\":\"stub\",\"healthScore\":88,\"riskLevel\":\"low\",\"keywords\":[\"stub\",\"face\"]},\"features\":[],\"diagnosis\":[],\"constitution\":[],\"advices\":{\"diet\":[],\"exercise\":[],\"sleep\":[],\"emotion\":[],\"medicine\":[],\"acupoint\":[],\"musicTherapy\":[],\"moxibustion\":[],\"other\":[]},\"modules\":{},\"raw\":{\"stub\":true,\"requestId\":\"5db05a72b4964f1e9d24da33a14ac7a0\",\"sessionId\":830259950293061}}', 'string', '2026-07-24 03:56:31.919917', 1000000000000, '2026-07-24 11:56:25.227355', 1000000000000, '2026-07-24 11:56:32.102357');

-- ----------------------------
-- Table structure for dx_face_diagnosis_subject
-- ----------------------------
DROP TABLE IF EXISTS `dx_face_diagnosis_subject`;
CREATE TABLE `dx_face_diagnosis_subject`  (
  `id` bigint(20) NOT NULL,
  `faceid` bigint(20) NOT NULL,
  `sortorder` int(11) NOT NULL DEFAULT 0,
  `subjectid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `subjecttitle` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `subjecttype` int(11) NOT NULL DEFAULT 1,
  `answertext` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_dx_face_subject_face`(`faceid`) USING BTREE,
  INDEX `ix_dx_face_subject_face_sort`(`faceid`, `sortorder`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '面诊答题' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dx_face_diagnosis_subject
-- ----------------------------

-- ----------------------------
-- Table structure for dx_pulse_diagnosis
-- ----------------------------
DROP TABLE IF EXISTS `dx_pulse_diagnosis`;
CREATE TABLE `dx_pulse_diagnosis`  (
  `id` bigint(20) NOT NULL,
  `deviceid` bigint(20) NOT NULL,
  `serviceregionid` bigint(20) NOT NULL,
  `serviceregionname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `algorithmid` bigint(20) NOT NULL,
  `status` int(11) NOT NULL DEFAULT 0,
  `patientid` bigint(20) NOT NULL,
  `bodypartid` bigint(20) NOT NULL,
  `pulsepayloadjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `pulseleftjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  `pulserightjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  `platformid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `platformstatus` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `failreason` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `reportrawjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `completedat` datetime(6) NULL DEFAULT NULL,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_dx_pulse_diagnosis_device`(`deviceid`, `createtime`) USING BTREE,
  INDEX `ix_dx_pulse_diagnosis_patient`(`patientid`) USING BTREE,
  INDEX `ix_dx_pulse_diagnosis_status`(`status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '脉诊主记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dx_pulse_diagnosis
-- ----------------------------

-- ----------------------------
-- Table structure for dx_tongue_diagnosis
-- ----------------------------
DROP TABLE IF EXISTS `dx_tongue_diagnosis`;
CREATE TABLE `dx_tongue_diagnosis`  (
  `id` bigint(20) NOT NULL,
  `deviceid` bigint(20) NOT NULL,
  `serviceregionid` bigint(20) NOT NULL,
  `serviceregionname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `algorithmid` bigint(20) NOT NULL,
  `status` int(11) NOT NULL DEFAULT 0,
  `patientid` bigint(20) NOT NULL,
  `bodypartid` bigint(20) NOT NULL,
  `imagefront` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `imagebottom` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `platformid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `platformstatus` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `failreason` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `reportrawjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `completedat` datetime(6) NULL DEFAULT NULL,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_dx_tongue_diagnosis_device`(`deviceid`, `createtime`) USING BTREE,
  INDEX `ix_dx_tongue_diagnosis_patient`(`patientid`) USING BTREE,
  INDEX `ix_dx_tongue_diagnosis_status`(`status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '舌诊主记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of dx_tongue_diagnosis
-- ----------------------------

-- ----------------------------
-- Table structure for md_algorithm_config
-- ----------------------------
DROP TABLE IF EXISTS `md_algorithm_config`;
CREATE TABLE `md_algorithm_config`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `serviceregionid` bigint(20) NOT NULL COMMENT '服务区域 Id',
  `modality` int(11) NOT NULL COMMENT '诊测模态',
  `algorithmproviderid` bigint(20) NOT NULL COMMENT 'Provider Id',
  `providercode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Provider 编码快照',
  `providername` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Provider 名称快照',
  `endpoint` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Endpoint 快照',
  `configjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '配置快照',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '同区域同模态仅一条 Active',
  `effectivefrom` datetime(6) NULL DEFAULT NULL COMMENT '生效开始',
  `effectiveto` datetime(6) NULL DEFAULT NULL COMMENT '生效结束',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_algorithm_config_region_modality`(`serviceregionid`, `modality`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '算法切换配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_algorithm_config
-- ----------------------------
INSERT INTO `md_algorithm_config` VALUES (815427894408453, 1, 1, 815427070551301, 'XA-Tongue', '寻艾', '', '{}', 0, NULL, NULL, '', 0, 1000000000000, '2026-06-12 14:04:37.828411', 1000000000000, '2026-06-12 14:10:02.000000');
INSERT INTO `md_algorithm_config` VALUES (815429225252101, 814661151749381, 1, 815427798795525, 'AL-Tongue', '阿里舌诊', '', '{}', 1, NULL, NULL, '', 0, 1000000000000, '2026-06-12 14:10:02.804848', 1000000000000, '2026-06-12 14:10:11.341222');
INSERT INTO `md_algorithm_config` VALUES (816868413887749, 1, 2, 815427852752133, 'AL-Face', '阿里面诊', '', '{}', 1, NULL, NULL, '', 0, 1000000000000, '2026-06-16 15:46:07.153114', 1000000000000, '2026-06-16 15:46:07.153422');
INSERT INTO `md_algorithm_config` VALUES (817145112954117, 1, 1, 815427070551301, 'XA-Tongue', '寻艾', 'https://xapi.xunai-tech.com', '{\"SecretId\":\"103961939\",\"SecretKey\":\"c25cafd5d4694da18a5a5b68118c2fa8\",\"notifyUrl\":\"https://\"}', 0, NULL, NULL, '', 0, 1000000000000, '2026-06-17 10:32:00.654452', 1000000000000, '2026-06-17 10:32:00.655401');

-- ----------------------------
-- Table structure for md_algorithm_provider
-- ----------------------------
DROP TABLE IF EXISTS `md_algorithm_provider`;
CREATE TABLE `md_algorithm_provider`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Provider 编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '展示名称',
  `modality` int(11) NOT NULL COMMENT '诊测模态 AlgorithmModality',
  `endpoint` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '算法服务 URL',
  `configjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '超时/重试/headers 等',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_algorithm_provider_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '算法 Provider' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_algorithm_provider
-- ----------------------------
INSERT INTO `md_algorithm_provider` VALUES (815427070551301, 'XA-Tongue', '寻艾', 1, 'https://xapi.xunai-tech.com', '{\"SecretId\":\"103961939\",\"SecretKey\":\"c25cafd5d4694da18a5a5b68118c2fa8\",\"notifyUrl\":\"https://\"}', 1, '', 0, 1000000000000, '2026-06-12 14:01:16.758925', 1000000000000, '2026-06-17 10:30:17.971129');
INSERT INTO `md_algorithm_provider` VALUES (815427170370821, 'XA-Face', '寻艾面诊', 2, 'https://xapi.xunai-tech.com', '{\"SecretId\":\"103961939\",\"SecretKey\":\"c25cafd5d4694da18a5a5b68118c2fa8\",\"notifyUrl\":\"https://\"}', 1, '', 0, 1000000000000, '2026-06-12 14:01:41.038122', 1000000000000, '2026-06-17 10:30:07.741158');
INSERT INTO `md_algorithm_provider` VALUES (815427376821509, 'PF-Pulse', '普惠', 3, '', '{}', 1, '', 0, 1000000000000, '2026-06-12 14:02:31.440198', 1000000000000, '2026-06-12 14:02:31.440257');
INSERT INTO `md_algorithm_provider` VALUES (815427798795525, 'AL-Tongue', '阿里舌诊', 1, 'https://ali-market-tongue-detect-v2.macrocura.com/', '{\"AppKey\":\"205010386\",\"AppSecret\":\"dy3XEB0KyfjA7PJSoObLiDtfIMPYvmpi\",\"AppCode\":\"93c8460bbd4f44a190169516ef5ce16d\"}', 1, '', 0, 1000000000000, '2026-06-12 14:04:14.460887', 1000000000000, '2026-06-17 10:24:23.807629');
INSERT INTO `md_algorithm_provider` VALUES (815427852752133, 'AL-Face', '阿里面诊', 2, 'https://ali-market-tongue-detect-v2.macrocura.com/', '{\"AppKey\":\"205010386\",\"AppSecret\":\"dy3XEB0KyfjA7PJSoObLiDtfIMPYvmpi\",\"AppCode\":\"93c8460bbd4f44a190169516ef5ce16d\"}', 1, '', 0, 1000000000000, '2026-06-12 14:04:27.634107', 1000000000000, '2026-06-17 10:24:10.769855');

-- ----------------------------
-- Table structure for md_asr_config
-- ----------------------------
DROP TABLE IF EXISTS `md_asr_config`;
CREATE TABLE `md_asr_config`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `serviceregionid` bigint(20) NOT NULL COMMENT '服务区域 Id',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '配置名称',
  `wssurl` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'ASR WSS 地址',
  `httpendpoint` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'HTTP 校验/回调地址',
  `configjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '扩展配置 JSON',
  `isactive` tinyint(1) NOT NULL DEFAULT 1 COMMENT '该区域启用配置',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_asr_config_region`(`serviceregionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'ASR API 配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_asr_config
-- ----------------------------
INSERT INTO `md_asr_config` VALUES (815428120118533, 1, '语音识别', '', '', '{}', 1, 1, '', 0, 1000000000000, '2026-06-12 14:05:32.927115', 1000000000000, '2026-06-12 14:05:32.927350');

-- ----------------------------
-- Table structure for md_customer
-- ----------------------------
DROP TABLE IF EXISTS `md_customer`;
CREATE TABLE `md_customer`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '客户编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '显示名称',
  `customertype` int(11) NOT NULL COMMENT '客户大类（CustomerType）',
  `customerkind` int(11) NOT NULL COMMENT '客户细分（CustomerKind）',
  `parentcustomerid` bigint(20) NULL DEFAULT NULL COMMENT '上级客户 Id',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '主手机号',
  `contactname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '联系人',
  `email` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '邮箱',
  `regioncode` varchar(12) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '省市区编码',
  `address` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '详细地址',
  `customerstatus` int(11) NOT NULL DEFAULT 1 COMMENT '客户状态（CustomerStatus，默认 1=Active）',
  `iscustomized` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否定制客户',
  `isprivatedeploy` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否私有化部署',
  `openapienabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否开放 API',
  `adminenabled` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否开通 Web 客户管理后台',
  `sourcetype` int(11) NOT NULL COMMENT '档案来源（CustomerSourceType）',
  `sourceref` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '来源单号/引用',
  `sourceorderid` bigint(20) NULL DEFAULT NULL COMMENT '首次关联订单 Id',
  `salesownerid` bigint(20) NULL DEFAULT NULL COMMENT '负责运营（System.User Id）',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_customer_code`(`code`) USING BTREE,
  INDEX `ix_md_customer_parentcustomerid`(`parentcustomerid`) USING BTREE,
  INDEX `ix_md_customer_mobile`(`mobile`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户档案' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer
-- ----------------------------
INSERT INTO `md_customer` VALUES (824686727009541, '1001', '杀杀杀', 1, 2, NULL, '', '', '', '', '', 1, 1, 0, 0, 0, 1, '', NULL, NULL, '', 0, 1000000000000, '2026-07-08 17:58:55.052478', 1000000000000, '2026-07-14 10:31:27.836136');

-- ----------------------------
-- Table structure for md_customer_account
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_account`;
CREATE TABLE `md_customer_account`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL,
  `loginname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Web 登录名',
  `passwordhash` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `openid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '微信 OpenId',
  `unionid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=正常 2=停用',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_customer_account_customerid`(`customerid`) USING BTREE,
  INDEX `ix_md_customer_account_loginname`(`loginname`) USING BTREE,
  INDEX `ix_md_customer_account_openid`(`openid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户登录账号（非主档）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_account
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_api_call_log
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_api_call_log`;
CREATE TABLE `md_customer_api_call_log`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL,
  `apikeyid` bigint(20) NULL DEFAULT NULL COMMENT '→ md_customer_api_key.id',
  `requestid` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '链路 Id',
  `apipath` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `modality` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `httpstatus` int(11) NOT NULL DEFAULT 0,
  `latencyms` int(11) NOT NULL DEFAULT 0,
  `billable` tinyint(1) NOT NULL DEFAULT 1 COMMENT '是否参与计费',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_customer_api_call_log_customer_time`(`customerid`, `createtime`) USING BTREE,
  INDEX `ix_md_customer_api_call_log_requestid`(`requestid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户 API 调用记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_api_call_log
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_api_key
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_api_key`;
CREATE TABLE `md_customer_api_key`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL COMMENT '→ md_customer.id',
  `keyprefix` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '密钥可读前缀',
  `keyhash` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '密钥哈希',
  `allowedmodalities` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '允许模态 JSON 或位图字符串',
  `dailylimit` int(11) NOT NULL DEFAULT 0 COMMENT '日调用上限，0=不限',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=启用 2=停用',
  `expiretime` datetime(6) NULL DEFAULT NULL COMMENT '过期时间',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_customer_api_key_customerid`(`customerid`) USING BTREE,
  INDEX `ix_md_customer_api_key_prefix`(`keyprefix`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户 API 密钥（主表 openapienabled=1）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_api_key
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_balance_transaction
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_balance_transaction`;
CREATE TABLE `md_customer_balance_transaction`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL,
  `txntype` tinyint(4) NOT NULL COMMENT '1=充值 2=扣费 3=调整',
  `amount` decimal(18, 4) NOT NULL COMMENT '正=入账 负=出账',
  `balanceafter` decimal(18, 4) NOT NULL COMMENT '交易后余额',
  `refno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '外部单号/请求 Id',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_customer_balance_txn_customer_time`(`customerid`, `createtime`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户余额流水' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_balance_transaction
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_billing_account
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_billing_account`;
CREATE TABLE `md_customer_billing_account`  (
  `customerid` bigint(20) NOT NULL COMMENT '→ md_customer.id',
  `billingmodeid` bigint(20) NULL DEFAULT NULL COMMENT '→ md_customer_billing_mode.id',
  `balance` decimal(18, 4) NOT NULL COMMENT '当前余额（预留）',
  `currency` varchar(8) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'CNY',
  `creditlimit` decimal(18, 4) NOT NULL COMMENT '信用额度，可选',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=正常 2=冻结',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`customerid`) USING BTREE,
  INDEX `ix_md_customer_billing_account_mode`(`billingmodeid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户计费账户' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_billing_account
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_billing_mode
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_billing_mode`;
CREATE TABLE `md_customer_billing_mode`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模式编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模式名称',
  `ruletype` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=预付费余额 2=按次 3=包月 等',
  `configjson` json NULL COMMENT '默认规则参数',
  `status` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=启用',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_customer_billing_mode_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户计费模式（平台字典）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_billing_mode
-- ----------------------------

-- ----------------------------
-- Table structure for md_customer_private_deploy
-- ----------------------------
DROP TABLE IF EXISTS `md_customer_private_deploy`;
CREATE TABLE `md_customer_private_deploy`  (
  `customerid` bigint(20) NOT NULL COMMENT '→ md_customer.id',
  `apibaseurl` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '客户侧业务 API 根地址',
  `serverhost` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '部署服务器主机',
  `serverport` int(11) NULL DEFAULT NULL COMMENT '部署端口',
  `provisionapikeyhash` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Provision/AI Config 鉴权密钥哈希',
  `dbsecretref` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '数据库连接密钥引用',
  `syncstatus` tinyint(4) NOT NULL DEFAULT 0 COMMENT '0=未知 1=正常 2=失败',
  `lastsynctime` datetime(6) NULL DEFAULT NULL COMMENT '最近快照同步时间',
  `configjson` json NULL COMMENT '其它部署参数',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`customerid`) USING BTREE,
  INDEX `ix_md_customer_private_deploy_sync`(`syncstatus`, `lastsynctime`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户私有化部署扩展（主表 isprivatedeploy=1）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_customer_private_deploy
-- ----------------------------

-- ----------------------------
-- Table structure for md_diagnosis_match_dimension
-- ----------------------------
DROP TABLE IF EXISTS `md_diagnosis_match_dimension`;
CREATE TABLE `md_diagnosis_match_dimension`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度名称',
  `dictcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '关联医疗字典编码',
  `reportfieldkey` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'AI 报告字段键',
  `modality` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'tongue|face|pulse|derived',
  `cardinality` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=single 2=multiple',
  `valuesource` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=vendor 2=llm 3=computed',
  `parentdimensionid` bigint(20) NULL DEFAULT NULL COMMENT '派生维度父 Id',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_diagnosis_match_dimension_code`(`code`) USING BTREE,
  INDEX `ix_md_diagnosis_match_dimension_parent`(`parentdimensionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '诊断匹配维度' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_diagnosis_match_dimension
-- ----------------------------

-- ----------------------------
-- Table structure for md_diagnosis_match_dimension_item
-- ----------------------------
DROP TABLE IF EXISTS `md_diagnosis_match_dimension_item`;
CREATE TABLE `md_diagnosis_match_dimension_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `matchdimensionid` bigint(20) NOT NULL COMMENT '诊断匹配维度 Id',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '子项编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '子项名称',
  `matchvalue` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '匹配值',
  `matchlabel` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '显示名',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_diagnosis_match_dimension_item_code`(`code`) USING BTREE,
  INDEX `ix_md_diagnosis_match_dimension_item_dimensionid`(`matchdimensionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '诊断匹配维度子项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_diagnosis_match_dimension_item
-- ----------------------------

-- ----------------------------
-- Table structure for md_material
-- ----------------------------
DROP TABLE IF EXISTS `md_material`;
CREATE TABLE `md_material`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '物料编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '物料名称',
  `shortname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '简称',
  `materialtype` int(11) NOT NULL COMMENT '物料类型（MaterialType）',
  `categoryid` bigint(20) NOT NULL COMMENT '分类 Id',
  `spec` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '规格',
  `brand` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '品牌',
  `baseuomid` bigint(20) NOT NULL COMMENT '基本单位 Id',
  `isbatchmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否批次管理',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理',
  `ispurchasable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可采购',
  `isproducible` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可生产',
  `isstockable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可库存',
  `issaleable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可销售',
  `defaultsupplierid` bigint(20) NULL DEFAULT NULL COMMENT '默认供应商 Id',
  `shelflifedays` int(11) NULL DEFAULT NULL COMMENT '保质期（天）',
  `safetystockqty` decimal(18, 4) NULL DEFAULT NULL COMMENT '安全库存参考值',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_material_code`(`code`) USING BTREE,
  INDEX `ix_md_material_categoryid`(`categoryid`) USING BTREE,
  INDEX `ix_md_material_materialtype`(`materialtype`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '物料主档' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_material
-- ----------------------------
INSERT INTO `md_material` VALUES (812970016888069, 'N001', '安卓主板A40', '安卓主板', 3, 812966506267909, '', '', 812966865941765, 0, 1, 1, 1, 1, 0, 812967055521029, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-05 15:23:30.081469', 653335112912901, '2026-06-05 15:23:30.081779');
INSERT INTO `md_material` VALUES (812970146309381, 'N002', '传感器主板', '', 3, 812966506267909, '', '', 812966865941765, 0, 1, 1, 1, 1, 0, NULL, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-05 15:24:01.646483', 653335112912901, '2026-06-05 15:24:01.646513');
INSERT INTO `md_material` VALUES (812970265388293, 'N003', '彩箱', '', 5, 812966405612805, '', '', 812966865941765, 0, 0, 1, 0, 1, 1, NULL, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-05 15:24:30.718602', 653335112912901, '2026-06-05 15:24:30.718620');
INSERT INTO `md_material` VALUES (813978222306565, 'N004', '电池1200毫安', '电池', 3, 812966506267909, '', '', 812966865941765, 0, 0, 1, 1, 1, 0, NULL, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-08 11:45:54.067113', 653335112912901, '2026-06-08 11:45:54.068012');
INSERT INTO `md_material` VALUES (814040467547397, 'N005', '电量监控板', '', 3, 812966506267909, '', '', 812966865941765, 0, 0, 1, 1, 1, 0, NULL, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-08 15:59:10.622362', 653335112912901, '2026-06-08 15:59:10.624920');

-- ----------------------------
-- Table structure for md_material_category
-- ----------------------------
DROP TABLE IF EXISTS `md_material_category`;
CREATE TABLE `md_material_category`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `parentid` bigint(20) NOT NULL DEFAULT 0 COMMENT '上级分类 Id（0 为一级）',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '分类编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '分类名称',
  `level` int(11) NOT NULL DEFAULT 0 COMMENT '层级',
  `materialtype` int(11) NULL DEFAULT NULL COMMENT '限制物料类型（MaterialType，可选）',
  `ordinal` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_material_category_code`(`code`) USING BTREE,
  INDEX `ix_md_material_category_parentid`(`parentid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '物料分类' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_material_category
-- ----------------------------
INSERT INTO `md_material_category` VALUES (812914018936069, 0, '0001', '脉诊主板', 1, 2, 0, 1, 1, 653335112912901, '2026-06-05 11:35:38.692406', 653335112912901, '2026-06-05 11:49:19.000000');
INSERT INTO `md_material_category` VALUES (812914164757765, 0, '0002', '安卓主板', 1, 2, 0, 1, 1, 653335112912901, '2026-06-05 11:36:14.276446', 653335112912901, '2026-06-05 11:36:24.000000');
INSERT INTO `md_material_category` VALUES (812966405612805, 0, 'W001', '耗材', 1, 5, 0, 1, 0, 653335112912901, '2026-06-05 15:08:48.466842', 653335112912901, '2026-06-05 15:08:48.468953');
INSERT INTO `md_material_category` VALUES (812966506267909, 0, 'W002', '电子物料', 1, 3, 0, 1, 0, 653335112912901, '2026-06-05 15:09:12.965341', 653335112912901, '2026-06-05 15:09:12.965419');

-- ----------------------------
-- Table structure for md_medical_dict
-- ----------------------------
DROP TABLE IF EXISTS `md_medical_dict`;
CREATE TABLE `md_medical_dict`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典名称',
  `modality` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '适用诊测',
  `cardinality` int(11) NOT NULL DEFAULT 1 COMMENT '1=单值 2=多值',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_medical_dict_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '医疗业务字典' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_medical_dict
-- ----------------------------
INSERT INTO `md_medical_dict` VALUES (824922450601221, '1001', '脉象', '', 1, '', 1, 0, 1000000000000, '2026-07-09 09:58:04.769019', 1000000000000, '2026-07-09 09:58:04.770671');
INSERT INTO `md_medical_dict` VALUES (824989679514885, '1002', '体质', '', 1, '', 1, 0, 1000000000000, '2026-07-09 14:31:38.037305', 1000000000000, '2026-07-09 14:31:38.039793');

-- ----------------------------
-- Table structure for md_medical_dict_item
-- ----------------------------
DROP TABLE IF EXISTS `md_medical_dict_item`;
CREATE TABLE `md_medical_dict_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `dictcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典编码',
  `label` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '显示标签',
  `value` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '值',
  `tagtype` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '标签样式',
  `ordinal` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_medical_dict_item_dict_value`(`dictcode`, `value`) USING BTREE,
  INDEX `ix_md_medical_dict_item_dictcode`(`dictcode`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '医疗业务字典项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_medical_dict_item
-- ----------------------------
INSERT INTO `md_medical_dict_item` VALUES (824989817738501, '1002', '阴虚', '体质', '', 0, 1, 0, 1000000000000, '2026-07-09 14:32:11.757630', 1000000000000, '2026-07-09 14:32:11.757894');
INSERT INTO `md_medical_dict_item` VALUES (824989884085509, '1002', '阳虚', '阳虚', '', 0, 1, 0, 1000000000000, '2026-07-09 14:32:27.940332', 1000000000000, '2026-07-09 14:32:27.940366');

-- ----------------------------
-- Table structure for md_regulation_match_rule
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_match_rule`;
CREATE TABLE `md_regulation_match_rule`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `strategyid` bigint(20) NOT NULL COMMENT '→ md_regulation_strategy.id',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '规则编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `priority` int(11) NOT NULL DEFAULT 100 COMMENT '越小越优先',
  `matchmode` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=any 2=all 3=first',
  `conditionsjson` json NOT NULL COMMENT '条件数组',
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_regulation_match_rule_strategy`(`strategyid`, `priority`) USING BTREE,
  INDEX `ix_md_regulation_match_rule_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理匹配规则 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_match_rule
-- ----------------------------

-- ----------------------------
-- Table structure for md_regulation_output_channel
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_output_channel`;
CREATE TABLE `md_regulation_output_channel`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '显示名称',
  `itemtype` int(11) NOT NULL COMMENT 'RegulationTemplateItemType',
  `sortno` int(11) NOT NULL DEFAULT 10 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_regulation_output_channel_code`(`code`) USING BTREE,
  UNIQUE INDEX `uk_md_regulation_output_channel_itemtype`(`itemtype`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐输出维度' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_output_channel
-- ----------------------------
INSERT INTO `md_regulation_output_channel` VALUES (920442132821761001, 'physical_therapy', '理疗', 6, 10, 1, '', 0, 0, '2026-07-13 15:01:55.923260', 0, '2026-07-13 15:01:55.923260');
INSERT INTO `md_regulation_output_channel` VALUES (920442132821761002, 'food_therapy', '食疗', 2, 20, 1, '', 0, 0, '2026-07-13 15:01:55.923260', 0, '2026-07-13 15:01:55.923260');
INSERT INTO `md_regulation_output_channel` VALUES (920442132821761003, 'product', '产品', 1, 30, 1, '', 0, 0, '2026-07-13 15:01:55.923260', 0, '2026-07-13 15:01:55.923260');

-- ----------------------------
-- Table structure for md_regulation_rule_output
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_rule_output`;
CREATE TABLE `md_regulation_rule_output`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `ruleid` bigint(20) NOT NULL COMMENT '→ md_regulation_match_rule.id',
  `itemtype` int(11) NOT NULL DEFAULT 1 COMMENT 'RegulationTemplateItemType',
  `title` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `content` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '富文本 HTML',
  `presetjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `relatedmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '关联物料',
  `sortno` int(11) NOT NULL DEFAULT 0,
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_regulation_rule_output_rule`(`ruleid`, `sortno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理规则输出 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_rule_output
-- ----------------------------

-- ----------------------------
-- Table structure for md_regulation_strategy
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_strategy`;
CREATE TABLE `md_regulation_strategy`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '策略编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '策略名称',
  `scopetype` int(11) NOT NULL COMMENT '1=Global 2=Customer',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT 'Customer scope',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '机型分支',
  `pipelinetype` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=DirectMatch 2=PulsePattern 3=PulseOrgan 4=LlmFromPulse 5=Composite',
  `capabilityconfigjson` json NULL COMMENT '模态能力：modalities/combinationMode',
  `llmconfigjson` json NULL COMMENT 'LLM 步骤配置（pipelineType=4）',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Global 兜底',
  `version` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL DEFAULT NULL,
  `effectiveto` datetime(6) NULL DEFAULT NULL,
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_regulation_strategy_code`(`code`) USING BTREE,
  INDEX `ix_md_regulation_strategy_customer`(`customerid`, `isactive`) USING BTREE,
  INDEX `ix_md_regulation_strategy_pipeline`(`pipelinetype`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理策略 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_strategy
-- ----------------------------
INSERT INTO `md_regulation_strategy` VALUES (825011778065669, 'A001', '体质', 1, NULL, NULL, 2, '{\"modalities\": [\"pulse\"], \"combinationMode\": 1, \"requiredModalities\": []}', '{}', 1, 1, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-09 16:01:33.225583', 1000000000000, '2026-07-09 16:43:43.536889');
INSERT INTO `md_regulation_strategy` VALUES (825026223576325, 'A002', '三合一报告', 1, NULL, NULL, 4, '{\"modalities\": [\"tongue\", \"face\", \"pulse\"], \"combinationMode\": 2, \"requiredModalities\": []}', '{}', 1, 1, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-09 17:00:19.900243', 1000000000000, '2026-07-09 17:00:19.900769');
INSERT INTO `md_regulation_strategy` VALUES (826368089875717, 'fdg', 'dfdsds', 1, NULL, NULL, 4, '{\"slots\": {\"face\": \"standalone\", \"pulse\": \"standalone\", \"tongue\": \"standalone\"}, \"modalities\": [\"tongue\", \"face\", \"pulse\"], \"outputMode\": \"rule_table\", \"combinationMode\": 2, \"requiredModalities\": []}', '{}', 1, 0, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-13 12:00:23.988629', 1000000000000, '2026-07-13 12:00:23.988887');

-- ----------------------------
-- Table structure for md_regulation_template
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_template`;
CREATE TABLE `md_regulation_template`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模板编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模板名称',
  `scopetype` int(11) NOT NULL COMMENT '作用域（RegulationTemplateScopeType）',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT '客户 Id（客户专属时）',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '设备型号物料 Id',
  `matchdimensionid` bigint(20) NOT NULL COMMENT '主匹配维度 Id',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否平台兜底模板',
  `version` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL DEFAULT NULL COMMENT '生效开始时间',
  `effectiveto` datetime(6) NULL DEFAULT NULL COMMENT '生效结束时间',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_regulation_template_code`(`code`) USING BTREE,
  INDEX `ix_md_regulation_template_customerid`(`customerid`) USING BTREE,
  INDEX `ix_md_regulation_template_matchdimensionid`(`matchdimensionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理方案主模板' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_template
-- ----------------------------

-- ----------------------------
-- Table structure for md_regulation_template_item
-- ----------------------------
DROP TABLE IF EXISTS `md_regulation_template_item`;
CREATE TABLE `md_regulation_template_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `templateid` bigint(20) NOT NULL COMMENT '主模板 Id',
  `dimensionitemid` bigint(20) NOT NULL COMMENT '平台维度子项 Id',
  `itemtype` int(11) NOT NULL COMMENT '输出类型（RegulationTemplateItemType）',
  `title` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '输出标题',
  `content` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '预设内容',
  `presetjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '结构化预设 JSON',
  `relatedmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '关联物料 Id',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_md_regulation_template_item_templateid`(`templateid`) USING BTREE,
  INDEX `ix_md_regulation_template_item_dimensionitemid`(`dimensionitemid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理方案模板输出项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_regulation_template_item
-- ----------------------------

-- ----------------------------
-- Table structure for md_service_region
-- ----------------------------
DROP TABLE IF EXISTS `md_service_region`;
CREATE TABLE `md_service_region`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '区域编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '区域名称',
  `apibaseurl` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Device/API Host',
  `portalbaseurl` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'Portal/H5 Host',
  `appuiprofile` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'App UI JSON',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否默认区域',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_service_region_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '服务区域' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_service_region
-- ----------------------------
INSERT INTO `md_service_region` VALUES (1, 'CN', '中国大陆', 'http://127.0.0.1:5295', '', '{}', 1, 1, '默认服务区域', 0, 0, '2026-06-08 17:41:30.280634', 1000000000000, '2026-06-12 14:29:44.172883');
INSERT INTO `md_service_region` VALUES (814661151749381, 'AU', '澳大利亚', '', '', '{}', 0, 1, '', 0, 653335112912901, '2026-06-10 10:04:44.858113', 653335112912901, '2026-06-10 10:04:44.860064');

-- ----------------------------
-- Table structure for md_supplier
-- ----------------------------
DROP TABLE IF EXISTS `md_supplier`;
CREATE TABLE `md_supplier`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '供应商编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '供应商名称',
  `contactname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '联系人',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '联系电话',
  `email` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '邮箱',
  `address` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '地址',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_supplier_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '供应商' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_supplier
-- ----------------------------
INSERT INTO `md_supplier` VALUES (812966994969861, 'S001', 'XX电池供应商', '', '', '', '', 1, '', 0, 653335112912901, '2026-06-05 15:11:12.291888', 653335112912901, '2026-06-05 15:11:12.292094');
INSERT INTO `md_supplier` VALUES (812967055521029, 'S002', 'XX安卓主板', '', '', '', '', 1, '', 0, 653335112912901, '2026-06-05 15:11:27.059645', 653335112912901, '2026-06-05 15:11:27.059656');
INSERT INTO `md_supplier` VALUES (812967095637253, 'S003', 'XX传感器主板', '', '', '', '', 1, '', 0, 653335112912901, '2026-06-05 15:11:36.854119', 653335112912901, '2026-06-05 15:11:36.854131');
INSERT INTO `md_supplier` VALUES (814027892987141, 'S004', '得力打印机', '', '', '', '', 1, '', 0, 653335112912901, '2026-06-08 15:08:00.644352', 653335112912901, '2026-06-08 15:08:00.646592');

-- ----------------------------
-- Table structure for md_unit
-- ----------------------------
DROP TABLE IF EXISTS `md_unit`;
CREATE TABLE `md_unit`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '单位编码',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '单位名称',
  `symbol` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '符号（如 pcs、kg）',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_unit_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '计量单位' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_unit
-- ----------------------------
INSERT INTO `md_unit` VALUES (812966865941765, 'U001', '个', 'pcs', 1, 0, 653335112912901, '2026-06-05 15:10:40.787692', 653335112912901, '2026-06-05 15:10:40.787883');

-- ----------------------------
-- Table structure for md_warehouse
-- ----------------------------
DROP TABLE IF EXISTS `md_warehouse`;
CREATE TABLE `md_warehouse`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '仓库编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '仓库名称',
  `address` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '地址',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_md_warehouse_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '仓库主档' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of md_warehouse
-- ----------------------------
INSERT INTO `md_warehouse` VALUES (812984941798661, 'WH-001', '原料仓', '', 1, '', 0, 653335112912901, '2026-06-05 16:24:13.890125', 653335112912901, '2026-06-05 16:24:13.891980');
INSERT INTO `md_warehouse` VALUES (812984994546949, 'WH-002', '成品仓', '', 1, '', 0, 653335112912901, '2026-06-05 16:24:26.705807', 653335112912901, '2026-06-05 16:24:26.705859');

-- ----------------------------
-- Table structure for mfg_material_return
-- ----------------------------
DROP TABLE IF EXISTS `mfg_material_return`;
CREATE TABLE `mfg_material_return`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `returnno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '退料单号',
  `workorderid` bigint(20) NOT NULL COMMENT '工单 Id',
  `workorderissueid` bigint(20) NULL DEFAULT NULL COMMENT '原领料单 Id',
  `warehouseid` bigint(20) NOT NULL COMMENT '退入仓库',
  `status` int(11) NOT NULL COMMENT '1=Draft 2=Posted',
  `returndate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_material_return_returnno`(`returnno`) USING BTREE,
  INDEX `ix_mfg_material_return_workorderid`(`workorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产退料单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_material_return
-- ----------------------------

-- ----------------------------
-- Table structure for mfg_material_return_line
-- ----------------------------
DROP TABLE IF EXISTS `mfg_material_return_line`;
CREATE TABLE `mfg_material_return_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `materialreturnid` bigint(20) NOT NULL COMMENT '退料单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id',
  `qty` decimal(18, 4) NOT NULL COMMENT '退料数量',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_material_return_line_return_lineno`(`materialreturnid`, `lineno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产退料行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_material_return_line
-- ----------------------------

-- ----------------------------
-- Table structure for mfg_material_return_serial
-- ----------------------------
DROP TABLE IF EXISTS `mfg_material_return_serial`;
CREATE TABLE `mfg_material_return_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `materialreturnid` bigint(20) NOT NULL COMMENT '退料单 Id',
  `materialreturnlineid` bigint(20) NOT NULL COMMENT '退料行 Id',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '序列号',
  `inventoryserialid` bigint(20) NULL DEFAULT NULL COMMENT '→ sc_inventory_serial',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产退料序列号' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_material_return_serial
-- ----------------------------

-- ----------------------------
-- Table structure for mfg_product_unit
-- ----------------------------
DROP TABLE IF EXISTS `mfg_product_unit`;
CREATE TABLE `mfg_product_unit`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `workorderid` bigint(20) NOT NULL COMMENT '工单 Id',
  `productid` bigint(20) NOT NULL COMMENT '成品 Id（→ pd_product）',
  `bomid` bigint(20) NOT NULL COMMENT '生产 BOM Id（→ pd_bom）',
  `productsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT '产品 SN（封盖时系统生成）',
  `lifecyclestatus` int(11) NOT NULL COMMENT 'ProductUnitLifecycleStatus',
  `hardwareprofilejson` json NULL COMMENT '麦克风/扬声器/电量等手选能力',
  `testpassedtime` datetime(6) NULL DEFAULT NULL COMMENT '末次测试通过时间',
  `sealedtime` datetime(6) NULL DEFAULT NULL COMMENT '封盖时间',
  `stockinboundid` bigint(20) NULL DEFAULT NULL COMMENT '成品入库单 Id',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_product_unit_productsn`(`productsn`) USING BTREE,
  INDEX `ix_mfg_product_unit_workorderid_status`(`workorderid`, `lifecyclestatus`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产单元（单台）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_product_unit
-- ----------------------------
INSERT INTO `mfg_product_unit` VALUES (815365004985605, 815359717143813, 812970988631301, 812971124634885, 'PU202606120001', 7, '{\"speaker\": true, \"microphone\": true, \"batteryMonitor\": true}', '2026-06-12 09:48:47.570824', '2026-06-12 10:09:15.964066', 815370650952965, '', 0, 1000000000000, '2026-06-12 09:48:43.963701', 1000000000000, '2026-06-12 10:11:42.606053');
INSERT INTO `mfg_product_unit` VALUES (816797808690437, 816789458031877, 812970988631301, 816789368050949, NULL, 5, NULL, '2026-06-16 10:58:52.857370', NULL, NULL, '', 0, 1000000000000, '2026-06-16 10:58:49.560957', 1000000000000, '2026-06-16 10:58:52.868034');
INSERT INTO `mfg_product_unit` VALUES (816798013068549, 816789458031877, 812970988631301, 816789368050949, NULL, 5, NULL, '2026-06-16 10:59:51.097657', NULL, NULL, '', 0, 1000000000000, '2026-06-16 10:59:39.429354', 1000000000000, '2026-06-16 10:59:51.097997');

-- ----------------------------
-- Table structure for mfg_product_unit_component
-- ----------------------------
DROP TABLE IF EXISTS `mfg_product_unit_component`;
CREATE TABLE `mfg_product_unit_component`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `productunitid` bigint(20) NOT NULL COMMENT 'Unit Id',
  `bomlineid` bigint(20) NULL DEFAULT NULL COMMENT 'BOM 行 Id（→ pd_bom_line）',
  `componenttype` int(11) NOT NULL COMMENT '1=Mainboard 2=Sensor（遗留，新数据可为 0）',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id',
  `componentsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '物料 SN',
  `inventoryserialid` bigint(20) NULL DEFAULT NULL COMMENT '→ sc_inventory_serial',
  `isactive` tinyint(1) NOT NULL DEFAULT 1 COMMENT '换件后旧记录 false',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_mfg_product_unit_component_unitid`(`productunitid`) USING BTREE,
  INDEX `ix_mfg_product_unit_component_sn`(`materialid`, `componentsn`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Unit 关键件绑定' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_product_unit_component
-- ----------------------------
INSERT INTO `mfg_product_unit_component` VALUES (815369923474693, 815365004985605, 812971175580933, 0, 812970146309381, 'N002-001', 815359580976389, 1, 1000000000000, '2026-06-12 10:08:44.781155', 1000000000000, '2026-06-12 10:08:44.781757');
INSERT INTO `mfg_product_unit_component` VALUES (815369923478789, 815365004985605, 812971229472005, 0, 812970016888069, 'N001-001', 815359588943109, 1, 1000000000000, '2026-06-12 10:08:44.781213', 1000000000000, '2026-06-12 10:08:44.781761');

-- ----------------------------
-- Table structure for mfg_product_unit_rework
-- ----------------------------
DROP TABLE IF EXISTS `mfg_product_unit_rework`;
CREATE TABLE `mfg_product_unit_rework`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `productunitid` bigint(20) NOT NULL COMMENT 'Unit Id',
  `componenttype` int(11) NOT NULL COMMENT '更换部件类型',
  `oldcomponentsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '旧 SN',
  `newcomponentsn` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '新 SN',
  `materialreturnid` bigint(20) NULL DEFAULT NULL COMMENT '生产退料单 Id',
  `reason` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '换件原因',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_mfg_product_unit_rework_unitid`(`productunitid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Unit 换件记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_product_unit_rework
-- ----------------------------

-- ----------------------------
-- Table structure for mfg_product_unit_test
-- ----------------------------
DROP TABLE IF EXISTS `mfg_product_unit_test`;
CREATE TABLE `mfg_product_unit_test`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `productunitid` bigint(20) NOT NULL COMMENT 'Unit Id',
  `testround` int(11) NOT NULL COMMENT '测试轮次',
  `passed` tinyint(1) NOT NULL COMMENT '是否通过',
  `failreason` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '失败原因',
  `testedtime` datetime(6) NOT NULL COMMENT '测试时间',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_mfg_product_unit_test_unitid`(`productunitid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Unit 测试记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_product_unit_test
-- ----------------------------
INSERT INTO `mfg_product_unit_test` VALUES (815365019858181, 815365004985605, 1, 1, '', '2026-06-12 09:48:47.571344', 1000000000000, '2026-06-12 09:48:47.585440');
INSERT INTO `mfg_product_unit_test` VALUES (816797822309637, 816797808690437, 1, 1, '', '2026-06-16 10:58:52.857730', 1000000000000, '2026-06-16 10:58:52.867479');
INSERT INTO `mfg_product_unit_test` VALUES (816798060860677, 816798013068549, 1, 1, '', '2026-06-16 10:59:51.097669', 1000000000000, '2026-06-16 10:59:51.097965');

-- ----------------------------
-- Table structure for mfg_work_order
-- ----------------------------
DROP TABLE IF EXISTS `mfg_work_order`;
CREATE TABLE `mfg_work_order`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `workorderno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '工单号',
  `status` int(11) NOT NULL COMMENT '状态（WorkOrderStatus）',
  `finishedproductid` bigint(20) NOT NULL COMMENT '生产成品 Id（→ pd_product）',
  `bomid` bigint(20) NOT NULL COMMENT '生产 BOM Id（→ pd_bom）',
  `plannedqty` decimal(18, 4) NOT NULL COMMENT '计划产量',
  `completedqty` decimal(18, 4) NOT NULL COMMENT '已完工入库累计数量',
  `issuewarehouseid` bigint(20) NOT NULL COMMENT '默认领料仓库',
  `receiptwarehouseid` bigint(20) NOT NULL COMMENT '默认成品入库仓库',
  `plannedstartdate` datetime(6) NULL DEFAULT NULL COMMENT '计划开工日期',
  `plannedenddate` datetime(6) NULL DEFAULT NULL COMMENT '计划完工日期',
  `actualstarttime` datetime(6) NULL DEFAULT NULL COMMENT '实际开工时间',
  `actualendtime` datetime(6) NULL DEFAULT NULL COMMENT '实际完工时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_work_order_workorderno`(`workorderno`) USING BTREE,
  INDEX `ix_mfg_work_order_status_finishedproductid`(`status`, `finishedproductid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产工单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_work_order
-- ----------------------------
INSERT INTO `mfg_work_order` VALUES (815359717143813, 'WO20260612092712', 4, 812970988631301, 812971124634885, 1.0000, 1.0000, 812984941798661, 812984994546949, NULL, NULL, '2026-06-12 09:47:22.257864', '2026-06-12 10:11:42.610894', '', 0, 1000000000000, '2026-06-12 09:27:12.987149', 1000000000000, '2026-06-12 10:11:42.611537');
INSERT INTO `mfg_work_order` VALUES (816789458031877, 'WO20260616102450', 2, 812970988631301, 816789368050949, 10.0000, 0.0000, 812984941798661, 812984994546949, NULL, NULL, NULL, NULL, '', 0, 1000000000000, '2026-06-16 10:24:50.824509', 1000000000000, '2026-06-16 10:24:54.281859');

-- ----------------------------
-- Table structure for mfg_work_order_issue
-- ----------------------------
DROP TABLE IF EXISTS `mfg_work_order_issue`;
CREATE TABLE `mfg_work_order_issue`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `issueno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '领料单号',
  `workorderid` bigint(20) NOT NULL COMMENT '生产工单 Id',
  `status` int(11) NOT NULL COMMENT '状态（WorkOrderIssueStatus）',
  `warehouseid` bigint(20) NOT NULL COMMENT '发料仓库',
  `issuedate` datetime(6) NOT NULL COMMENT '领料日期',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_work_order_issue_issueno`(`issueno`) USING BTREE,
  INDEX `ix_mfg_work_order_issue_workorderid`(`workorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产领料单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_work_order_issue
-- ----------------------------
INSERT INTO `mfg_work_order_issue` VALUES (815362208425221, 'WI20260612093721', 815359717143813, 2, 812984941798661, '2026-06-12 09:37:21.187051', '2026-06-12 09:47:22.195713', '', 0, 1000000000000, '2026-06-12 09:37:21.210519', 1000000000000, '2026-06-12 09:47:22.195992');
INSERT INTO `mfg_work_order_issue` VALUES (816789497304325, 'WI20260616102500', 816789458031877, 1, 812984941798661, '2026-06-16 10:25:00.386355', NULL, '', 0, 1000000000000, '2026-06-16 10:25:00.412015', 1000000000000, '2026-06-16 10:25:00.412356');

-- ----------------------------
-- Table structure for mfg_work_order_issue_line
-- ----------------------------
DROP TABLE IF EXISTS `mfg_work_order_issue_line`;
CREATE TABLE `mfg_work_order_issue_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `workorderissueid` bigint(20) NOT NULL COMMENT '领料单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id（BOM 子件）',
  `bomlineid` bigint(20) NULL DEFAULT NULL COMMENT 'BOM 明细行 Id（→ pd_bom_line）',
  `requiredqty` decimal(18, 4) NOT NULL COMMENT '应领数量',
  `issuedqty` decimal(18, 4) NOT NULL COMMENT '实领数量',
  `uomid` bigint(20) NOT NULL COMMENT '单位 Id',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_work_order_issue_line_issue_lineno`(`workorderissueid`, `lineno`) USING BTREE,
  INDEX `ix_mfg_work_order_issue_line_workorderissueid`(`workorderissueid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产领料单行（数量）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_work_order_issue_line
-- ----------------------------
INSERT INTO `mfg_work_order_issue_line` VALUES (815362208433413, 815362208425221, 1, 812970146309381, 812971175580933, 1.0000, 1.0000, 812966865941765, 1000000000000, '2026-06-12 09:37:21.231318', 1000000000000, '2026-06-12 09:37:21.231519');
INSERT INTO `mfg_work_order_issue_line` VALUES (815362208433414, 815362208425221, 2, 812970016888069, 812971229472005, 1.0000, 1.0000, 812966865941765, 1000000000000, '2026-06-12 09:37:21.236389', 1000000000000, '2026-06-12 09:37:21.236400');
INSERT INTO `mfg_work_order_issue_line` VALUES (815362208433415, 815362208425221, 3, 813978222306565, 813981257504005, 1.0000, 1.0000, 812966865941765, 1000000000000, '2026-06-12 09:37:21.239484', 1000000000000, '2026-06-12 09:37:21.239496');
INSERT INTO `mfg_work_order_issue_line` VALUES (816789497328901, 816789497304325, 1, 813978222306565, 816789369148677, 10.0000, 10.0000, 812966865941765, 1000000000000, '2026-06-16 10:25:00.438018', 1000000000000, '2026-06-16 10:25:00.438241');
INSERT INTO `mfg_work_order_issue_line` VALUES (816789497328902, 816789497304325, 2, 812970146309381, 816789369398533, 10.0000, 10.0000, 812966865941765, 1000000000000, '2026-06-16 10:25:00.444395', 1000000000000, '2026-06-16 10:25:00.444413');
INSERT INTO `mfg_work_order_issue_line` VALUES (816789497328903, 816789497304325, 3, 812970016888069, 816789370483973, 10.0000, 10.0000, 812966865941765, 1000000000000, '2026-06-16 10:25:00.448019', 1000000000000, '2026-06-16 10:25:00.448039');

-- ----------------------------
-- Table structure for mfg_work_order_issue_serial
-- ----------------------------
DROP TABLE IF EXISTS `mfg_work_order_issue_serial`;
CREATE TABLE `mfg_work_order_issue_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `workorderissueid` bigint(20) NOT NULL COMMENT '领料单 Id',
  `workorderissuelineid` bigint(20) NULL DEFAULT NULL COMMENT '领料行 Id',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '序列号',
  `inventoryserialid` bigint(20) NULL DEFAULT NULL COMMENT '序列号库存档案 Id（→ sc_inventory_serial）',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_mfg_work_order_issue_serial_issueid`(`workorderissueid`) USING BTREE,
  INDEX `ix_mfg_work_order_issue_serial_material_serial`(`materialid`, `serialno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产领料序列号' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_work_order_issue_serial
-- ----------------------------
INSERT INTO `mfg_work_order_issue_serial` VALUES (815364670211333, 815362208425221, 815362208433413, 812970146309381, 'N002-001', 815359580976389, 1000000000000, '2026-06-12 09:47:22.232943', 1000000000000, '2026-06-12 09:47:22.233025');
INSERT INTO `mfg_work_order_issue_serial` VALUES (815364670354693, 815362208425221, 815362208433414, 812970016888069, 'N001-001', 815359588943109, 1000000000000, '2026-06-12 09:47:22.251506', 1000000000000, '2026-06-12 09:47:22.251540');

-- ----------------------------
-- Table structure for mfg_work_order_receipt
-- ----------------------------
DROP TABLE IF EXISTS `mfg_work_order_receipt`;
CREATE TABLE `mfg_work_order_receipt`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `receiptno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '完工单号',
  `workorderid` bigint(20) NOT NULL COMMENT '生产工单 Id',
  `warehouseid` bigint(20) NOT NULL COMMENT '成品入库仓库',
  `receiptqty` decimal(18, 4) NOT NULL COMMENT '本次完工数量',
  `receiptdate` datetime(6) NOT NULL COMMENT '完工日期',
  `stockinboundid` bigint(20) NULL DEFAULT NULL COMMENT '过账后关联 sc_stock_inbound',
  `status` int(11) NOT NULL COMMENT '状态（WorkOrderReceiptStatus）',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_mfg_work_order_receipt_receiptno`(`receiptno`) USING BTREE,
  INDEX `ix_mfg_work_order_receipt_workorderid`(`workorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '生产完工入库单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of mfg_work_order_receipt
-- ----------------------------

-- ----------------------------
-- Table structure for pd_bom
-- ----------------------------
DROP TABLE IF EXISTS `pd_bom`;
CREATE TABLE `pd_bom`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'BOM 编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'BOM 名称',
  `version` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本',
  `bomtype` int(11) NOT NULL COMMENT 'BOM 类型（BomType）',
  `outputproductid` bigint(20) NOT NULL COMMENT '产出/套装产品 Id（→ pd_product）',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否默认版本',
  `effectivefrom` datetime(6) NULL DEFAULT NULL COMMENT '生效开始',
  `effectiveto` datetime(6) NULL DEFAULT NULL COMMENT '生效结束',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_pd_bom_code`(`code`) USING BTREE,
  INDEX `ix_pd_bom_outputproductid`(`outputproductid`) USING BTREE,
  INDEX `ix_pd_bom_bomtype`(`bomtype`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'BOM 头' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of pd_bom
-- ----------------------------
INSERT INTO `pd_bom` VALUES (812971124634885, 'S001', '四诊仪(白色)', 'V1.0', 1, 812970988631301, 0, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-05 15:28:00.514199', 1000000000000, '2026-06-16 10:23:10.998083');
INSERT INTO `pd_bom` VALUES (814046542042373, 'Bom-1001', '四诊仪', 'V1.0', 2, 812970988631301, 0, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-08 16:23:53.594138', 653335112912901, '2026-06-08 16:23:53.594392');
INSERT INTO `pd_bom` VALUES (814046725391621, 'BOM-1002', '四诊仪+打印机', 'V1.0', 2, 812970988631301, 0, NULL, NULL, 1, '', 0, 653335112912901, '2026-06-08 16:24:38.337378', 653335112912901, '2026-06-08 16:24:38.337426');
INSERT INTO `pd_bom` VALUES (816789183849733, 'S002', '四诊仪（黄色）', 'V1.0', 1, 812970988631301, 0, NULL, NULL, 1, '', 0, 1000000000000, '2026-06-16 10:23:43.873292', 1000000000000, '2026-06-16 10:23:43.873640');
INSERT INTO `pd_bom` VALUES (816789368050949, 'S003', '四诊仪（黄色 无麦克风）', 'V1.0', 1, 812970988631301, 0, NULL, NULL, 1, '', 0, 1000000000000, '2026-06-16 10:24:28.829980', 1000000000000, '2026-06-16 10:24:28.829995');

-- ----------------------------
-- Table structure for pd_bom_line
-- ----------------------------
DROP TABLE IF EXISTS `pd_bom_line`;
CREATE TABLE `pd_bom_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `bomid` bigint(20) NOT NULL COMMENT 'BOM 头 Id',
  `linetype` int(11) NOT NULL COMMENT '行类型（BomLineType）',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id（→ md_material）',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '子产品 Id（→ pd_product）',
  `qty` decimal(18, 4) NOT NULL COMMENT '用量',
  `uomid` bigint(20) NOT NULL COMMENT '单位 Id（→ md_unit）',
  `lossrate` decimal(18, 4) NOT NULL COMMENT '损耗率',
  `isoptional` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否可选',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_pd_bom_line_bomid`(`bomid`) USING BTREE,
  INDEX `ix_pd_bom_line_materialid`(`materialid`) USING BTREE,
  INDEX `ix_pd_bom_line_productid`(`productid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'BOM 明细' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of pd_bom_line
-- ----------------------------
INSERT INTO `pd_bom_line` VALUES (812971175580933, 812971124634885, 1, 812970146309381, NULL, 1.0000, 812966865941765, 0.0000, 0, 1, 653335112912901, '2026-06-05 15:28:12.952595', 653335112912901, '2026-06-05 15:28:12.952852');
INSERT INTO `pd_bom_line` VALUES (812971229472005, 812971124634885, 1, 812970016888069, NULL, 1.0000, 812966865941765, 0.0000, 0, 2, 653335112912901, '2026-06-05 15:28:26.090516', 653335112912901, '2026-06-05 15:28:26.090537');
INSERT INTO `pd_bom_line` VALUES (813981257504005, 812971124634885, 1, 813978222306565, NULL, 1.0000, 812966865941765, 0.0000, 0, 3, 653335112912901, '2026-06-08 11:58:14.968807', 653335112912901, '2026-06-08 11:58:14.969019');
INSERT INTO `pd_bom_line` VALUES (814046543013125, 814046542042373, 2, NULL, 812970988631301, 1.0000, 812966865941765, 0.0000, 0, 1, 653335112912901, '2026-06-08 16:23:53.830572', 653335112912901, '2026-06-08 16:23:53.830767');
INSERT INTO `pd_bom_line` VALUES (814046543459589, 814046542042373, 2, NULL, 812970658505989, 1.0000, 812966865941765, 0.0000, 0, 2, 653335112912901, '2026-06-08 16:23:53.919563', 653335112912901, '2026-06-08 16:23:53.919576');
INSERT INTO `pd_bom_line` VALUES (814046544430341, 814046542042373, 2, NULL, 812970568922373, 1.0000, 812966865941765, 0.0000, 0, 3, 653335112912901, '2026-06-08 16:23:54.156335', 653335112912901, '2026-06-08 16:23:54.156361');
INSERT INTO `pd_bom_line` VALUES (814046726448389, 814046725391621, 2, NULL, 812970988631301, 1.0000, 812966865941765, 0.0000, 0, 1, 653335112912901, '2026-06-08 16:24:38.594559', 653335112912901, '2026-06-08 16:24:38.594573');
INSERT INTO `pd_bom_line` VALUES (814046726706437, 814046725391621, 2, NULL, 812970658505989, 1.0000, 812966865941765, 0.0000, 0, 2, 653335112912901, '2026-06-08 16:24:38.657873', 653335112912901, '2026-06-08 16:24:38.657889');
INSERT INTO `pd_bom_line` VALUES (814046727783685, 814046725391621, 2, NULL, 812970568922373, 1.0000, 812966865941765, 0.0000, 0, 3, 653335112912901, '2026-06-08 16:24:38.920937', 653335112912901, '2026-06-08 16:24:38.920955');
INSERT INTO `pd_bom_line` VALUES (814046728025349, 814046725391621, 2, NULL, 812970460955909, 1.0000, 812966865941765, 0.0000, 0, 4, 653335112912901, '2026-06-08 16:24:38.980196', 653335112912901, '2026-06-08 16:24:38.980227');
INSERT INTO `pd_bom_line` VALUES (816789184939269, 816789183849733, 1, 814040467547397, NULL, 1.0000, 812966865941765, 0.0000, 0, 1, 1000000000000, '2026-06-16 10:23:44.128075', 1000000000000, '2026-06-16 10:23:44.128309');
INSERT INTO `pd_bom_line` VALUES (816789185303813, 816789183849733, 1, 813978222306565, NULL, 1.0000, 812966865941765, 0.0000, 0, 2, 1000000000000, '2026-06-16 10:23:44.213511', 1000000000000, '2026-06-16 10:23:44.213531');
INSERT INTO `pd_bom_line` VALUES (816789186327813, 816789183849733, 1, 812970146309381, NULL, 1.0000, 812966865941765, 0.0000, 0, 3, 1000000000000, '2026-06-16 10:23:44.463333', 1000000000000, '2026-06-16 10:23:44.463353');
INSERT INTO `pd_bom_line` VALUES (816789186708741, 816789183849733, 1, 812970016888069, NULL, 1.0000, 812966865941765, 0.0000, 0, 4, 1000000000000, '2026-06-16 10:23:44.557094', 1000000000000, '2026-06-16 10:23:44.557182');
INSERT INTO `pd_bom_line` VALUES (816789369148677, 816789368050949, 1, 813978222306565, NULL, 1.0000, 812966865941765, 0.0000, 0, 1, 1000000000000, '2026-06-16 10:24:29.097363', 1000000000000, '2026-06-16 10:24:29.097379');
INSERT INTO `pd_bom_line` VALUES (816789369398533, 816789368050949, 1, 812970146309381, NULL, 1.0000, 812966865941765, 0.0000, 0, 2, 1000000000000, '2026-06-16 10:24:29.158994', 1000000000000, '2026-06-16 10:24:29.159016');
INSERT INTO `pd_bom_line` VALUES (816789370483973, 816789368050949, 1, 812970016888069, NULL, 1.0000, 812966865941765, 0.0000, 0, 3, 1000000000000, '2026-06-16 10:24:29.423789', 1000000000000, '2026-06-16 10:24:29.423813');

-- ----------------------------
-- Table structure for pd_product
-- ----------------------------
DROP TABLE IF EXISTS `pd_product`;
CREATE TABLE `pd_product`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '产品编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '产品名称',
  `supplysource` int(11) NOT NULL COMMENT '供应来源（ProductSupplySource）',
  `baseuomid` bigint(20) NOT NULL COMMENT '基本单位 Id（→ md_unit）',
  `defaultsupplierid` bigint(20) NULL DEFAULT NULL COMMENT '默认供应商 Id（→ md_supplier）',
  `ispurchasable` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可采购',
  `isproducible` tinyint(1) NOT NULL DEFAULT 0 COMMENT '可生产',
  `isstockable` tinyint(1) NOT NULL DEFAULT 1 COMMENT '可库存',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理',
  `issaleable` tinyint(1) NOT NULL DEFAULT 1 COMMENT '可销售',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_pd_product_code`(`code`) USING BTREE,
  INDEX `ix_pd_product_supplysource`(`supplysource`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '产品主档' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of pd_product
-- ----------------------------
INSERT INTO `pd_product` VALUES (812970460955909, 'P001', '打印机', 2, 812966865941765, NULL, 1, 0, 1, 0, 1, 1, '', 0, 653335112912901, '2026-06-05 15:25:18.486286', 653335112912901, '2026-06-05 15:25:18.486535');
INSERT INTO `pd_product` VALUES (812970568922373, 'P002', '手持摄像头', 2, 812966865941765, NULL, 1, 0, 1, 0, 1, 1, '', 0, 653335112912901, '2026-06-05 15:25:44.823650', 653335112912901, '2026-06-05 15:25:44.823688');
INSERT INTO `pd_product` VALUES (812970658505989, 'P003', '充电器', 2, 812966865941765, NULL, 1, 0, 1, 0, 1, 1, '', 0, 653335112912901, '2026-06-05 15:26:06.695449', 653335112912901, '2026-06-05 15:26:06.695484');
INSERT INTO `pd_product` VALUES (812970988631301, 'p004', '四诊仪', 1, 812966865941765, NULL, 0, 1, 1, 1, 1, 1, '', 0, 653335112912901, '2026-06-05 15:27:27.291760', 653335112912901, '2026-06-08 11:53:23.128815');

-- ----------------------------
-- Table structure for reg_diagnosis_match_dimension
-- ----------------------------
DROP TABLE IF EXISTS `reg_diagnosis_match_dimension`;
CREATE TABLE `reg_diagnosis_match_dimension`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度名称',
  `dictcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '关联医疗字典编码',
  `reportfieldkey` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'AI 报告字段键',
  `modality` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'tongue|face|pulse|derived',
  `cardinality` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=single 2=multiple',
  `valuesource` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=vendor 2=llm 3=computed',
  `parentdimensionid` bigint(20) NULL DEFAULT NULL COMMENT '派生维度父 Id',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_diagnosis_match_dimension_code`(`code`) USING BTREE,
  INDEX `ix_reg_diagnosis_match_dimension_parent`(`parentdimensionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '诊断匹配维度' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_diagnosis_match_dimension
-- ----------------------------
INSERT INTO `reg_diagnosis_match_dimension` VALUES (826417446708485, 'Tongue_001_tongue', '体质', 'Tongue_001', '', 'tongue', 1, 1, NULL, 10, 1, '', 0, 1000000000000, '2026-07-13 15:21:13.990082', 1000000000000, '2026-07-13 15:21:13.990334');
INSERT INTO `reg_diagnosis_match_dimension` VALUES (826417477358853, 'Pulse_1001_pulse', '脉象', 'Pulse_1001', '', 'pulse', 1, 1, NULL, 10, 1, '', 0, 1000000000000, '2026-07-13 15:21:21.454085', 1000000000000, '2026-07-13 15:21:21.454148');
INSERT INTO `reg_diagnosis_match_dimension` VALUES (826417496929541, 'Facce_1001_face', '面色', 'Facce_1001', '', 'face', 1, 1, NULL, 10, 1, '', 0, 1000000000000, '2026-07-13 15:21:26.231775', 1000000000000, '2026-07-13 15:21:26.231808');
INSERT INTO `reg_diagnosis_match_dimension` VALUES (826693532045381, 'Pulse_1002_pulse', '腑脏', 'Pulse_1002', '', 'pulse', 1, 1, NULL, 10, 1, '', 0, 1000000000000, '2026-07-14 10:04:37.635297', 1000000000000, '2026-07-14 10:04:37.635597');

-- ----------------------------
-- Table structure for reg_diagnosis_match_dimension_item
-- ----------------------------
DROP TABLE IF EXISTS `reg_diagnosis_match_dimension_item`;
CREATE TABLE `reg_diagnosis_match_dimension_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `matchdimensionid` bigint(20) NOT NULL COMMENT '诊断匹配维度 Id',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '子项编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '子项名称',
  `matchvalue` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '匹配值',
  `matchlabel` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '显示名',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_diagnosis_match_dimension_item_code`(`code`) USING BTREE,
  INDEX `ix_reg_diagnosis_match_dimension_item_dimensionid`(`matchdimensionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '诊断匹配维度子项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_diagnosis_match_dimension_item
-- ----------------------------

-- ----------------------------
-- Table structure for reg_entitlement_grant
-- ----------------------------
DROP TABLE IF EXISTS `reg_entitlement_grant`;
CREATE TABLE `reg_entitlement_grant`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL COMMENT '客户 Id',
  `skuid` bigint(20) NOT NULL COMMENT 'SKU Id',
  `orderid` bigint(20) NULL DEFAULT NULL COMMENT '来源订单',
  `orderlineid` bigint(20) NULL DEFAULT NULL COMMENT '来源订单行',
  `specjson` json NOT NULL COMMENT '权益规格快照',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL DEFAULT NULL COMMENT '过期时间；NULL=永久',
  `status` int(11) NOT NULL DEFAULT 1 COMMENT '1=Active 2=Expired 3=Revoked',
  `source` int(11) NOT NULL DEFAULT 1 COMMENT '来源渠道',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_entitlement_grant_customer`(`customerid`, `status`, `expireat`) USING BTREE,
  INDEX `ix_reg_entitlement_grant_order`(`orderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐权益授予' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_entitlement_grant
-- ----------------------------

-- ----------------------------
-- Table structure for reg_entitlement_order
-- ----------------------------
DROP TABLE IF EXISTS `reg_entitlement_order`;
CREATE TABLE `reg_entitlement_order`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `orderno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '订单号',
  `customerid` bigint(20) NOT NULL COMMENT '客户 Id',
  `source` int(11) NOT NULL DEFAULT 1 COMMENT '1=Console 2=MiniProgram 3=Mall',
  `status` int(11) NOT NULL DEFAULT 2 COMMENT '1=Draft 2=Paid 3=Cancelled 4=Refunded',
  `totalamount` decimal(18, 2) NOT NULL COMMENT '订单金额',
  `currency` varchar(8) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'CNY' COMMENT '币种',
  `mallorderid` bigint(20) NULL DEFAULT NULL COMMENT '未来 mall_order.id',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `paidtime` datetime(6) NULL DEFAULT NULL COMMENT '支付/确认时间',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_entitlement_order_no`(`orderno`) USING BTREE,
  INDEX `ix_reg_entitlement_order_customer`(`customerid`, `createtime`) USING BTREE,
  INDEX `ix_reg_entitlement_order_status`(`status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐权益订单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_entitlement_order
-- ----------------------------

-- ----------------------------
-- Table structure for reg_entitlement_order_line
-- ----------------------------
DROP TABLE IF EXISTS `reg_entitlement_order_line`;
CREATE TABLE `reg_entitlement_order_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `orderid` bigint(20) NOT NULL COMMENT '订单 Id',
  `skuid` bigint(20) NOT NULL COMMENT 'SKU Id',
  `skucode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'SKU 编码快照',
  `skuname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'SKU 名称快照',
  `quantity` int(11) NOT NULL DEFAULT 1 COMMENT '数量（周期倍数）',
  `unitprice` decimal(18, 2) NOT NULL COMMENT '单价快照',
  `amount` decimal(18, 2) NOT NULL COMMENT '行金额',
  `durationdays` int(11) NOT NULL DEFAULT 365 COMMENT '每份有效天数快照',
  `entitlementspecjson` json NOT NULL COMMENT '权益规格快照',
  `stackpolicy` int(11) NOT NULL DEFAULT 2 COMMENT '叠加策略快照',
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_entitlement_order_line_order`(`orderid`) USING BTREE,
  INDEX `ix_reg_entitlement_order_line_sku`(`skuid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐权益订单明细' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_entitlement_order_line
-- ----------------------------

-- ----------------------------
-- Table structure for reg_entitlement_platform_config
-- ----------------------------
DROP TABLE IF EXISTS `reg_entitlement_platform_config`;
CREATE TABLE `reg_entitlement_platform_config`  (
  `id` bigint(20) NOT NULL COMMENT '固定 1',
  `defaultskuid` bigint(20) NULL DEFAULT NULL COMMENT '平台默认收费包 SKU Id',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐平台默认权益（单例）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_entitlement_platform_config
-- ----------------------------
INSERT INTO `reg_entitlement_platform_config` VALUES (1, 920442132821771001, 0, '2026-07-14 09:25:30.474569', 0, '2026-07-14 09:25:30.474569');

-- ----------------------------
-- Table structure for reg_entitlement_sku
-- ----------------------------
DROP TABLE IF EXISTS `reg_entitlement_sku`;
CREATE TABLE `reg_entitlement_sku`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'SKU 编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '名称',
  `price` decimal(18, 2) NOT NULL COMMENT '标价（元，Console 展示；在线支付后续用）',
  `durationdays` int(11) NOT NULL DEFAULT 365 COMMENT '默认有效天数',
  `entitlementspecjson` json NOT NULL COMMENT '权益规格模板',
  `stackpolicy` int(11) NOT NULL DEFAULT 2 COMMENT '1=Replace 2=Extend 3=Upgrade',
  `sortno` int(11) NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '上架状态',
  `skuscope` int(11) NOT NULL DEFAULT 2 COMMENT '1=Platform 2=Customer',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_entitlement_sku_code`(`code`) USING BTREE,
  INDEX `ix_reg_entitlement_sku_status`(`status`, `sortno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐收费包 SKU' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_entitlement_sku
-- ----------------------------
INSERT INTO `reg_entitlement_sku` VALUES (920442132821771001, 'reg_basic', '调理基础版', 0.00, 365, '{\"allowWeight\": false, \"maxPickCount\": 2, \"allowCustomPool\": true, \"allowedPickModes\": [\"random\"], \"maxPoolSizePerCell\": 5}', 2, 10, 1, 1, '示例：池 5 条、随机 2', 0, 0, '2026-07-13 17:10:52.993807', 0, '2026-07-14 09:25:04.663119');
INSERT INTO `reg_entitlement_sku` VALUES (920442132821771002, 'reg_pro', '调理专业版', 0.00, 365, '{\"allowWeight\": true, \"maxPickCount\": 5, \"allowCustomPool\": true, \"allowedPickModes\": [\"random\", \"weighted\", \"rotate\"], \"maxPoolSizePerCell\": 20}', 2, 20, 1, 2, '示例：池 20 条、随机 5、权重', 0, 0, '2026-07-13 17:10:52.993807', 0, '2026-07-13 17:10:52.993807');

-- ----------------------------
-- Table structure for reg_llm_customer_binding
-- ----------------------------
DROP TABLE IF EXISTS `reg_llm_customer_binding`;
CREATE TABLE `reg_llm_customer_binding`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL COMMENT '客户 Id',
  `profileid` bigint(20) NOT NULL COMMENT '→ reg_llm_profile.id',
  `status` int(11) NOT NULL DEFAULT 1 COMMENT '1=Active 2=Revoked',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL DEFAULT NULL COMMENT '过期；NULL=永久',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_llm_binding_customer`(`customerid`, `status`) USING BTREE,
  INDEX `ix_reg_llm_binding_profile`(`profileid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户 LLM 绑定（类权益 Grant）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_llm_customer_binding
-- ----------------------------

-- ----------------------------
-- Table structure for reg_llm_platform_config
-- ----------------------------
DROP TABLE IF EXISTS `reg_llm_platform_config`;
CREATE TABLE `reg_llm_platform_config`  (
  `id` bigint(20) NOT NULL COMMENT '主键，固定 1',
  `defaultprofileid` bigint(20) NULL DEFAULT NULL COMMENT '平台默认 → reg_llm_profile.id',
  `defaultpromptid` bigint(20) NULL DEFAULT NULL COMMENT '平台默认提示词 → reg_llm_prompt.id',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '平台默认 LLM' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_llm_platform_config
-- ----------------------------
INSERT INTO `reg_llm_platform_config` VALUES (1, 826710416547909, NULL, 0, '2026-07-14 10:46:38.075533', 0, '2026-07-14 03:13:40.733179');

-- ----------------------------
-- Table structure for reg_llm_profile
-- ----------------------------
DROP TABLE IF EXISTS `reg_llm_profile`;
CREATE TABLE `reg_llm_profile`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模型编码（→ Brain ai_llm_profile.code）',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '展示名称',
  `providercode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'openai/azure/deepseek/local 等',
  `modelname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '模型名',
  `endpoint` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT 'API 端点（本地多实例填不同地址）',
  `configjson` json NULL COMMENT 'temperature/max_tokens 等',
  `secretref` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '密钥引用或占位（勿存明文到文档）',
  `sortno` int(11) NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_llm_profile_code`(`code`) USING BTREE,
  INDEX `ix_reg_llm_profile_status`(`status`, `sortno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'LLM 模型目录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_llm_profile
-- ----------------------------
INSERT INTO `reg_llm_profile` VALUES (815380418030101, 'DefaultDistill', '默认蒸馏模型', 'openai-compatible', 'gpt-4o-mini', '', '{\"maxTokens\": 2048, \"temperature\": 0.3}', '', 10, 1, '占位；可改成任意本地/云端实例', 0, 0, '2026-07-14 10:46:38.077230', 0, '2026-07-14 10:46:38.077230');
INSERT INTO `reg_llm_profile` VALUES (826710416547909, 'qwen3:4b', 'qwen2.5:0.5b', '千问', 'qwen2.5:0.5b', 'http://127.0.0.1:11434/api/chat', '{\"maxTokens\": 2048, \"temperature\": 0.3}', '', 10, 1, '', 0, 1000000000000, '2026-07-14 11:13:19.829289', 1000000000000, '2026-07-14 11:13:35.554189');

-- ----------------------------
-- Table structure for reg_llm_prompt
-- ----------------------------
DROP TABLE IF EXISTS `reg_llm_prompt`;
CREATE TABLE `reg_llm_prompt`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '提示词编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '展示名称',
  `businessdomain` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '营业域（如 clinic/pharmacy/wellness）',
  `systemprompt` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '系统提示词',
  `userprompttemplate` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '用户提示词模板（可含 {{pulse}}/{{facts}} 占位）',
  `sortno` int(11) NOT NULL DEFAULT 10 COMMENT '排序',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_llm_prompt_code`(`code`) USING BTREE,
  INDEX `ix_reg_llm_prompt_domain`(`businessdomain`, `status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'LLM 提示词目录（营业域差异化）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_llm_prompt
-- ----------------------------
INSERT INTO `reg_llm_prompt` VALUES (815380418030201, 'DefaultClinicPrompt', '默认门诊域提示词', 'clinic', '你是中医调理助手。请根据脉象与体质相关事实，输出简洁、可运营配置匹配的体质标签。', '脉象事实：{{pulse}}\n其它字段：{{facts}}\n请给出一个体质衍生标签。', 10, 1, '占位；按客户营业域改写后绑定客户', 0, 0, '2026-07-24 17:08:45.739808', 0, '2026-07-24 17:08:45.739808');

-- ----------------------------
-- Table structure for reg_llm_prompt_customer_binding
-- ----------------------------
DROP TABLE IF EXISTS `reg_llm_prompt_customer_binding`;
CREATE TABLE `reg_llm_prompt_customer_binding`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `customerid` bigint(20) NOT NULL COMMENT '客户 Id',
  `promptid` bigint(20) NOT NULL COMMENT '→ reg_llm_prompt.id',
  `status` int(11) NOT NULL DEFAULT 1 COMMENT '1=Active 2=Revoked',
  `effectivefrom` datetime(6) NOT NULL COMMENT '生效时间',
  `expireat` datetime(6) NULL DEFAULT NULL COMMENT '过期；NULL=永久',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_llm_prompt_binding_customer`(`customerid`, `status`) USING BTREE,
  INDEX `ix_reg_llm_prompt_binding_prompt`(`promptid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '客户 LLM 提示词绑定（覆盖平台默认）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_llm_prompt_customer_binding
-- ----------------------------

-- ----------------------------
-- Table structure for reg_match_rule
-- ----------------------------
DROP TABLE IF EXISTS `reg_match_rule`;
CREATE TABLE `reg_match_rule`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `strategyid` bigint(20) NOT NULL COMMENT '→ reg_strategy.id',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '规则编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `priority` int(11) NOT NULL DEFAULT 100 COMMENT '越小越优先',
  `matchmode` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=any 2=all 3=first',
  `conditionsjson` json NOT NULL COMMENT '条件数组',
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_match_rule_strategy`(`strategyid`, `priority`) USING BTREE,
  INDEX `ix_reg_match_rule_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理匹配规则 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_match_rule
-- ----------------------------
INSERT INTO `reg_match_rule` VALUES (826684785225797, 826417603769605, '', '脉象=浮脉 且 脉象=浮脉', 30, 2, '[{\"values\": [\"浮脉\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1001_pulse\"}, {\"values\": [\"浮脉\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1001_pulse\"}]', 1, '组合推荐', 0, 1000000000000, '2026-07-14 09:29:02.192910', 1000000000000, '2026-07-14 10:16:55.651940');
INSERT INTO `reg_match_rule` VALUES (826691192377413, 826417603769605, '', '浮脉 · 脉象', 20, 1, '[{\"values\": [\"浮脉\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1001_pulse\"}]', 1, '', 0, 1000000000000, '2026-07-14 09:55:06.434931', 1000000000000, '2026-07-14 10:16:55.639879');
INSERT INTO `reg_match_rule` VALUES (826692728922181, 826417603769605, '', '沉脉 · 脉象', 10, 1, '[{\"values\": [\"沉脉\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1001_pulse\"}]', 1, '', 0, 1000000000000, '2026-07-14 10:01:21.542766', 1000000000000, '2026-07-14 10:16:55.603280');
INSERT INTO `reg_match_rule` VALUES (826699022331973, 826698849517637, 'R-Pulse_1002_pulse-肝', '肝 · 腑脏', 10, 1, '[{\"values\": [\"肝\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1002_pulse\"}]', 1, '', 0, 1000000000000, '2026-07-14 10:26:58.020208', 1000000000000, '2026-07-14 10:26:58.020246');
INSERT INTO `reg_match_rule` VALUES (826699022381125, 826698849517637, 'R-Pulse_1002_pulse-心', '心 · 腑脏', 20, 1, '[{\"values\": [\"心\"], \"modality\": \"pulse\", \"operator\": 2, \"handScope\": 1, \"dimensionCode\": \"Pulse_1002_pulse\"}]', 1, '', 0, 1000000000000, '2026-07-14 10:26:58.031181', 1000000000000, '2026-07-14 10:26:58.031217');

-- ----------------------------
-- Table structure for reg_medical_dict
-- ----------------------------
DROP TABLE IF EXISTS `reg_medical_dict`;
CREATE TABLE `reg_medical_dict`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典名称',
  `modality` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '诊测类型 tongue/face/pulse（必填）',
  `cardinality` int(11) NOT NULL DEFAULT 1 COMMENT '1=单值 2=多值',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_medical_dict_code`(`code`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '医疗业务字典' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_medical_dict
-- ----------------------------
INSERT INTO `reg_medical_dict` VALUES (826416883655941, 'Tongue_001', '体质', 'tongue', 1, '', 1, 0, 1000000000000, '2026-07-13 15:18:56.572538', 1000000000000, '2026-07-13 15:18:56.574442');
INSERT INTO `reg_medical_dict` VALUES (826417019720965, 'Facce_1001', '面色', 'face', 1, '', 1, 0, 1000000000000, '2026-07-13 15:19:29.726777', 1000000000000, '2026-07-13 15:19:29.726816');
INSERT INTO `reg_medical_dict` VALUES (826417240630533, 'Pulse_1001', '脉象', 'pulse', 2, '', 1, 0, 1000000000000, '2026-07-13 15:20:23.659030', 1000000000000, '2026-07-13 16:23:34.114756');
INSERT INTO `reg_medical_dict` VALUES (826432747721989, 'Pulse_1002', '腑脏', 'pulse', 1, '', 1, 0, 1000000000000, '2026-07-13 16:23:29.633879', 1000000000000, '2026-07-13 16:23:29.635648');

-- ----------------------------
-- Table structure for reg_medical_dict_item
-- ----------------------------
DROP TABLE IF EXISTS `reg_medical_dict_item`;
CREATE TABLE `reg_medical_dict_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `dictcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '字典编码',
  `label` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '显示标签',
  `value` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '值',
  `tagtype` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '标签样式',
  `ordinal` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_medical_dict_item_dict_value`(`dictcode`, `value`) USING BTREE,
  INDEX `ix_reg_medical_dict_item_dictcode`(`dictcode`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '医疗业务字典项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_medical_dict_item
-- ----------------------------
INSERT INTO `reg_medical_dict_item` VALUES (826416949171461, 'Tongue_001', '体质', '阴虚', '阴虚', 0, 1, 0, 1000000000000, '2026-07-13 15:19:12.516045', 1000000000000, '2026-07-13 15:19:12.516208');
INSERT INTO `reg_medical_dict_item` VALUES (826417143829765, 'Facce_1001', '面色', '淡红', '', 0, 1, 0, 1000000000000, '2026-07-13 15:20:00.026563', 1000000000000, '2026-07-13 15:20:00.026609');
INSERT INTO `reg_medical_dict_item` VALUES (826417184027909, 'Facce_1001', '面色', '淡黄', '', 0, 1, 0, 1000000000000, '2026-07-13 15:20:09.839658', 1000000000000, '2026-07-13 15:20:09.839676');
INSERT INTO `reg_medical_dict_item` VALUES (826417295242501, 'Pulse_1001', '脉象', '沉脉', '', 0, 1, 0, 1000000000000, '2026-07-13 15:20:36.991849', 1000000000000, '2026-07-13 15:20:36.991861');
INSERT INTO `reg_medical_dict_item` VALUES (826417337898245, 'Pulse_1001', '脉象', '浮脉', '', 0, 1, 0, 1000000000000, '2026-07-13 15:20:47.406147', 1000000000000, '2026-07-13 15:20:47.406198');
INSERT INTO `reg_medical_dict_item` VALUES (826432839800069, 'Pulse_1002', '俯脏', '心', '', 0, 1, 0, 1000000000000, '2026-07-13 16:23:52.063860', 1000000000000, '2026-07-13 16:23:52.064036');
INSERT INTO `reg_medical_dict_item` VALUES (826432898934021, 'Pulse_1002', '俯脏', '肝', '', 0, 1, 0, 1000000000000, '2026-07-13 16:24:06.487067', 1000000000000, '2026-07-13 16:24:06.487090');

-- ----------------------------
-- Table structure for reg_output_channel
-- ----------------------------
DROP TABLE IF EXISTS `reg_output_channel`;
CREATE TABLE `reg_output_channel`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '维度编码',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '显示名称',
  `itemtype` int(11) NOT NULL COMMENT 'RegulationTemplateItemType',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT '?? Id?NULL=????',
  `sortno` int(11) NOT NULL DEFAULT 10 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_output_channel_scope_code`(`customerid`, `code`) USING BTREE,
  UNIQUE INDEX `uk_reg_output_channel_scope_itemtype`(`customerid`, `itemtype`) USING BTREE,
  INDEX `ix_reg_output_channel_customer`(`customerid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理推荐输出维度' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_output_channel
-- ----------------------------
INSERT INTO `reg_output_channel` VALUES (920442132821761001, 'physical_therapy', '理疗', 6, NULL, 10, 1, '', 1, 0, '2026-07-13 15:17:23.703055', 1000000000000, '2026-07-13 16:43:34.000000');
INSERT INTO `reg_output_channel` VALUES (920442132821761002, 'food_therapy', '食疗', 2, NULL, 20, 1, '', 1, 0, '2026-07-13 15:17:23.703055', 1000000000000, '2026-07-13 16:43:32.000000');
INSERT INTO `reg_output_channel` VALUES (920442132821761003, 'product', '产品', 1, NULL, 30, 1, '', 0, 0, '2026-07-13 15:17:23.703055', 0, '2026-07-13 15:17:23.703055');

-- ----------------------------
-- Table structure for reg_rule_output
-- ----------------------------
DROP TABLE IF EXISTS `reg_rule_output`;
CREATE TABLE `reg_rule_output`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `ruleid` bigint(20) NOT NULL COMMENT '→ reg_match_rule.id',
  `itemtype` int(11) NOT NULL DEFAULT 1 COMMENT 'RegulationTemplateItemType',
  `title` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `content` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '富文本 HTML',
  `presetjson` mediumtext CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '结构化预设 JSON（含产品池）',
  `relatedmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '关联物料',
  `sortno` int(11) NOT NULL DEFAULT 0,
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_rule_output_rule`(`ruleid`, `sortno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理规则输出 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_rule_output
-- ----------------------------
INSERT INTO `reg_rule_output` VALUES (826684785471557, 826684785225797, 1, '感冒灵', '<p>12312312</p>', '{\"dimensionCode\":\"Pulse_1001_pulse\",\"matchValue\":\"\\u6D6E\\u8109\",\"dimensionItemId\":null,\"productPool\":[{\"id\":\"d68873e2-5a07-43cf-9b9b-939223eff6d4\",\"title\":\"\\u611F\\u5192\\u7075\",\"content\":\"\\u003Cp\\u003E12312312\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1}],\"pickPolicy\":{\"mode\":\"random\",\"pickCount\":1}}', NULL, 0, 1, 0, 1000000000000, '2026-07-14 09:29:02.239770', 1000000000000, '2026-07-14 10:01:21.657542');
INSERT INTO `reg_rule_output` VALUES (826691192565829, 826691192377413, 1, '退烧', '<p>4</p>', '{\"dimensionCode\":\"Pulse_1001_pulse\",\"matchValue\":\"\\u6D6E\\u8109\",\"dimensionItemId\":\"826417337898245\",\"productPool\":[{\"id\":\"469bf59b-2279-4d9a-9ab1-23a2974edf25\",\"title\":\"\\u9000\\u70E7\",\"content\":\"\\u003Cp\\u003E4\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1}],\"pickPolicy\":{\"mode\":\"random\",\"pickCount\":1}}', NULL, 0, 1, 0, 1000000000000, '2026-07-14 09:55:06.514675', 1000000000000, '2026-07-14 10:16:55.646685');
INSERT INTO `reg_rule_output` VALUES (826692728946757, 826692728922181, 1, '感冒灵', '<p>4</p>', '{\"dimensionCode\":\"Pulse_1001_pulse\",\"matchValue\":\"\\u6C89\\u8109\",\"dimensionItemId\":\"826417295242501\",\"productPool\":[{\"id\":\"da710183-8c19-4f94-a25e-5ac1aa613be5\",\"title\":\"\\u611F\\u5192\\u7075\",\"content\":\"\\u003Cp\\u003E4\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1},{\"id\":\"8bdae492-aa00-4a78-bef1-c53bd7e3dd80\",\"title\":\"\\u4E09\\u4E5D\",\"content\":\"\\u003Cp\\u003E444\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1}],\"pickPolicy\":{\"mode\":\"random\",\"pickCount\":1}}', NULL, 0, 1, 0, 1000000000000, '2026-07-14 10:01:21.600838', 1000000000000, '2026-07-14 10:16:55.633293');
INSERT INTO `reg_rule_output` VALUES (826699022360645, 826699022331973, 1, '龙井', '<p>4</p>', '{\"dimensionCode\":\"Pulse_1002_pulse\",\"matchValue\":\"\\u809D\",\"dimensionItemId\":\"826432898934021\",\"productPool\":[{\"id\":\"af8e719d-9196-4b23-b9d9-71ffd9a04582\",\"title\":\"\\u9F99\\u4E95\",\"content\":\"\\u003Cp\\u003E4\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1},{\"id\":\"dee9ce76-fe74-4291-bade-5c29dda30641\",\"title\":\"\\u666E\\u6D31\",\"content\":\"\",\"relatedMaterialId\":null,\"weight\":1}],\"pickPolicy\":{\"mode\":\"random\",\"pickCount\":1}}', NULL, 0, 1, 0, 1000000000000, '2026-07-14 10:26:58.027581', 1000000000000, '2026-07-14 10:26:58.027618');
INSERT INTO `reg_rule_output` VALUES (826699022397509, 826699022381125, 1, '红茶', '<p>4</p>', '{\"dimensionCode\":\"Pulse_1002_pulse\",\"matchValue\":\"\\u5FC3\",\"dimensionItemId\":\"826432839800069\",\"productPool\":[{\"id\":\"86e6b3f9-6c0b-4471-8ed4-97dbef11203e\",\"title\":\"\\u7EA2\\u8336\",\"content\":\"\\u003Cp\\u003E4\\u003C/p\\u003E\",\"relatedMaterialId\":null,\"weight\":1}],\"pickPolicy\":{\"mode\":\"random\",\"pickCount\":1}}', NULL, 0, 1, 0, 1000000000000, '2026-07-14 10:26:58.035845', 1000000000000, '2026-07-14 10:26:58.035885');

-- ----------------------------
-- Table structure for reg_strategy
-- ----------------------------
DROP TABLE IF EXISTS `reg_strategy`;
CREATE TABLE `reg_strategy`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '策略编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '策略名称',
  `scopetype` int(11) NOT NULL COMMENT '1=Global 2=Customer',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT 'Customer scope',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '机型分支',
  `pipelinetype` tinyint(4) NOT NULL DEFAULT 1 COMMENT '1=DirectMatch 2=PulsePattern 3=PulseOrgan 4=LlmFromPulse 5=Composite',
  `capabilityconfigjson` json NULL COMMENT '模态能力：modalities/combinationMode',
  `llmconfigjson` json NULL COMMENT 'LLM 步骤配置（pipelineType=4）',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Global 兜底',
  `version` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL DEFAULT NULL,
  `effectiveto` datetime(6) NULL DEFAULT NULL,
  `status` tinyint(1) NOT NULL DEFAULT 1,
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL DEFAULT 0,
  `createtime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
  `modifyby` bigint(20) NOT NULL DEFAULT 0,
  `modifytime` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_strategy_code`(`code`) USING BTREE,
  INDEX `ix_reg_strategy_customer`(`customerid`, `isactive`) USING BTREE,
  INDEX `ix_reg_strategy_pipeline`(`pipelinetype`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理策略 v2' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_strategy
-- ----------------------------
INSERT INTO `reg_strategy` VALUES (826417603769605, 'Platform_001', '三合一报告', 1, NULL, NULL, 2, '{\"slots\": {\"face\": \"off\", \"pulse\": \"standalone\", \"tongue\": \"off\"}, \"modalities\": [\"pulse\"], \"outputMode\": \"rule_table\", \"combinationMode\": 1, \"requiredModalities\": []}', '{}', 1, 0, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-13 15:21:52.340634', 1000000000000, '2026-07-14 10:16:55.535434');
INSERT INTO `reg_strategy` VALUES (826424445035781, '1', '1', 2, 824686727009541, NULL, 4, '{\"slots\": {\"face\": \"standalone\", \"pulse\": \"standalone\", \"tongue\": \"standalone\"}, \"modalities\": [\"tongue\", \"face\", \"pulse\"], \"outputMode\": \"rule_table\", \"combinationMode\": 2, \"requiredModalities\": []}', '{}', 1, 0, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-13 15:49:42.576070', 1000000000000, '2026-07-13 15:49:42.577898');
INSERT INTO `reg_strategy` VALUES (826698849517637, '脉诊002', '脉诊-俯脏推荐', 1, NULL, NULL, 2, '{\"slots\": {\"face\": \"off\", \"pulse\": \"standalone\", \"tongue\": \"off\"}, \"modalities\": [\"pulse\"], \"outputMode\": \"rule_table\", \"combinationMode\": 1, \"requiredModalities\": []}', '{}', 0, 0, 'v1', NULL, NULL, 1, '', 0, 1000000000000, '2026-07-14 10:26:15.838697', 1000000000000, '2026-07-14 10:26:58.012751');

-- ----------------------------
-- Table structure for reg_template
-- ----------------------------
DROP TABLE IF EXISTS `reg_template`;
CREATE TABLE `reg_template`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模板编码',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '模板名称',
  `scopetype` int(11) NOT NULL COMMENT '作用域（RegulationTemplateScopeType：Global/Customer）',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT 'Legacy 客户 Id（ScopeType=Customer 时必填）',
  `devicemodelmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '设备型号物料 Id',
  `matchdimensionid` bigint(20) NOT NULL COMMENT '主匹配维度 Id',
  `isactive` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否当前启用',
  `isdefault` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否平台兜底模板',
  `version` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '版本号',
  `effectivefrom` datetime(6) NULL DEFAULT NULL COMMENT '生效开始时间',
  `effectiveto` datetime(6) NULL DEFAULT NULL COMMENT '生效结束时间',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_reg_template_code`(`code`) USING BTREE,
  INDEX `ix_reg_template_matchdimensionid`(`matchdimensionid`) USING BTREE,
  INDEX `ix_reg_template_customerid`(`customerid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理方案主模板' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_template
-- ----------------------------

-- ----------------------------
-- Table structure for reg_template_item
-- ----------------------------
DROP TABLE IF EXISTS `reg_template_item`;
CREATE TABLE `reg_template_item`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `templateid` bigint(20) NOT NULL COMMENT '主模板 Id',
  `dimensionitemid` bigint(20) NOT NULL COMMENT '平台维度子项 Id',
  `itemtype` int(11) NOT NULL COMMENT '输出类型（RegulationTemplateItemType）',
  `title` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '输出标题',
  `content` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '预设内容',
  `presetjson` varchar(4000) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '结构化预设 JSON',
  `relatedmaterialid` bigint(20) NULL DEFAULT NULL COMMENT '关联物料 Id',
  `sortno` int(11) NOT NULL DEFAULT 0 COMMENT '排序号',
  `status` tinyint(1) NOT NULL DEFAULT 1 COMMENT '启用状态',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_reg_template_item_templateid`(`templateid`) USING BTREE,
  INDEX `ix_reg_template_item_dimensionitemid`(`dimensionitemid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '调理方案模板输出项' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reg_template_item
-- ----------------------------

-- ----------------------------
-- Table structure for sal_sales_order
-- ----------------------------
DROP TABLE IF EXISTS `sal_sales_order`;
CREATE TABLE `sal_sales_order`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `orderno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '销售单号',
  `idempotencykey` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '幂等键',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT '客户 Id（线下必填；线上激活后回填）',
  `serviceregionid` bigint(20) NOT NULL COMMENT '服务区域 Id（→ md_service_region）',
  `orderdate` datetime(6) NOT NULL COMMENT '订单日期',
  `status` int(11) NOT NULL COMMENT 'SalesOrderStatus',
  `channeltype` int(11) NOT NULL DEFAULT 1 COMMENT '渠道类型：1=线下 2=电商 3=小程序 4=代理',
  `channelsource` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '渠道来源（门店/店铺编码）',
  `externalorderno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '外部平台订单号',
  `deliverymode` int(11) NOT NULL DEFAULT 1 COMMENT '1=快递 2=非快递/自提',
  `consigneename` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货人',
  `consigneemobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货手机',
  `consigneeregioncode` varchar(12) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '省市区编码',
  `consigneeaddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货地址',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `currency` varchar(8) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'CNY' COMMENT '币种',
  `totalamount` decimal(18, 4) NOT NULL COMMENT '订单金额合计',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sal_sales_order_orderno`(`orderno`) USING BTREE,
  UNIQUE INDEX `uk_sal_sales_order_idempotencykey`(`idempotencykey`) USING BTREE,
  INDEX `ix_sal_sales_order_customerid_status`(`customerid`, `status`) USING BTREE,
  INDEX `ix_sal_sales_order_serviceregionid`(`serviceregionid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '销售订单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sal_sales_order
-- ----------------------------
INSERT INTO `sal_sales_order` VALUES (815376187057413, 'SO202606120001', '25ba9b2508e14d148e2603779962280a', NULL, 1, '2026-06-12 10:34:13.938658', 4, 2, '', 'PDD-20260403123', 1, 'Snow', '18820168598', '', '广东省深圳市', '', 'CNY', 0.0000, 0, 1000000000000, '2026-06-12 10:34:14.018039', 1000000000000, '2026-06-12 11:55:31.665608');
INSERT INTO `sal_sales_order` VALUES (816790027769093, 'SO202606160001', '9785c629cfa7472b8596765e3009438f', NULL, 814661151749381, '2026-06-16 10:27:09.893002', 2, 2, '', '杀杀杀', 1, '大多数的', '1221', '', '12311233', '', 'CNY', 0.0000, 0, 1000000000000, '2026-06-16 10:27:09.973300', 1000000000000, '2026-06-16 10:27:12.777728');

-- ----------------------------
-- Table structure for sal_sales_order_kit
-- ----------------------------
DROP TABLE IF EXISTS `sal_sales_order_kit`;
CREATE TABLE `sal_sales_order_kit`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `salesorderid` bigint(20) NOT NULL COMMENT '销售单 Id',
  `kitlineno` int(11) NOT NULL COMMENT '套装行号',
  `saleskitbomid` bigint(20) NOT NULL COMMENT '销售套装 BOM Id',
  `kitqty` decimal(18, 4) NOT NULL COMMENT '套装数量',
  `saleskitbomcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '套装编码快照',
  `saleskitbomname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '套装名称快照',
  `saleskitbomversion` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '套装版本快照',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sal_sales_order_kit_so_lineno`(`salesorderid`, `kitlineno`) USING BTREE,
  INDEX `ix_sal_sales_order_kit_bomid`(`saleskitbomid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '销售订单套装行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sal_sales_order_kit
-- ----------------------------
INSERT INTO `sal_sales_order_kit` VALUES (815376187081989, 815376187057413, 1, 814046542042373, 1.0000, 'Bom-1001', '四诊仪', 'V1.0', 0, 1000000000000, '2026-06-12 10:34:14.018047', 1000000000000, '2026-06-12 10:34:14.018695');
INSERT INTO `sal_sales_order_kit` VALUES (816790027785477, 816790027769093, 1, 814046725391621, 1.0000, 'BOM-1002', '四诊仪+打印机', 'V1.0', 0, 1000000000000, '2026-06-16 10:27:09.973309', 1000000000000, '2026-06-16 10:27:09.974029');

-- ----------------------------
-- Table structure for sal_sales_order_line
-- ----------------------------
DROP TABLE IF EXISTS `sal_sales_order_line`;
CREATE TABLE `sal_sales_order_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `salesorderid` bigint(20) NOT NULL COMMENT '销售单 Id',
  `salesorderkitid` bigint(20) NULL DEFAULT NULL COMMENT '来源套装行 Id',
  `bomlineid` bigint(20) NULL DEFAULT NULL COMMENT '来源 BOM 明细 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `productid` bigint(20) NOT NULL COMMENT '成品 Id（→ pd_product）',
  `productcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '产品编码快照',
  `productname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '产品名称快照',
  `qty` decimal(18, 4) NOT NULL COMMENT '数量',
  `uomid` bigint(20) NOT NULL COMMENT '单位',
  `uomsymbol` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '单位符号快照',
  `uomname` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '单位名称快照',
  `unitprice` decimal(18, 4) NOT NULL COMMENT '成交单价',
  `lineamount` decimal(18, 4) NOT NULL COMMENT '行金额',
  `shippedqty` decimal(18, 4) NOT NULL COMMENT '已出库数量',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sal_sales_order_line_so_lineno`(`salesorderid`, `lineno`) USING BTREE,
  INDEX `ix_sal_sales_order_line_kit`(`salesorderkitid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '销售订单行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sal_sales_order_line
-- ----------------------------
INSERT INTO `sal_sales_order_line` VALUES (815376187086085, 815376187057413, 815376187081989, 814046543013125, 1, 812970988631301, 'p004', '四诊仪', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 1.0000, '', 0, 1000000000000, '2026-06-12 10:34:14.018052', 1000000000000, '2026-06-12 11:55:31.649550');
INSERT INTO `sal_sales_order_line` VALUES (815376187102469, 815376187057413, 815376187081989, 814046543459589, 2, 812970658505989, 'P003', '充电器', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 1.0000, '', 0, 1000000000000, '2026-06-12 10:34:14.018053', 1000000000000, '2026-06-12 11:55:31.659517');
INSERT INTO `sal_sales_order_line` VALUES (815376187102470, 815376187057413, 815376187081989, 814046544430341, 3, 812970568922373, 'P002', '手持摄像头', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 1.0000, '', 0, 1000000000000, '2026-06-12 10:34:14.018053', 1000000000000, '2026-06-12 11:55:31.665607');
INSERT INTO `sal_sales_order_line` VALUES (816790027789573, 816790027769093, 816790027785477, 814046726448389, 1, 812970988631301, 'p004', '四诊仪', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 0.0000, '', 0, 1000000000000, '2026-06-16 10:27:09.973314', 1000000000000, '2026-06-16 10:27:09.974034');
INSERT INTO `sal_sales_order_line` VALUES (816790027797765, 816790027769093, 816790027785477, 814046726706437, 2, 812970658505989, 'P003', '充电器', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 0.0000, '', 0, 1000000000000, '2026-06-16 10:27:09.973319', 1000000000000, '2026-06-16 10:27:09.974036');
INSERT INTO `sal_sales_order_line` VALUES (816790027797766, 816790027769093, 816790027785477, 814046727783685, 3, 812970568922373, 'P002', '手持摄像头', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 0.0000, '', 0, 1000000000000, '2026-06-16 10:27:09.973319', 1000000000000, '2026-06-16 10:27:09.974036');
INSERT INTO `sal_sales_order_line` VALUES (816790027797767, 816790027769093, 816790027785477, 814046728025349, 4, 812970460955909, 'P001', '打印机', 1.0000, 812966865941765, 'pcs', '个', 0.0000, 0.0000, 0.0000, '', 0, 1000000000000, '2026-06-16 10:27:09.973319', 1000000000000, '2026-06-16 10:27:09.974036');

-- ----------------------------
-- Table structure for sc_inventory_balance
-- ----------------------------
DROP TABLE IF EXISTS `sc_inventory_balance`;
CREATE TABLE `sc_inventory_balance`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `warehouseid` bigint(20) NOT NULL COMMENT '仓库 Id',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '产品 Id',
  `qtyonhand` decimal(18, 4) NOT NULL COMMENT '现存数量',
  `qtyreserved` decimal(18, 4) NOT NULL COMMENT '预留数量',
  `version` int(11) NOT NULL DEFAULT 0 COMMENT '乐观锁版本',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_inventory_balance_wh_material`(`warehouseid`, `materialid`) USING BTREE,
  UNIQUE INDEX `uk_sc_inventory_balance_wh_product`(`warehouseid`, `productid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '数量库存账' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_inventory_balance
-- ----------------------------
INSERT INTO `sc_inventory_balance` VALUES (815359580632325, 812984941798661, 812970146309381, NULL, 0.0000, 0.0000, 1, 1000000000000, '2026-06-12 09:26:39.652143', 1000000000000, '2026-06-12 09:47:22.125816');
INSERT INTO `sc_inventory_balance` VALUES (815359588881669, 812984941798661, 812970016888069, NULL, 0.0000, 0.0000, 1, 1000000000000, '2026-06-12 09:26:41.650060', 1000000000000, '2026-06-12 09:47:22.142922');
INSERT INTO `sc_inventory_balance` VALUES (815364522534149, 812984941798661, 813978222306565, NULL, 0.0000, 0.0000, 1, 1000000000000, '2026-06-12 09:46:46.172189', 1000000000000, '2026-06-12 09:47:22.149944');
INSERT INTO `sc_inventory_balance` VALUES (815370651628805, 812984994546949, NULL, 812970988631301, 0.0000, 0.0000, 6, 1000000000000, '2026-06-12 10:11:42.530758', 1000000000000, '2026-06-12 11:59:23.469113');
INSERT INTO `sc_inventory_balance` VALUES (815387451630853, 812984994546949, NULL, 812970568922373, 0.0000, 0.0000, 6, 1000000000000, '2026-06-12 11:20:04.094501', 1000000000000, '2026-06-12 11:59:23.469113');
INSERT INTO `sc_inventory_balance` VALUES (815387922056453, 812984994546949, NULL, 812970658505989, 0.0000, 0.0000, 6, 1000000000000, '2026-06-12 11:21:58.929163', 1000000000000, '2026-06-12 11:59:23.469113');

-- ----------------------------
-- Table structure for sc_inventory_serial
-- ----------------------------
DROP TABLE IF EXISTS `sc_inventory_serial`;
CREATE TABLE `sc_inventory_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id（与 productid 二选一）',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '成品 Id（产品 SN）',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '序列号',
  `warehouseid` bigint(20) NOT NULL COMMENT '当前所在仓库',
  `status` int(11) NOT NULL COMMENT '状态（InventorySerialStatus）',
  `stockinboundid` bigint(20) NULL DEFAULT NULL COMMENT '首次入库单 Id',
  `workorderid` bigint(20) NULL DEFAULT NULL COMMENT '关联生产工单 Id',
  `productunitid` bigint(20) NULL DEFAULT NULL COMMENT '生产 Unit Id（→ mfg_product_unit）',
  `lasttransactionid` bigint(20) NULL DEFAULT NULL COMMENT '最近库存流水 Id',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_inventory_serial_material_serial`(`materialid`, `serialno`) USING BTREE,
  UNIQUE INDEX `uk_sc_inventory_serial_product_serial`(`productid`, `serialno`) USING BTREE,
  INDEX `ix_sc_inventory_serial_warehouseid_status`(`warehouseid`, `status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '序列号库存档案' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_inventory_serial
-- ----------------------------
INSERT INTO `sc_inventory_serial` VALUES (815359580976389, 812970146309381, NULL, 'N002-001', 812984941798661, 3, 815356903118085, 815359717143813, 815365004985605, NULL, '', 1000000000000, '2026-06-12 09:26:39.742590', 1000000000000, '2026-06-12 09:49:01.341929');
INSERT INTO `sc_inventory_serial` VALUES (815359588943109, 812970016888069, NULL, 'N001-001', 812984941798661, 3, 815356709860613, 815359717143813, 815365004985605, NULL, '', 1000000000000, '2026-06-12 09:26:41.664647', 1000000000000, '2026-06-12 10:08:44.668422');
INSERT INTO `sc_inventory_serial` VALUES (815370651948293, NULL, 812970988631301, 'PU202606120001', 812984994546949, 5, 815370650952965, 815359717143813, NULL, NULL, '', 1000000000000, '2026-06-12 10:11:42.594678', 1000000000000, '2026-06-12 11:55:31.544700');

-- ----------------------------
-- Table structure for sc_purchase_order
-- ----------------------------
DROP TABLE IF EXISTS `sc_purchase_order`;
CREATE TABLE `sc_purchase_order`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `orderno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '采购单号',
  `idempotencykey` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '创建幂等键',
  `supplierid` bigint(20) NOT NULL COMMENT '供应商 Id（→ md_supplier）',
  `purchasecategory` int(11) NOT NULL DEFAULT 1 COMMENT '采购分类（PurchaseCategory）',
  `orderdate` datetime(6) NOT NULL COMMENT '订单日期',
  `expecteddate` datetime(6) NULL DEFAULT NULL COMMENT '预计到货日期',
  `status` int(11) NOT NULL COMMENT '状态（PurchaseOrderStatus）',
  `totalamount` decimal(18, 4) NULL DEFAULT NULL COMMENT '总金额',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `rowversion` timestamp(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6) COMMENT '并发令牌',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_order_orderno`(`orderno`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_order_idempotencykey`(`idempotencykey`) USING BTREE,
  INDEX `ix_sc_purchase_order_supplierid_status`(`supplierid`, `status`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '采购订单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_purchase_order
-- ----------------------------
INSERT INTO `sc_purchase_order` VALUES (815132796982533, 'PO202606110001', 'be9580e3e6414392a5c5221251189bc0', 812967095637253, 1, '2026-06-11 18:03:52.533532', '2026-06-11 00:00:00.000000', 3, 2000.0000, '', '2026-06-12 09:26:39.659354', 0, 1000000000000, '2026-06-11 18:03:52.667136', 1000000000000, '2026-06-12 09:26:39.652520');
INSERT INTO `sc_purchase_order` VALUES (815132959053061, 'PO202606110002', 'b41be0e41e954314abf8ef02ddc5400a', 812967055521029, 1, '2026-06-11 18:04:32.101388', '2026-06-11 00:00:00.000000', 3, NULL, '', '2026-06-12 09:26:41.653305', 0, 1000000000000, '2026-06-11 18:04:32.101778', 1000000000000, '2026-06-12 09:26:41.650130');
INSERT INTO `sc_purchase_order` VALUES (815364132218117, 'PO202606120001', '9c8caf6ec0f74e0490ab74f47823736b', 812966994969861, 1, '2026-06-12 09:45:10.862102', '2026-06-19 00:00:00.000000', 4, NULL, '', '2026-06-12 09:46:46.176553', 0, 1000000000000, '2026-06-12 09:45:10.932139', 1000000000000, '2026-06-12 09:46:46.172455');
INSERT INTO `sc_purchase_order` VALUES (815382605874437, 'PO202606120002', '05a7645b5dc2444d917222857834f229', 812967055521029, 2, '2026-06-12 11:00:21.032790', NULL, 4, 2.0000, '', '2026-06-12 11:20:04.108295', 0, 1000000000000, '2026-06-12 11:00:21.139148', 1000000000000, '2026-06-12 11:20:04.094912');
INSERT INTO `sc_purchase_order` VALUES (815387819762949, 'PO202606120003', '4cade8d3fb0a4a649b1f66249b0dba95', 812967095637253, 2, '2026-06-12 11:21:33.954961', '2026-06-10 00:00:00.000000', 4, 5.0000, '', '2026-06-12 11:21:58.931808', 0, 1000000000000, '2026-06-12 11:21:33.959966', 1000000000000, '2026-06-12 11:21:58.929219');
INSERT INTO `sc_purchase_order` VALUES (816790662735109, 'PO202606160001', '9b673950ca2b486fae72c0d280d0155e', 812967095637253, 1, '2026-06-16 10:29:44.914377', '2026-06-17 00:00:00.000000', 2, 185.0000, '', '2026-06-16 10:30:19.069849', 0, 1000000000000, '2026-06-16 10:29:44.969966', 1000000000000, '2026-06-16 10:30:19.058665');

-- ----------------------------
-- Table structure for sc_purchase_order_line
-- ----------------------------
DROP TABLE IF EXISTS `sc_purchase_order_line`;
CREATE TABLE `sc_purchase_order_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `purchaseorderid` bigint(20) NOT NULL COMMENT '采购单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `linetype` int(11) NOT NULL DEFAULT 1 COMMENT '行类型（PurchaseOrderLineType）',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id（→ md_material）',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '产品 Id（→ pd_product）',
  `qty` decimal(18, 4) NOT NULL COMMENT '订购数量',
  `receivedqty` decimal(18, 4) NOT NULL COMMENT '累计已入库数量',
  `uomid` bigint(20) NOT NULL COMMENT '单位 Id（→ md_unit）',
  `unitprice` decimal(18, 4) NULL DEFAULT NULL COMMENT '单价',
  `idempotencykey` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT '行级幂等键',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `rowversion` timestamp(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6) COMMENT '并发令牌',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_order_line_po_lineno`(`purchaseorderid`, `lineno`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_order_line_po_idempotencykey`(`purchaseorderid`, `idempotencykey`) USING BTREE,
  INDEX `ix_sc_purchase_order_line_purchaseorderid`(`purchaseorderid`) USING BTREE,
  INDEX `ix_sc_purchase_order_line_po_linetype_material`(`purchaseorderid`, `linetype`, `materialid`) USING BTREE,
  INDEX `ix_sc_purchase_order_line_po_linetype_product`(`purchaseorderid`, `linetype`, `productid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '采购订单行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_purchase_order_line
-- ----------------------------
INSERT INTO `sc_purchase_order_line` VALUES (815132796986629, 815132796982533, 1, 1, 812970146309381, NULL, 50.0000, 1.0000, 812966865941765, 40.0000, '701cea0775984baea6b84f213f96313c', '', '2026-06-12 09:26:39.659739', 0, 1000000000000, '2026-06-11 18:03:52.667222', 1000000000000, '2026-06-12 09:26:39.652523');
INSERT INTO `sc_purchase_order_line` VALUES (815132959053062, 815132959053061, 1, 1, 812970016888069, NULL, 22.0000, 1.0000, 812966865941765, NULL, '5a2b1da7a7dc40d793e5711b9e9cac40', '', '2026-06-12 09:26:41.653620', 0, 1000000000000, '2026-06-11 18:04:32.101780', 1000000000000, '2026-06-12 09:26:41.650130');
INSERT INTO `sc_purchase_order_line` VALUES (815364132218118, 815364132218117, 1, 1, 813978222306565, NULL, 1.0000, 1.0000, 812966865941765, NULL, 'ac97d963f8ff43aa8619b27e044b4d0b', '', '2026-06-12 09:46:46.176820', 0, 1000000000000, '2026-06-12 09:45:10.932266', 1000000000000, '2026-06-12 09:46:46.172472');
INSERT INTO `sc_purchase_order_line` VALUES (815382605878533, 815382605874437, 1, 2, NULL, 812970568922373, 1.0000, 1.0000, 812966865941765, 2.0000, '499abc0edb2f4bc48fc284a3874a9975', '', '2026-06-12 11:20:04.109343', 0, 1000000000000, '2026-06-12 11:00:21.139201', 1000000000000, '2026-06-12 11:20:04.094969');
INSERT INTO `sc_purchase_order_line` VALUES (815387819767045, 815387819762949, 1, 2, NULL, 812970658505989, 1.0000, 1.0000, 812966865941765, 5.0000, '375a5644c81446d199df705789208672', '', '2026-06-12 11:21:58.932059', 0, 1000000000000, '2026-06-12 11:21:33.960053', 1000000000000, '2026-06-12 11:21:58.929219');
INSERT INTO `sc_purchase_order_line` VALUES (816790662739205, 816790662735109, 1, 1, 813978222306565, NULL, 1.0000, 0.0000, 812966865941765, 185.0000, 'e3a3516d2ce34a87a4f445cee64f875a', '', '2026-06-16 10:29:44.986123', 0, 1000000000000, '2026-06-16 10:29:44.970037', 1000000000000, '2026-06-16 10:29:44.970610');

-- ----------------------------
-- Table structure for sc_purchase_return
-- ----------------------------
DROP TABLE IF EXISTS `sc_purchase_return`;
CREATE TABLE `sc_purchase_return`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `returnno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '退货单号',
  `purchaseorderid` bigint(20) NOT NULL COMMENT '采购单 Id',
  `supplierid` bigint(20) NOT NULL COMMENT '供应商 Id',
  `warehouseid` bigint(20) NOT NULL COMMENT '退货仓库',
  `status` int(11) NOT NULL COMMENT '1=Draft 2=Posted',
  `returndate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_return_returnno`(`returnno`) USING BTREE,
  INDEX `ix_sc_purchase_return_purchaseorderid`(`purchaseorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '采购退货单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_purchase_return
-- ----------------------------

-- ----------------------------
-- Table structure for sc_purchase_return_line
-- ----------------------------
DROP TABLE IF EXISTS `sc_purchase_return_line`;
CREATE TABLE `sc_purchase_return_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `purchasereturnid` bigint(20) NOT NULL COMMENT '退货单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `purchaseorderlineid` bigint(20) NOT NULL COMMENT '采购行 Id',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '成品 Id',
  `qty` decimal(18, 4) NOT NULL COMMENT '退货数量',
  `uomid` bigint(20) NOT NULL COMMENT '单位',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_return_line_return_lineno`(`purchasereturnid`, `lineno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '采购退货行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_purchase_return_line
-- ----------------------------

-- ----------------------------
-- Table structure for sc_purchase_return_serial
-- ----------------------------
DROP TABLE IF EXISTS `sc_purchase_return_serial`;
CREATE TABLE `sc_purchase_return_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `purchasereturnid` bigint(20) NOT NULL COMMENT '退货单 Id',
  `purchasereturnlineid` bigint(20) NOT NULL COMMENT '退货行 Id',
  `materialid` bigint(20) NOT NULL COMMENT '物料 Id',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '序列号',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_purchase_return_serial_mat_sn`(`materialid`, `serialno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '采购退货序列号' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_purchase_return_serial
-- ----------------------------

-- ----------------------------
-- Table structure for sc_stock_inbound
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_inbound`;
CREATE TABLE `sc_stock_inbound`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `inboundno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '入库单号',
  `inboundtype` int(11) NOT NULL COMMENT '入库类型（StockInboundType）',
  `status` int(11) NOT NULL COMMENT '状态（StockInboundStatus）',
  `warehouseid` bigint(20) NOT NULL COMMENT '入库仓库（→ md_warehouse）',
  `supplierid` bigint(20) NULL DEFAULT NULL COMMENT '供应商 Id（采购入库）',
  `purchaseorderid` bigint(20) NULL DEFAULT NULL COMMENT '采购订单 Id（采购入库时必填，应用层校验）',
  `workorderid` bigint(20) NULL DEFAULT NULL COMMENT '生产工单 Id（生产入库）',
  `inbounddate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '软删除',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_stock_inbound_inboundno`(`inboundno`) USING BTREE,
  INDEX `ix_sc_stock_inbound_type_status`(`inboundtype`, `status`) USING BTREE,
  INDEX `ix_sc_stock_inbound_warehouseid`(`warehouseid`) USING BTREE,
  INDEX `ix_sc_stock_inbound_purchaseorderid`(`purchaseorderid`) USING BTREE,
  INDEX `ix_sc_stock_inbound_workorderid`(`workorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '入库单（采购入库 / 生产入库）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_inbound
-- ----------------------------
INSERT INTO `sc_stock_inbound` VALUES (815356709860613, 'IN202606120001', 1, 2, 812984941798661, 812967055521029, 815132959053061, NULL, '2026-06-12 09:14:58.763349', '2026-06-12 09:26:41.647308', '', 0, 1000000000000, '2026-06-12 09:14:58.810598', 1000000000000, '2026-06-12 09:26:41.650128');
INSERT INTO `sc_stock_inbound` VALUES (815356903118085, 'IN202606120002', 1, 2, 812984941798661, 812967095637253, 815132796982533, NULL, '2026-06-12 09:15:45.945493', '2026-06-12 09:26:39.613823', '', 0, 1000000000000, '2026-06-12 09:15:45.945980', 1000000000000, '2026-06-12 09:26:39.652518');
INSERT INTO `sc_stock_inbound` VALUES (815364507628805, 'IN202606120003', 1, 2, 812984941798661, 812966994969861, 815364132218117, NULL, '2026-06-12 09:46:42.515878', '2026-06-12 09:46:46.141106', '', 0, 1000000000000, '2026-06-12 09:46:42.558036', 1000000000000, '2026-06-12 09:46:46.172452');
INSERT INTO `sc_stock_inbound` VALUES (815370650952965, 'IN202606120004', 2, 2, 812984994546949, NULL, NULL, 815359717143813, '2026-06-12 10:11:42.349900', '2026-06-12 10:11:42.500730', '', 0, 1000000000000, '2026-06-12 10:11:42.410451', 1000000000000, '2026-06-12 10:11:42.531040');
INSERT INTO `sc_stock_inbound` VALUES (815387440649477, 'IN202606120005', 1, 2, 812984994546949, 812967055521029, 815382605874437, NULL, '2026-06-12 11:20:01.397625', '2026-06-12 11:20:04.062615', '', 0, 1000000000000, '2026-06-12 11:20:01.491789', 1000000000000, '2026-06-12 11:20:04.094839');
INSERT INTO `sc_stock_inbound` VALUES (815387873981701, 'IN202606120006', 1, 2, 812984994546949, 812967095637253, 815387819762949, NULL, '2026-06-12 11:21:47.191677', '2026-06-12 11:21:58.925869', '', 0, 1000000000000, '2026-06-12 11:21:47.192091', 1000000000000, '2026-06-12 11:21:58.929217');

-- ----------------------------
-- Table structure for sc_stock_inbound_line
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_inbound_line`;
CREATE TABLE `sc_stock_inbound_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `stockinboundid` bigint(20) NOT NULL COMMENT '入库单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `linetype` int(11) NOT NULL DEFAULT 1 COMMENT '1=物料 2=成品',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '产品 Id',
  `qty` decimal(18, 4) NOT NULL COMMENT '入库数量',
  `uomid` bigint(20) NOT NULL COMMENT '单位 Id',
  `sourcepurchaseorderlineid` bigint(20) NULL DEFAULT NULL COMMENT '来源采购订单行 Id',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_sc_stock_inbound_line_stockinboundid`(`stockinboundid`) USING BTREE,
  INDEX `ix_sc_stock_inbound_line_materialid`(`materialid`) USING BTREE,
  INDEX `ix_sc_stock_inbound_line_productid`(`productid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '入库单行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_inbound_line
-- ----------------------------
INSERT INTO `sc_stock_inbound_line` VALUES (815356709872901, 815356709860613, 1, 1, 812970016888069, NULL, 1.0000, 812966865941765, 815132959053062, '', 1000000000000, '2026-06-12 09:14:58.810673', 1000000000000, '2026-06-12 09:14:58.811179');
INSERT INTO `sc_stock_inbound_line` VALUES (815356903118086, 815356903118085, 1, 1, 812970146309381, NULL, 1.0000, 812966865941765, 815132796986629, '', 1000000000000, '2026-06-12 09:15:45.945985', 1000000000000, '2026-06-12 09:15:45.946027');
INSERT INTO `sc_stock_inbound_line` VALUES (815364507636997, 815364507628805, 1, 1, 813978222306565, NULL, 1.0000, 812966865941765, 815364132218118, '', 1000000000000, '2026-06-12 09:46:42.558043', 1000000000000, '2026-06-12 09:46:42.558461');
INSERT INTO `sc_stock_inbound_line` VALUES (815370650952966, 815370650952965, 1, 2, NULL, 812970988631301, 1.0000, 812966865941765, NULL, '', 1000000000000, '2026-06-12 10:11:42.410460', 1000000000000, '2026-06-12 10:11:42.410931');
INSERT INTO `sc_stock_inbound_line` VALUES (815387440657669, 815387440649477, 1, 2, NULL, 812970568922373, 1.0000, 812966865941765, 815382605878533, '', 1000000000000, '2026-06-12 11:20:01.491837', 1000000000000, '2026-06-12 11:20:01.494112');
INSERT INTO `sc_stock_inbound_line` VALUES (815387873981702, 815387873981701, 1, 2, NULL, 812970658505989, 1.0000, 812966865941765, 815387819767045, '', 1000000000000, '2026-06-12 11:21:47.192096', 1000000000000, '2026-06-12 11:21:47.192152');

-- ----------------------------
-- Table structure for sc_stock_inbound_serial
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_inbound_serial`;
CREATE TABLE `sc_stock_inbound_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `stockinboundid` bigint(20) NOT NULL COMMENT '入库单 Id',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id（与 productid 二选一，IsSerialManaged）',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '成品 Id（与 materialid 二选一，可库存成品 SN）',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '序列号',
  `warehouseid` bigint(20) NOT NULL COMMENT '入库仓库',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_stock_inbound_serial_material_serial`(`materialid`, `serialno`) USING BTREE,
  UNIQUE INDEX `uk_sc_stock_inbound_serial_product_serial`(`productid`, `serialno`) USING BTREE,
  INDEX `ix_sc_stock_inbound_serial_stockinboundid`(`stockinboundid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '入库序列号（一物一码）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_inbound_serial
-- ----------------------------
INSERT INTO `sc_stock_inbound_serial` VALUES (815356709881093, 815356709860613, 812970016888069, NULL, 'N001-001', 812984941798661, '', 1000000000000, '2026-06-12 09:14:58.839615', 1000000000000, '2026-06-12 09:14:58.839894');
INSERT INTO `sc_stock_inbound_serial` VALUES (815356903118087, 815356903118085, 812970146309381, NULL, 'N002-001', 812984941798661, '', 1000000000000, '2026-06-12 09:15:45.956951', 1000000000000, '2026-06-12 09:15:45.957048');

-- ----------------------------
-- Table structure for sc_stock_outbound
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_outbound`;
CREATE TABLE `sc_stock_outbound`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `outboundno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '出库单号',
  `outboundtype` int(11) NOT NULL COMMENT '1=Sales',
  `status` int(11) NOT NULL COMMENT '1=Draft 2=Posted 3=Voided',
  `warehouseid` bigint(20) NOT NULL COMMENT '仓库 Id',
  `salesorderid` bigint(20) NULL DEFAULT NULL COMMENT '销售单 Id（→ sal_sales_order）',
  `customerid` bigint(20) NULL DEFAULT NULL COMMENT '客户 Id（→ md_customer）',
  `salesorderno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '销售单号快照',
  `channeltype` int(11) NOT NULL DEFAULT 1 COMMENT '渠道类型快照',
  `channelsource` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '渠道来源快照',
  `externalorderno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '外部单号快照',
  `deliverymode` int(11) NOT NULL DEFAULT 1 COMMENT '1=快递 2=非快递',
  `consigneename` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货人快照',
  `consigneemobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货手机快照',
  `consigneeregioncode` varchar(12) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '省市区快照',
  `consigneeaddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '收货地址快照',
  `outbounddate` datetime(6) NOT NULL COMMENT '业务日期',
  `postedtime` datetime(6) NULL DEFAULT NULL COMMENT '过账时间',
  `remark` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_stock_outbound_outboundno`(`outboundno`) USING BTREE,
  INDEX `ix_sc_stock_outbound_salesorderid`(`salesorderid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '出库单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_outbound
-- ----------------------------
INSERT INTO `sc_stock_outbound` VALUES (815376697984261, 'OUT202606120001', 1, 3, 812984994546949, 815376187057413, NULL, 'SO202606120001', 2, '', 'PDD-20260403123', 1, 'Snow', '18820168598', '', '广东省深圳市', '2026-06-12 10:36:18.676407', NULL, '', 0, 1000000000000, '2026-06-12 10:36:18.742251', 1000000000000, '2026-06-12 10:36:29.111009');
INSERT INTO `sc_stock_outbound` VALUES (815380417025285, 'OUT202606120002', 1, 2, 812984994546949, 815376187057413, NULL, 'SO202606120001', 2, '', 'PDD-20260403123', 1, 'Snow', '18820168598', '', '广东省深圳市', '2026-06-12 10:51:26.645336', '2026-06-12 11:55:31.261816', '', 0, 1000000000000, '2026-06-12 10:51:26.739003', 1000000000000, '2026-06-12 11:55:31.352903');

-- ----------------------------
-- Table structure for sc_stock_outbound_line
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_outbound_line`;
CREATE TABLE `sc_stock_outbound_line`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `stockoutboundid` bigint(20) NOT NULL COMMENT '出库单 Id',
  `lineno` int(11) NOT NULL COMMENT '行号',
  `salesorderlineid` bigint(20) NULL DEFAULT NULL COMMENT '销售行 Id（→ sal_sales_order_line）',
  `salesorderkitid` bigint(20) NULL DEFAULT NULL COMMENT '销售套装行 Id（→ sal_sales_order_kit）',
  `saleskitbomcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '销售套装编码快照',
  `saleskitbomname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '销售套装名称快照',
  `productid` bigint(20) NOT NULL COMMENT '成品 Id（→ pd_product）',
  `productcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '产品编码快照',
  `productname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '产品名称快照',
  `qty` decimal(18, 4) NOT NULL COMMENT '出库数量',
  `kitqty` decimal(18, 4) NOT NULL COMMENT '套装数量快照',
  `uomid` bigint(20) NOT NULL COMMENT '单位 Id（→ md_unit）',
  `uomsymbol` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '单位符号快照',
  `isserialmanaged` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否序列号管理快照',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_sc_stock_outbound_line_outboundid`(`stockoutboundid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '出库单行' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_outbound_line
-- ----------------------------
INSERT INTO `sc_stock_outbound_line` VALUES (815376697988357, 815376697984261, 1, 815376187086085, 815376187081989, 'Bom-1001', '四诊仪', 812970988631301, 'p004', '四诊仪', 1.0000, 1.0000, 812966865941765, 'pcs', 1, '', 0, 1000000000000, '2026-06-12 10:36:18.742262', 1000000000000, '2026-06-12 10:36:18.743044');
INSERT INTO `sc_stock_outbound_line` VALUES (815376697996550, 815376697984261, 2, 815376187102469, 815376187081989, 'Bom-1001', '四诊仪', 812970658505989, 'P003', '充电器', 1.0000, 1.0000, 812966865941765, 'pcs', 0, '', 0, 1000000000000, '2026-06-12 10:36:18.742266', 1000000000000, '2026-06-12 10:36:18.743046');
INSERT INTO `sc_stock_outbound_line` VALUES (815376697996551, 815376697984261, 3, 815376187102470, 815376187081989, 'Bom-1001', '四诊仪', 812970568922373, 'P002', '手持摄像头', 1.0000, 1.0000, 812966865941765, 'pcs', 0, '', 0, 1000000000000, '2026-06-12 10:36:18.742268', 1000000000000, '2026-06-12 10:36:18.743047');
INSERT INTO `sc_stock_outbound_line` VALUES (815380417029381, 815380417025285, 1, 815376187086085, 815376187081989, 'Bom-1001', '四诊仪', 812970988631301, 'p004', '四诊仪', 1.0000, 1.0000, 812966865941765, 'pcs', 1, '', 0, 1000000000000, '2026-06-12 10:51:26.739131', 1000000000000, '2026-06-12 10:51:26.742710');
INSERT INTO `sc_stock_outbound_line` VALUES (815380417033478, 815380417025285, 2, 815376187102469, 815376187081989, 'Bom-1001', '四诊仪', 812970658505989, 'P003', '充电器', 1.0000, 1.0000, 812966865941765, 'pcs', 0, '', 0, 1000000000000, '2026-06-12 10:51:26.739145', 1000000000000, '2026-06-12 10:51:26.742717');
INSERT INTO `sc_stock_outbound_line` VALUES (815380417033479, 815380417025285, 3, 815376187102470, 815376187081989, 'Bom-1001', '四诊仪', 812970568922373, 'P002', '手持摄像头', 1.0000, 1.0000, 812966865941765, 'pcs', 0, '', 0, 1000000000000, '2026-06-12 10:51:26.739146', 1000000000000, '2026-06-12 10:51:26.742717');

-- ----------------------------
-- Table structure for sc_stock_outbound_serial
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_outbound_serial`;
CREATE TABLE `sc_stock_outbound_serial`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `stockoutboundid` bigint(20) NOT NULL COMMENT '出库单 Id',
  `stockoutboundlineid` bigint(20) NOT NULL COMMENT '出库行 Id',
  `productid` bigint(20) NOT NULL COMMENT '成品 Id',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT '产品 SN',
  `inventoryserialid` bigint(20) NULL DEFAULT NULL COMMENT '→ sc_inventory_serial',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_sc_stock_outbound_serial_prod_sn`(`productid`, `serialno`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '出库产品 SN' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_outbound_serial
-- ----------------------------
INSERT INTO `sc_stock_outbound_serial` VALUES (815380417033477, 815380417025285, 815380417029381, 812970988631301, 'PU202606120001', 815370651948293, 1000000000000, '2026-06-12 10:51:26.739235');

-- ----------------------------
-- Table structure for sc_stock_transaction
-- ----------------------------
DROP TABLE IF EXISTS `sc_stock_transaction`;
CREATE TABLE `sc_stock_transaction`  (
  `id` bigint(20) NOT NULL COMMENT '主键',
  `transactionno` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT '流水号（可选）',
  `warehouseid` bigint(20) NOT NULL COMMENT '仓库 Id',
  `materialid` bigint(20) NULL DEFAULT NULL COMMENT '物料 Id',
  `productid` bigint(20) NULL DEFAULT NULL COMMENT '产品 Id',
  `transactiontype` int(11) NOT NULL COMMENT '方向（StockTransactionType）',
  `biztype` int(11) NOT NULL COMMENT '业务类型（StockBizType 1-6）',
  `bizdocid` bigint(20) NOT NULL COMMENT '来源单据 Id',
  `bizdoclineid` bigint(20) NULL DEFAULT NULL COMMENT '来源单据行 Id',
  `qty` decimal(18, 4) NOT NULL COMMENT '变动数量',
  `serialno` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT '序列号',
  `beforeqty` decimal(18, 4) NULL DEFAULT NULL COMMENT '变动前数量快照',
  `afterqty` decimal(18, 4) NULL DEFAULT NULL COMMENT '变动后数量快照',
  `transactiontime` datetime(6) NOT NULL COMMENT '业务时间',
  `remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '' COMMENT '备注',
  `createby` bigint(20) NOT NULL COMMENT 'Creator',
  `createtime` datetime(6) NOT NULL COMMENT 'Creation time / registration time',
  `modifyby` bigint(20) NOT NULL COMMENT 'Last modifier',
  `modifytime` datetime(6) NOT NULL COMMENT 'Last modification time',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `ix_sc_stock_transaction_material_wh_time`(`materialid`, `warehouseid`, `transactiontime`) USING BTREE,
  INDEX `ix_sc_stock_transaction_productid`(`productid`) USING BTREE,
  INDEX `ix_sc_stock_transaction_biz`(`biztype`, `bizdocid`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = '库存流水' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sc_stock_transaction
-- ----------------------------
INSERT INTO `sc_stock_transaction` VALUES (815359580759301, 'IN202606120002-0001', 812984941798661, 812970146309381, NULL, 1, 1, 815356903118085, 815356903118086, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 09:26:39.666531', '', 1000000000000, '2026-06-12 09:26:39.693645', 1000000000000, '2026-06-12 09:26:39.693964');
INSERT INTO `sc_stock_transaction` VALUES (815359588910341, 'IN202606120001-0001', 812984941798661, 812970016888069, NULL, 1, 1, 815356709860613, 815356709872901, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 09:26:41.656206', '', 1000000000000, '2026-06-12 09:26:41.656364', 1000000000000, '2026-06-12 09:26:41.656393');
INSERT INTO `sc_stock_transaction` VALUES (815364522644741, 'IN202606120003-0001', 812984941798661, 813978222306565, NULL, 1, 1, 815364507628805, 815364507636997, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 09:46:46.182321', '', 1000000000000, '2026-06-12 09:46:46.208831', 1000000000000, '2026-06-12 09:46:46.209136');
INSERT INTO `sc_stock_transaction` VALUES (815364669924613, 'WI20260612093721-0001', 812984941798661, 812970146309381, NULL, 2, 3, 815362208425221, 815362208433413, 1.0000, NULL, 1.0000, 0.0000, '2026-06-12 09:47:22.138071', '', 1000000000000, '2026-06-12 09:47:22.138191', 1000000000000, '2026-06-12 09:47:22.138233');
INSERT INTO `sc_stock_transaction` VALUES (815364669949189, 'WI20260612093721-0002', 812984941798661, 812970016888069, NULL, 2, 3, 815362208425221, 815362208433414, 1.0000, NULL, 1.0000, 0.0000, '2026-06-12 09:47:22.144925', '', 1000000000000, '2026-06-12 09:47:22.145004', 1000000000000, '2026-06-12 09:47:22.145024');
INSERT INTO `sc_stock_transaction` VALUES (815364669981957, 'WI20260612093721-0003', 812984941798661, 813978222306565, NULL, 2, 3, 815362208425221, 815362208433415, 1.0000, NULL, 1.0000, 0.0000, '2026-06-12 09:47:22.152936', '', 1000000000000, '2026-06-12 09:47:22.153057', 1000000000000, '2026-06-12 09:47:22.153084');
INSERT INTO `sc_stock_transaction` VALUES (815370651718917, 'IN202606120004-0001', 812984994546949, NULL, 812970988631301, 1, 2, 815370650952965, 815370650952966, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 10:11:42.539219', '', 1000000000000, '2026-06-12 10:11:42.569632', 1000000000000, '2026-06-12 10:11:42.570334');
INSERT INTO `sc_stock_transaction` VALUES (815387451798789, 'IN202606120005-0001', 812984994546949, NULL, 812970568922373, 1, 1, 815387440649477, 815387440657669, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 11:20:04.120926', '', 1000000000000, '2026-06-12 11:20:04.150546', 1000000000000, '2026-06-12 11:20:04.150925');
INSERT INTO `sc_stock_transaction` VALUES (815387922085125, 'IN202606120006-0001', 812984994546949, NULL, 812970658505989, 1, 1, 815387873981701, 815387873981702, 1.0000, NULL, 0.0000, 1.0000, '2026-06-12 11:21:58.935639', '', 1000000000000, '2026-06-12 11:21:58.935854', 1000000000000, '2026-06-12 11:21:58.935893');
INSERT INTO `sc_stock_transaction` VALUES (815396165223685, 'OUT202606120002-0001', 812984994546949, NULL, 812970988631301, 2, 6, 815380417025285, 815380417029381, 1.0000, NULL, 3.0000, 2.0000, '2026-06-12 11:55:31.421068', '', 1000000000000, '2026-06-12 11:55:31.459019', 1000000000000, '2026-06-12 11:55:31.459883');
INSERT INTO `sc_stock_transaction` VALUES (815396165494021, 'OUT202606120002-0002', 812984994546949, NULL, 812970658505989, 2, 6, 815380417025285, 815380417033478, 1.0000, NULL, 3.0000, 2.0000, '2026-06-12 11:55:31.486826', '', 1000000000000, '2026-06-12 11:55:31.487252', 1000000000000, '2026-06-12 11:55:31.487315');
INSERT INTO `sc_stock_transaction` VALUES (815396165534981, 'OUT202606120002-0003', 812984994546949, NULL, 812970568922373, 2, 6, 815380417025285, 815380417033479, 1.0000, NULL, 3.0000, 2.0000, '2026-06-12 11:55:31.496072', '', 1000000000000, '2026-06-12 11:55:31.496476', 1000000000000, '2026-06-12 11:55:31.496550');

-- ----------------------------
-- Table structure for sys_config
-- ----------------------------
DROP TABLE IF EXISTS `sys_config`;
CREATE TABLE `sys_config`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `key` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Parameter key',
  `name` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Parameter name',
  `value` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Parameter value',
  `remark` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Remark',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'System parameter' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_config
-- ----------------------------
INSERT INTO `sys_config` VALUES (654337157616325, 653335112912901, '2025-03-14 09:24:44.641988', 653335112912901, '2025-03-14 09:24:44.642019', 'weixin-key', '微信接口Key', '343sfsdfas', '微信接口配置');

-- ----------------------------
-- Table structure for sys_dictionary
-- ----------------------------
DROP TABLE IF EXISTS `sys_dictionary`;
CREATE TABLE `sys_dictionary`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `remark` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `status` tinyint(1) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Dictionary' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_dictionary
-- ----------------------------
INSERT INTO `sys_dictionary` VALUES (654231800692741, 653335112912901, '2025-03-14 02:16:02.842381', 653335112912901, '2025-03-14 02:16:02.847194', 'notice_type', '通知类型', '', 1);
INSERT INTO `sys_dictionary` VALUES (654240219889733, 653335112912901, '2025-03-14 02:50:18.256197', 653335112912901, '2025-03-14 02:50:50.768281', 'notice_level', '通知级别', '', 1);
INSERT INTO `sys_dictionary` VALUES (657672185329605, 653335112912901, '2025-03-23 19:35:00.432169', 653335112912901, '2025-03-23 19:37:07.391462', 'exchange_behavior', '客户金额变动类型', '', 1);
INSERT INTO `sys_dictionary` VALUES (657672310503365, 653335112912901, '2025-03-23 19:35:30.952618', 653335112912901, '2025-03-23 19:37:20.731602', 'exchage_status', '客户金额变动状态', '', 1);

-- ----------------------------
-- Table structure for sys_dictionary_data
-- ----------------------------
DROP TABLE IF EXISTS `sys_dictionary_data`;
CREATE TABLE `sys_dictionary_data`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `dictcode` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `label` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `value` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `tagtype` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `status` tinyint(1) NOT NULL,
  `ordinal` int(11) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Dictionary data' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_dictionary_data
-- ----------------------------
INSERT INTO `sys_dictionary_data` VALUES (654239258492997, 653335112912901, '2025-03-14 02:46:23.753258', 653335112912901, '2025-03-14 02:46:23.764096', 'notice_type', '系统升级', '1', 'success', 1, 1);
INSERT INTO `sys_dictionary_data` VALUES (654239345217605, 653335112912901, '2025-03-14 02:46:44.662244', 653335112912901, '2025-03-14 02:46:44.662315', 'notice_type', '系统维护', '2', 'warning', 1, 2);
INSERT INTO `sys_dictionary_data` VALUES (654239670661189, 653335112912901, '2025-03-14 02:48:04.130043', 653335112912901, '2025-03-14 02:48:17.928995', 'notice_type', '安全警告', '3', 'info', 1, 3);
INSERT INTO `sys_dictionary_data` VALUES (654239799701573, 653335112912901, '2025-03-14 02:48:35.619266', 653335112912901, '2025-03-14 02:48:35.619300', 'notice_type', '假期通知', '4', 'primary', 1, 4);
INSERT INTO `sys_dictionary_data` VALUES (654239873306693, 653335112912901, '2025-03-14 02:48:53.589871', 653335112912901, '2025-03-14 02:48:53.589908', 'notice_type', '公司新闻', '5', 'danger', 1, 5);
INSERT INTO `sys_dictionary_data` VALUES (654240025727045, 653335112912901, '2025-03-14 02:49:30.801847', 653335112912901, '2025-03-14 02:49:47.775236', 'notice_type', '其他', '7', 'info', 1, 99);
INSERT INTO `sys_dictionary_data` VALUES (654241282986053, 653335112912901, '2025-03-14 02:54:37.749547', 653335112912901, '2025-03-14 02:54:37.749570', 'notice_level', '高', 'H', 'danger', 1, 1);
INSERT INTO `sys_dictionary_data` VALUES (654241329270853, 653335112912901, '2025-03-14 02:54:49.049727', 653335112912901, '2025-03-14 02:55:31.410027', 'notice_level', '中', 'M', 'primary', 1, 2);
INSERT INTO `sys_dictionary_data` VALUES (654241459761221, 653335112912901, '2025-03-14 02:55:20.908143', 653335112912901, '2025-03-14 02:55:40.136094', 'notice_level', '低', 'L', 'info', 1, 3);
INSERT INTO `sys_dictionary_data` VALUES (657672538613701, 653335112912901, '2025-03-23 19:36:26.683774', 653335112912901, '2025-03-25 12:55:08.585748', 'exchange_behavior', '后台充值', '8000', 'success', 1, 0);
INSERT INTO `sys_dictionary_data` VALUES (657672875403205, 653335112912901, '2025-03-23 19:37:48.899555', 653335112912901, '2025-03-23 19:38:30.251295', 'exchage_status', '处理中', '2000', 'primary', 1, 0);
INSERT INTO `sys_dictionary_data` VALUES (657672927889349, 653335112912901, '2025-03-23 19:38:01.680144', 653335112912901, '2025-03-23 19:38:44.726467', 'exchage_status', '已完成', '2008', 'success', 1, 3);
INSERT INTO `sys_dictionary_data` VALUES (657673015670725, 653335112912901, '2025-03-23 19:38:23.111797', 653335112912901, '2025-03-23 19:38:48.499734', 'exchage_status', '已失败', '2016', 'danger', 1, 6);
INSERT INTO `sys_dictionary_data` VALUES (658281065769541, 653335112912901, '2025-03-25 12:52:32.845266', 653335112912901, '2025-03-25 12:55:21.807517', 'exchange_behavior', '订单交易', '8008', 'primary', 1, 1);

-- ----------------------------
-- Table structure for sys_eventtracker
-- ----------------------------
DROP TABLE IF EXISTS `sys_eventtracker`;
CREATE TABLE `sys_eventtracker`  (
  `id` bigint(20) NOT NULL AUTO_INCREMENT,
  `eventid` bigint(20) NOT NULL,
  `trackername` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `ix_sys_eventtracker_eventid_trackername`(`eventid`, `trackername`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_eventtracker
-- ----------------------------

-- ----------------------------
-- Table structure for sys_menu
-- ----------------------------
DROP TABLE IF EXISTS `sys_menu`;
CREATE TABLE `sys_menu`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `parentid` bigint(20) NOT NULL COMMENT 'Parent menu ID',
  `parentids` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Parent menu ID path',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Name',
  `perm` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Permission code',
  `routename` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Route name',
  `routepath` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Route path',
  `type` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Menu type',
  `component` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Component configuration',
  `visible` tinyint(1) NOT NULL COMMENT 'Visible',
  `redirect` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Redirect route path',
  `icon` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Icon',
  `keepalive` tinyint(1) NOT NULL COMMENT 'Enable page caching',
  `alwaysshow` tinyint(1) NOT NULL COMMENT 'Always show when there is only one child route',
  `params` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Route parameters',
  `ordinal` int(11) NOT NULL COMMENT 'Ordinal',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Menu' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_menu
-- ----------------------------
INSERT INTO `sys_menu` VALUES (653342080185029, 1000000000000, '2025-03-11 13:55:46.028479', 653335112912901, '2026-06-08 11:56:38.188649', 0, '[0]', '系统管理', '', '', '/system', 'CATALOG', 'Layout', 1, '/system/user', 'role', 1, 1, '', 10);
INSERT INTO `sys_menu` VALUES (653342584296133, 1000000000000, '2025-03-11 13:57:49.016162', 653335112912901, '2025-03-14 09:10:34.425720', 653342080185029, '[0][653342080185029]', '菜单管理', '', 'Menu', 'menu', 'MENU', 'system/menu/index', 1, '', 'menu', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (653343418946245, 1000000000000, '2025-03-11 14:01:12.781334', 653335112912901, '2025-03-12 02:18:57.594467', 653342584296133, '[0][653342080185029][653342584296133]', '菜单新增', 'menu-create', '', '', 'BUTTON', '', 1, '', '', 1, 1, '', 1);
INSERT INTO `sys_menu` VALUES (653389651534725, 653335112912901, '2025-03-11 17:09:20.259624', 653335112912901, '2025-03-12 02:18:51.063178', 653342584296133, '[0][653342080185029][653342584296133]', '菜单修改', 'menu-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '111=111', 2);
INSERT INTO `sys_menu` VALUES (653524636169093, 653335112912901, '2025-03-12 02:18:35.485594', 653335112912901, '2025-03-12 02:18:35.490303', 653342584296133, '[0][653342080185029][653342584296133]', '菜单删除', 'menu-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (653525628846981, 653335112912901, '2025-03-12 02:22:37.641550', 653335112912901, '2025-03-12 17:18:54.181204', 653342080185029, '[0][653342080185029]', '角色管理', '', 'Role', 'role', 'MENU', 'system/role/index', 1, '', 'el-icon-Trophy', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (653525880882053, 653335112912901, '2025-03-12 02:23:39.176354', 653335112912901, '2025-03-12 02:23:39.176387', 653525628846981, '[0][653342080185029][653525628846981]', '角色新增', 'role-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (653525982651269, 653335112912901, '2025-03-12 02:24:04.021653', 653335112912901, '2025-03-12 02:24:04.021694', 653525628846981, '[0][653342080185029][653525628846981]', '角色修改', 'role-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (653526164857733, 653335112912901, '2025-03-12 02:24:48.546878', 653335112912901, '2025-03-12 02:24:48.546926', 653525628846981, '[0][653342080185029][653525628846981]', '角色删除', 'role-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (653526703580037, 653335112912901, '2025-03-12 02:27:00.032542', 653335112912901, '2025-03-15 01:31:28.153432', 653525628846981, '[0][653342080185029][653525628846981]', '角色查询', 'role-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (653688386045317, 653335112912901, '2025-03-12 13:24:53.568100', 1000000000000, '2026-07-14 10:48:26.772844', 653342080185029, '[0][653342080185029]', '机构管理', '', 'Dept', 'dept', 'MENU', 'system/dept/index', 0, '', 'el-icon-CoffeeCup', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (653688962147717, 653335112912901, '2025-03-12 13:27:13.929212', 653335112912901, '2025-03-12 13:27:13.929284', 653688386045317, '[0][653342080185029][653688386045317]', '机构新增', 'org-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (653689048724869, 653335112912901, '2025-03-12 13:27:35.065392', 653335112912901, '2025-03-12 13:29:55.810715', 653688386045317, '[0][653342080185029][653688386045317]', '机构修改', 'org-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (653689299236229, 653335112912901, '2025-03-12 13:28:36.228932', 653335112912901, '2025-03-12 13:30:04.669707', 653688386045317, '[0][653342080185029][653688386045317]', '机构删除', 'org-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (653689402680709, 653335112912901, '2025-03-12 13:29:01.481851', 653335112912901, '2025-03-15 01:30:38.237695', 653688386045317, '[0][653342080185029][653688386045317]', '机构查询', 'org-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (653689923114373, 653335112912901, '2025-03-12 13:31:08.537851', 653335112912901, '2025-03-15 01:34:27.281727', 653342584296133, '[0][653342080185029][653342584296133]', '菜单查询', 'menu-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (653745302407109, 653335112912901, '2025-03-12 17:16:29.199235', 653335112912901, '2025-03-12 17:18:47.314183', 653342080185029, '[0][653342080185029]', '用户管理', '', 'User', 'user', 'MENU', 'system/user/index', 1, '', 'el-icon-Avatar', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (653745429395397, 653335112912901, '2025-03-12 17:16:59.877507', 653335112912901, '2025-03-12 17:16:59.877621', 653745302407109, '[0][653342080185029][653745302407109]', '用户新增', 'user-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (653745520240581, 653335112912901, '2025-03-12 17:17:22.056285', 653335112912901, '2025-03-12 17:17:22.056480', 653745302407109, '[0][653342080185029][653745302407109]', '用户修改', 'user-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (653756020922437, 653335112912901, '2025-03-12 18:00:05.906431', 653335112912901, '2025-03-15 01:32:11.120967', 653745302407109, '[0][653342080185029][653745302407109]', '用户查询', 'user-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (653787841784005, 653335112912901, '2025-03-12 20:09:34.640689', 653335112912901, '2025-03-12 20:09:34.644133', 653745302407109, '[0][653342080185029][653745302407109]', '重置密码', 'user-reset-password', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 5);
INSERT INTO `sys_menu` VALUES (653804678302149, 653335112912901, '2025-03-12 21:18:05.045862', 653335112912901, '2025-03-12 21:18:05.050174', 653745302407109, '[0][653342080185029][653745302407109]', '用户删除', 'user-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 6);
INSERT INTO `sys_menu` VALUES (653805800937925, 653335112912901, '2025-03-12 21:22:39.031803', 653335112912901, '2025-03-12 21:22:39.031846', 653745302407109, '[0][653342080185029][653745302407109]', '用户导入', 'user-import', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 7);
INSERT INTO `sys_menu` VALUES (653805917993413, 653335112912901, '2025-03-12 21:23:07.610400', 653335112912901, '2025-03-12 21:23:07.610542', 653745302407109, '[0][653342080185029][653745302407109]', '用户导出', 'user-export', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 8);
INSERT INTO `sys_menu` VALUES (654225897013253, 653335112912901, '2025-03-14 01:52:01.907929', 653335112912901, '2025-03-14 01:53:03.674597', 653342080185029, '[0][653342080185029]', '字典管理', '', 'Dict', 'dict', 'MENU', 'system/dict/index', 1, '', 'el-icon-Discount', 1, 0, '', 5);
INSERT INTO `sys_menu` VALUES (654226073489413, 653335112912901, '2025-03-14 01:52:44.618434', 653335112912901, '2025-03-14 01:52:44.618516', 654225897013253, '[0][654225897013253]', '字典新增', 'dict-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (654226273665029, 653335112912901, '2025-03-14 01:53:33.486091', 653335112912901, '2025-03-14 01:54:08.179769', 654225897013253, '[0][653342080185029][654225897013253]', '字典修改', 'dict-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (654226371764229, 653335112912901, '2025-03-14 01:53:57.431053', 653335112912901, '2025-03-14 01:53:57.431184', 654225897013253, '[0][653342080185029][654225897013253]', '字典删除', 'dict-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (654226547773445, 653335112912901, '2025-03-14 01:54:40.402966', 653335112912901, '2025-03-15 01:34:59.384276', 654225897013253, '[0][653342080185029][654225897013253]', '字典查询', 'dict-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (654227048943621, 653335112912901, '2025-03-14 01:56:42.757506', 653335112912901, '2025-03-14 03:00:46.258079', 653342080185029, '[0][653342080185029]', '字典数据', '', 'DictData', 'dict-data', 'MENU', 'system/dict/data', 0, '', 'el-icon-CollectionTag', 1, 0, '', 6);
INSERT INTO `sys_menu` VALUES (654227246395397, 653335112912901, '2025-03-14 01:57:30.967744', 653335112912901, '2025-03-14 01:57:30.967803', 654227048943621, '[0][653342080185029][654227048943621]', '字典数据新增', 'dictdata-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (654227348602885, 653335112912901, '2025-03-14 01:57:55.923311', 653335112912901, '2025-03-14 01:57:55.923356', 654227048943621, '[0][653342080185029][654227048943621]', '字典数据修改', 'dictdata-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (654227455537157, 653335112912901, '2025-03-14 01:58:22.024924', 653335112912901, '2025-03-14 01:58:22.024962', 654227048943621, '[0][653342080185029][654227048943621]', '字典数据删除', 'dictdata-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (654227565006853, 653335112912901, '2025-03-14 01:58:48.754711', 653335112912901, '2025-03-15 01:35:45.770369', 654227048943621, '[0][653342080185029][654227048943621]', '字典数据查询', 'dictdata-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (654243405697093, 653335112912901, '2025-03-14 03:03:16.107668', 1000000000000, '2026-07-14 10:48:34.720798', 653342080185029, '[0][653342080185029]', '系统配置', '', 'Config', 'config', 'MENU', 'system/config/index', 0, '', 'el-icon-Setting', 1, 0, '', 7);
INSERT INTO `sys_menu` VALUES (654332804104837, 653335112912901, '2025-03-14 09:07:02.281041', 653335112912901, '2025-03-14 09:07:02.289492', 654243405697093, '[0][653342080185029][654243405697093]', '系统配置新增', 'sysconfig-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (654332952756869, 653335112912901, '2025-03-14 09:07:38.205504', 653335112912901, '2025-03-14 09:07:47.036752', 654243405697093, '[0][653342080185029][654243405697093]', '系统配置修改', 'sysconfig-update', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (654333157950085, 653335112912901, '2025-03-14 09:08:28.289495', 653335112912901, '2025-03-14 09:08:28.289582', 654243405697093, '[0][653342080185029][654243405697093]', '系统配置删除', 'sysconfig-delete', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (654333310177925, 653335112912901, '2025-03-14 09:09:05.451614', 653335112912901, '2025-03-15 01:36:15.355682', 654243405697093, '[0][653342080185029][654243405697093]', '系统配置查询', 'sysconfig-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (654442132821701, 653337659433029, '2025-03-14 16:31:53.539063', 1000000000000, '2026-07-14 10:48:45.454335', 0, '[0]', '运维管理', '', '', '/maint', 'CATALOG', 'Layout', 0, '', 'el-icon-Opportunity', 1, 1, '', 11);
INSERT INTO `sys_menu` VALUES (654442722764485, 653337659433029, '2025-03-14 16:34:17.507347', 653335112912901, '2025-03-23 19:31:39.244337', 654442132821701, '[0][654442132821701]', '操作日志', '', 'OperateLog', 'operatelog', 'MENU', 'maint/log/index', 1, '', 'el-icon-Search', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (654455068768133, 653335112912901, '2025-03-14 17:24:32.167647', 653335112912901, '2025-03-15 01:36:42.106666', 654442722764485, '[0][654442132821701][654442722764485]', '操作日志查询', 'operationlog-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (654523403131077, 653335112912901, '2025-03-14 22:02:35.101176', 653335112912901, '2025-03-23 19:31:34.280401', 654442132821701, '[0][654442132821701]', '登录日志', '', 'LoginLog', 'loginlog', 'MENU', 'maint/log/loginlog', 1, '', 'el-icon-ChatLineRound', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (654523795179717, 653335112912901, '2025-03-14 22:04:10.598917', 653335112912901, '2025-03-15 01:37:04.449633', 654523403131077, '[0][654442132821701][654523403131077]', '登录日志查询', 'loginlog-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (654788688007877, 653335112912901, '2025-03-15 16:02:03.031386', 653335112912901, '2025-03-15 16:02:03.039044', 653525628846981, '[0][653342080185029][653525628846981]', '角色权限设置', 'role-setperms', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 5);
INSERT INTO `sys_menu` VALUES (657665676666821, 653335112912901, '2025-03-23 19:08:31.507308', 653335112912901, '2026-06-08 11:57:39.503337', 0, '[0]', '客户管理', '', '', '/cust', 'CATALOG', 'Layout', 1, '/cust/customer', 'el-icon-Basketball', 1, 1, '', 4);
INSERT INTO `sys_menu` VALUES (657666023151557, 653335112912901, '2025-03-23 19:09:55.957689', 653335112912901, '2025-03-23 19:16:31.039329', 657665676666821, '[0][657665676666821]', '客户信息', '', 'Customer', 'customer', 'MENU', 'cust/index', 1, '', 'el-icon-CircleCheck', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (657666337880005, 653335112912901, '2025-03-23 19:11:12.794987', 653335112912901, '2025-03-23 19:11:12.795007', 657666023151557, '[0][657665676666821][657666023151557]', '客户新增', 'customer-create', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (657666452023237, 653335112912901, '2025-03-23 19:11:40.660263', 653335112912901, '2025-03-23 19:11:40.660293', 657666023151557, '[0][657665676666821][657666023151557]', '客户查询', 'customer-search', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (657666599712709, 653335112912901, '2025-03-23 19:12:16.718766', 653335112912901, '2025-03-23 19:12:16.718793', 657666023151557, '[0][657665676666821][657666023151557]', '客户充值', 'customer-recharge', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (657666958747589, 653335112912901, '2025-03-23 19:13:44.372250', 653335112912901, '2025-03-23 19:17:01.672635', 657665676666821, '[0][657665676666821]', '充值记录', '', 'TransactionLog', 'transactionlog', 'MENU', 'cust/transactionlog', 1, '', 'el-icon-Grape', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (657667115956165, 653335112912901, '2025-03-23 19:14:22.752792', 653335112912901, '2025-03-23 19:14:22.752820', 657666958747589, '[0][657665676666821][657666958747589]', '充值查询', 'customer-search-transactionlog', '', '', 'BUTTON', '', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (657668727089093, 653335112912901, '2025-03-23 19:20:56.104578', 653335112912901, '2025-03-23 19:31:28.031597', 654442132821701, '[0][654442132821701]', '客户中心CAP', '', 'CustCapDashboard', 'eventbus-cust-dashboard', 'MENU', 'maint/eventbus/cust-cap-dashboard', 1, '', 'el-icon-Ship', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (657670470342597, 653335112912901, '2025-03-23 19:28:01.718644', 653335112912901, '2025-03-23 19:31:45.945099', 654442132821701, '[0][654442132821701]', 'Loki日志', '', '', 'http://62.234.187.128:9010', 'EXTLINK', '', 1, '', 'el-icon-Cherry', 1, 0, '', 8);
INSERT INTO `sys_menu` VALUES (657670977337285, 653335112912901, '2025-03-23 19:30:05.477607', 653335112912901, '2025-03-23 19:30:05.477628', 654442132821701, '[0][654442132821701]', '容器管理', '', '', 'http://62.234.187.128:9000', 'EXTLINK', '', 1, '', 'el-icon-Compass', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812653792118021, 653335112912901, '2026-06-04 17:56:46.836115', 653335112912901, '2026-06-08 11:57:20.478469', 0, '[0]', '基础资料', '', '', '/masterdata', 'CATALOG', 'Layout', 1, '', 'el-icon-DataBoard', 1, 1, '', 9);
INSERT INTO `sys_menu` VALUES (812654410413317, 653335112912901, '2026-06-04 17:59:17.694203', 653335112912901, '2026-06-04 17:59:29.271663', 812653792118021, '[0][812653792118021]', '物料管理', '', 'material', 'material', 'MENU', 'masterdata/material/index', 1, '', 'el-icon-Suitcase', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812890595538181, 653335112912901, '2026-06-05 10:00:20.074680', 653335112912901, '2026-06-05 10:00:20.074695', 812653792118021, '[0][812653792118021]', '物料分类', '', 'materialCategory', 'materialCategory', 'MENU', 'masterdata/materialCategory/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812890810012933, 653335112912901, '2026-06-05 10:01:12.436406', 653335112912901, '2026-06-05 10:01:12.436418', 812653792118021, '[0][812653792118021]', '计量单位', '', 'unit', 'uni', 'MENU', 'masterdata/unit/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812890927891717, 653335112912901, '2026-06-05 10:01:41.215381', 653335112912901, '2026-06-05 10:01:54.504556', 812653792118021, '[0][812653792118021]', '供应商管理', '', 'supplier', 'supplier', 'MENU', 'masterdata/supplier/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812912411931909, 653335112912901, '2026-06-05 11:29:06.416716', 653335112912901, '2026-06-05 11:29:06.418349', 812653792118021, '[0][812653792118021]', '仓库管理', '', 'warehouse', 'warehouse', 'MENU', 'masterdata/warehouse/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812955682157829, 653335112912901, '2026-06-05 14:25:10.441732', 653335112912901, '2026-06-08 10:43:55.151797', 0, '[0]', '供应链', '', '', '/supplyChain', 'CATALOG', 'Layout', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812956047721733, 653335112912901, '2026-06-05 14:26:39.614588', 653335112912901, '2026-06-05 14:26:39.614638', 812955682157829, '[0][812955682157829]', '采购单', '', 'purchaseOrder', 'purchaseOrder', 'MENU', 'supplychain/purchaseOrder/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812956163073285, 653335112912901, '2026-06-05 14:27:07.774720', 653335112912901, '2026-06-08 11:55:12.501273', 812955682157829, '[0][812955682157829]', '采购入库', '', 'stockInbound', 'stockInbound', 'MENU', 'supplychain/stockInbound/index', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (812956383307013, 653335112912901, '2026-06-05 14:28:01.543290', 653335112912901, '2026-06-08 11:57:29.737217', 0, '[0]', '产品管理', '', 'product', '/product', 'CATALOG', 'Layout', 1, '', '', 1, 0, '', 8);
INSERT INTO `sys_menu` VALUES (812956596425989, 653335112912901, '2026-06-05 14:28:53.572206', 653335112912901, '2026-06-05 14:29:06.294184', 812956383307013, '[0][812956383307013]', 'Bom产品（生产）', '', 'bom', 'bom', 'MENU', 'product/bom/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812956861986053, 653335112912901, '2026-06-05 14:29:58.408467', 653335112912901, '2026-06-05 16:07:31.762505', 812956383307013, '[0][812956383307013]', '销售套装', '', 'bomsale', 'bomsale', 'MENU', 'product/bom/sale', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812957308704005, 653335112912901, '2026-06-05 14:31:47.469091', 653335112912901, '2026-06-05 14:31:47.469103', 812956383307013, '[0][812956383307013]', '产品管理（成品）', '', 'finishedProduct', 'finishedProduct', 'MENU', 'product/finishedProduct/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (812982941320453, 653335112912901, '2026-06-05 16:16:05.523048', 653335112912901, '2026-06-08 11:57:01.581106', 0, '[0]', '生产管理', '', '', '/manufacturing', 'CATALOG', 'Layout', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (812983083382021, 653335112912901, '2026-06-05 16:16:40.117006', 653335112912901, '2026-06-05 16:16:40.117098', 812982941320453, '[0][812982941320453]', '生产单', '', 'workOrder', 'workOrder', 'MENU', 'manufacturing/workOrder/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (813963541873925, 653335112912901, '2026-06-08 10:46:09.871733', 653335112912901, '2026-06-08 11:55:17.635440', 812955682157829, '[0][812955682157829]', '库存查询', '', 'inventoryBalance', 'inventoryBalance', 'MENU', 'supplychain/inventoryBalance/index', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (813963702568197, 653335112912901, '2026-06-08 10:46:49.095472', 653335112912901, '2026-06-08 11:55:05.023515', 812955682157829, '[0][812955682157829]', '序列号查询', '', 'inventorySerial', 'inventorySerial', 'MENU', 'supplychain/inventorySerial/index', 1, '', '', 1, 0, '', 5);
INSERT INTO `sys_menu` VALUES (813963861050629, 653335112912901, '2026-06-08 10:47:27.789182', 653335112912901, '2026-06-08 11:55:26.586552', 812955682157829, '[0][812955682157829]', '采购退货', '', 'purchaseReturn', 'purchaseReturn', 'MENU', 'supplychain/purchaseReturn/index', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (813964328215813, 653335112912901, '2026-06-08 10:49:21.844915', 653335112912901, '2026-06-08 11:55:50.523569', 812955682157829, '[0][812955682157829]', '销售出库', '', 'stockOutbound', 'stockOutbound', 'MENU', 'supplychain/stockOutbound/index', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (813964515616005, 653335112912901, '2026-06-08 10:50:07.594195', 653335112912901, '2026-06-08 11:56:03.442979', 812982941320453, '[0][812982941320453]', '生产退料', '', 'materialReturn', 'materialReturn', 'MENU', 'supplychain/materialReturn/index', 1, '', '', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (813964643558661, 653335112912901, '2026-06-08 10:50:38.831725', 653335112912901, '2026-06-08 11:56:08.326021', 812982941320453, '[0][812982941320453]', '产品测试', '', 'productUnit', 'productUnit', 'MENU', 'manufacturing/productUnit/index', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (813964725294341, 653335112912901, '2026-06-08 10:50:58.785094', 653335112912901, '2026-06-08 11:57:12.710452', 0, '[0]', '销售', '', 'sales', '/sales', 'CATALOG', 'Layout', 1, '', '', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (813964847981829, 653335112912901, '2026-06-08 10:51:28.736820', 653335112912901, '2026-06-08 10:51:28.736832', 813964725294341, '[0][813964725294341]', '销售订单', '', 'order', 'order', 'MENU', 'sales/order/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (814007767123205, 653335112912901, '2026-06-08 13:46:07.153168', 653335112912901, '2026-06-08 13:46:07.155241', 812982941320453, '[0][812982941320453]', '生产领料', '', 'materialIssue', 'materialIssue', 'MENU', 'manufacturing/materialIssue/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (814648632751365, 653335112912901, '2026-06-10 09:13:48.432230', 653335112912901, '2026-06-10 09:29:18.612381', 812653792118021, '[0][812653792118021]', '系统设置', '', 'aiRegionConfig', 'aiRegionConfig', 'MENU', 'masterdata/aiRegionConfig/index', 1, '', '', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (815425963181317, 1000000000000, '2026-06-12 13:56:46.374657', 1000000000000, '2026-06-12 13:57:00.370895', 812982941320453, '[0][812982941320453]', '生产入库', '', 'stockInbound', 'stockInbound', 'MENU', 'manufacturing/stockInbound/index', 1, '', '', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821701, 0, '2026-07-08 16:27:33.613068', 1000000000000, '2026-07-13 16:02:28.372459', 0, '[0]', '客户中心', '', 'CustomerCenter', '/customer', 'CATALOG', 'Layout', 1, 'customer-list', 'user', 0, 1, '', 45);
INSERT INTO `sys_menu` VALUES (920442132821711, 0, '2026-07-08 16:27:33.613942', 0, '2026-07-08 16:27:33.613942', 920442132821701, '[0][920442132821701]', '历史客户', 'customer-search', 'CustomerList', 'customer-list', 'MENU', 'customer/customer/index', 1, '', 'peoples', 1, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821712, 0, '2026-07-08 16:27:33.614643', 0, '2026-07-08 16:27:33.614643', 920442132821711, '[0][920442132821701][920442132821711]', '新增客户', 'customer-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821713, 0, '2026-07-08 16:27:33.614643', 0, '2026-07-08 16:27:33.614643', 920442132821711, '[0][920442132821701][920442132821711]', '修改客户', 'customer-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821714, 0, '2026-07-08 16:27:33.614643', 0, '2026-07-08 16:27:33.614643', 920442132821711, '[0][920442132821701][920442132821711]', '删除客户', 'customer-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821731, 0, '2026-07-08 16:27:33.617488', 1000000000000, '2026-07-13 16:04:29.681732', 920442132821701, '[0][920442132821701]', '推荐类型', 'diagnosis-dimension-search', 'DiagnosisMatchDimension', 'diagnosis-match-dimension', 'MENU', 'customer/diagnosis-match-dimension/index', 1, '', 'connection', 1, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821732, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:07:16.681286', 920442132821731, '[0][920442132821701][920442132821731]', '新增推荐类型', 'diagnosis-dimension-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821733, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:07:25.414361', 920442132821731, '[0][920442132821701][920442132821731]', '修改推荐类型', 'diagnosis-dimension-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821734, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:07:32.539843', 920442132821731, '[0][920442132821701][920442132821731]', '删除推荐类型', 'diagnosis-dimension-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821735, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:07:49.318622', 920442132821731, '[0][920442132821701][920442132821731]', '新增诊断结果', 'diagnosis-dimension-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821736, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:07:57.552648', 920442132821731, '[0][920442132821701][920442132821731]', '修改诊断结果', 'diagnosis-dimension-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5);
INSERT INTO `sys_menu` VALUES (920442132821737, 0, '2026-07-08 16:27:33.618304', 1000000000000, '2026-07-13 16:08:05.494707', 920442132821731, '[0][920442132821701][920442132821731]', '删除诊断结果', 'diagnosis-dimension-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6);
INSERT INTO `sys_menu` VALUES (920442132821741, 0, '2026-07-08 16:27:33.619257', 1000000000000, '2026-07-13 16:02:41.626686', 920442132821701, '[0][920442132821701]', '医疗字典', 'medical-dict-search', 'MedicalDict', 'medical-dict', 'MENU', 'customer/medical-dict/index', 1, '', 'collection', 1, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821742, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:08:21.172487', 920442132821741, '[0][920442132821701][920442132821741]', '新增字典', 'medical-dict-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821743, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:08:29.042652', 920442132821741, '[0][920442132821701][920442132821741]', '修改字典', 'medical-dict-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821744, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:08:36.096480', 920442132821741, '[0][920442132821701][920442132821741]', '删除字典', 'medical-dict-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821745, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:08:46.390764', 920442132821741, '[0][920442132821701][920442132821741]', '新增字典项', 'medical-dict-item-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821746, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:08:53.148270', 920442132821741, '[0][920442132821701][920442132821741]', '修改字典项', 'medical-dict-item-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5);
INSERT INTO `sys_menu` VALUES (920442132821747, 0, '2026-07-08 16:27:33.620018', 1000000000000, '2026-07-13 16:09:01.219228', 920442132821741, '[0][920442132821701][920442132821741]', '删除字典项', 'medical-dict-item-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 6);
INSERT INTO `sys_menu` VALUES (920442132821751, 0, '2026-07-09 17:08:42.030366', 1000000000000, '2026-07-13 16:05:03.961859', 920442132821701, '[0][920442132821701]', '推荐方案', 'regulation-strategy-search', 'RegulationStrategy', 'regulation-strategy', 'MENU', 'customer/regulation-strategy/index', 1, '', 'guide', 1, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821752, 0, '2026-07-09 17:08:42.031090', 1000000000000, '2026-07-13 16:05:52.426402', 920442132821751, '[0][920442132821701][920442132821751]', '新增方案', 'regulation-strategy-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821753, 0, '2026-07-09 17:08:42.031090', 1000000000000, '2026-07-13 16:06:00.385300', 920442132821751, '[0][920442132821701][920442132821751]', '修改方案', 'regulation-strategy-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821754, 0, '2026-07-09 17:08:42.031090', 1000000000000, '2026-07-13 16:06:08.406254', 920442132821751, '[0][920442132821701][920442132821751]', '删除方案', 'regulation-strategy-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821755, 0, '2026-07-09 17:08:42.031090', 1000000000000, '2026-07-13 16:06:17.604215', 920442132821751, '[0][920442132821701][920442132821751]', '发布方案', 'regulation-strategy-publish', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821756, 0, '2026-07-09 17:08:42.031090', 1000000000000, '2026-07-13 16:06:38.107581', 920442132821751, '[0][920442132821701][920442132821751]', '高级规则', 'regulation-strategy-advanced', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 5);
INSERT INTO `sys_menu` VALUES (920442132821761, 0, '2026-07-13 15:02:11.611120', 1000000000000, '2026-07-13 16:03:55.996397', 920442132821701, '[0][920442132821701]', '输出维度', 'regulation-output-channel-search', 'RegulationOutputChannel', 'regulation-output-channel', 'MENU', 'customer/regulation-output-channel/index', 1, '', 'grid', 1, 0, '', 5);
INSERT INTO `sys_menu` VALUES (920442132821762, 0, '2026-07-13 15:02:11.611827', 1000000000000, '2026-07-13 16:09:12.224347', 920442132821761, '[0][920442132821701][920442132821761]', '新增输出维度', 'regulation-output-channel-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821763, 0, '2026-07-13 15:02:11.611827', 1000000000000, '2026-07-13 16:09:18.739720', 920442132821761, '[0][920442132821701][920442132821761]', '修改输出维度', 'regulation-output-channel-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821764, 0, '2026-07-13 15:02:11.611827', 1000000000000, '2026-07-13 16:09:27.528604', 920442132821761, '[0][920442132821701][920442132821761]', '删除输出维度', 'regulation-output-channel-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821771, 0, '2026-07-13 17:30:26.785149', 0, '2026-07-13 17:30:26.785149', 920442132821701, '[0][920442132821701]', '收费包', 'regulation-ent-sku-search', 'RegulationEntitlementSku', 'regulation-entitlement-sku', 'MENU', 'customer/regulation-entitlement-sku/index', 1, '', 'money', 1, 0, '', 6);
INSERT INTO `sys_menu` VALUES (920442132821772, 0, '2026-07-13 17:30:26.786543', 0, '2026-07-13 17:30:26.786543', 920442132821771, '[0][920442132821701][920442132821771]', '新增收费包', 'regulation-ent-sku-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821773, 0, '2026-07-13 17:30:26.786543', 0, '2026-07-13 17:30:26.786543', 920442132821771, '[0][920442132821701][920442132821771]', '修改收费包', 'regulation-ent-sku-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821774, 0, '2026-07-13 17:30:26.786543', 0, '2026-07-13 17:30:26.786543', 920442132821771, '[0][920442132821701][920442132821771]', '删除收费包', 'regulation-ent-sku-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821781, 0, '2026-07-13 17:30:26.787674', 0, '2026-07-13 17:30:26.787674', 920442132821701, '[0][920442132821701]', '权益订单', 'regulation-ent-order-search', 'RegulationEntitlementOrder', 'regulation-entitlement-order', 'MENU', 'customer/regulation-entitlement-order/index', 1, '', 'shopping-cart', 1, 0, '', 7);
INSERT INTO `sys_menu` VALUES (920442132821782, 0, '2026-07-13 17:30:26.788829', 0, '2026-07-13 17:30:26.788829', 920442132821781, '[0][920442132821701][920442132821781]', '手动开单', 'regulation-ent-order-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821783, 0, '2026-07-13 17:30:26.788829', 0, '2026-07-13 17:30:26.788829', 920442132821781, '[0][920442132821701][920442132821781]', '撤销权益', 'regulation-ent-grant-revoke', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821791, 0, '2026-07-14 10:46:30.718646', 0, '2026-07-14 10:46:30.718646', 920442132821701, '[0][920442132821701]', 'LLM 模型', 'llm-profile-search', 'LlmProfile', 'llm-profile', 'MENU', 'customer/llm-profile/index', 1, '', 'cpu', 1, 0, '', 8);
INSERT INTO `sys_menu` VALUES (920442132821792, 0, '2026-07-14 10:46:30.719910', 0, '2026-07-14 10:46:30.719910', 920442132821791, '[0][920442132821701][920442132821791]', '新增模型', 'llm-profile-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821793, 0, '2026-07-14 10:46:30.719910', 0, '2026-07-14 10:46:30.719910', 920442132821791, '[0][920442132821701][920442132821791]', '修改模型', 'llm-profile-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821794, 0, '2026-07-14 10:46:30.719910', 0, '2026-07-14 10:46:30.719910', 920442132821791, '[0][920442132821701][920442132821791]', '删除模型', 'llm-profile-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821795, 0, '2026-07-14 10:46:30.719910', 0, '2026-07-14 10:46:30.719910', 920442132821791, '[0][920442132821701][920442132821791]', '绑定客户', 'llm-profile-bind', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4);
INSERT INTO `sys_menu` VALUES (920442132821801, 0, '2026-07-24 17:16:06.710380', 0, '2026-07-24 17:16:06.710380', 920442132821701, '[0][920442132821701]', 'LLM 提示词', 'llm-prompt-search', 'LlmPrompt', 'llm-prompt', 'MENU', 'customer/llm-prompt/index', 1, '', 'edit', 1, 0, '', 9);
INSERT INTO `sys_menu` VALUES (920442132821802, 0, '2026-07-24 17:16:06.719958', 0, '2026-07-24 17:16:06.719958', 920442132821801, '[0][920442132821701][920442132821801]', '新增提示词', 'llm-prompt-create', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1);
INSERT INTO `sys_menu` VALUES (920442132821803, 0, '2026-07-24 17:16:06.719958', 0, '2026-07-24 17:16:06.719958', 920442132821801, '[0][920442132821701][920442132821801]', '修改提示词', 'llm-prompt-update', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2);
INSERT INTO `sys_menu` VALUES (920442132821804, 0, '2026-07-24 17:16:06.719958', 0, '2026-07-24 17:16:06.719958', 920442132821801, '[0][920442132821701][920442132821801]', '删除提示词', 'llm-prompt-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 3);
INSERT INTO `sys_menu` VALUES (920442132821805, 0, '2026-07-24 17:16:06.719958', 0, '2026-07-24 17:16:06.719958', 920442132821801, '[0][920442132821701][920442132821801]', '绑定客户', 'llm-prompt-bind', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 4);

-- ----------------------------
-- Table structure for sys_organization
-- ----------------------------
DROP TABLE IF EXISTS `sys_organization`;
CREATE TABLE `sys_organization`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `parentid` bigint(20) NOT NULL,
  `parentids` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `code` varchar(16) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `status` tinyint(1) NOT NULL,
  `ordinal` int(11) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Department' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_organization
-- ----------------------------
INSERT INTO `sys_organization` VALUES (653725132137989, 653335112912901, '2025-03-12 15:54:24.703512', 653335112912901, '2025-03-12 15:54:24.709316', 0, '[0]', 'microsoft', '微软中国有限公司', 1, 1);
INSERT INTO `sys_organization` VALUES (653726253618757, 653335112912901, '2025-03-12 15:58:58.512981', 653335112912901, '2025-03-12 15:58:58.517780', 653725132137989, '[0]', 'office', 'office事业部', 1, 1);
INSERT INTO `sys_organization` VALUES (653726372808261, 653335112912901, '2025-03-12 15:59:27.369192', 653335112912901, '2025-03-12 15:59:27.369244', 653725132137989, '[0]', 'database', '数据库事业部', 1, 2);
INSERT INTO `sys_organization` VALUES (653726516561477, 653335112912901, '2025-03-12 16:00:02.464592', 653335112912901, '2025-03-12 16:10:30.737262', 653725132137989, '[0]', 'tools', '开发工具事业部', 1, 3);
INSERT INTO `sys_organization` VALUES (653729175238277, 653335112912901, '2025-03-12 16:10:51.633050', 653335112912901, '2025-03-12 16:10:51.633839', 653726516561477, '[0]', 'vscode', 'vscode', 1, 1);

-- ----------------------------
-- Table structure for sys_role
-- ----------------------------
DROP TABLE IF EXISTS `sys_role`;
CREATE TABLE `sys_role`  (
  `id` bigint(20) NOT NULL,
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `datascope` int(11) NOT NULL,
  `status` tinyint(1) NOT NULL,
  `ordinal` int(11) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Role' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_role
-- ----------------------------
INSERT INTO `sys_role` VALUES (653344679641925, 1000000000000, '2025-03-11 14:06:20.618864', 653335112912901, '2025-03-12 11:45:34.554147', '系统管理员', 'administrator', 0, 1, 1);
INSERT INTO `sys_role` VALUES (653682250118405, 653335112912901, '2025-03-12 12:59:55.116604', 653335112912901, '2025-03-24 23:57:04.926460', '访问者', 'guest', 2, 1, 1);

-- ----------------------------
-- Table structure for sys_role_menu_relation
-- ----------------------------
DROP TABLE IF EXISTS `sys_role_menu_relation`;
CREATE TABLE `sys_role_menu_relation`  (
  `id` bigint(20) NOT NULL,
  `menuid` bigint(20) NOT NULL,
  `roleid` bigint(20) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Menu-role relation' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_role_menu_relation
-- ----------------------------
INSERT INTO `sys_role_menu_relation` VALUES (658096326596997, 653342080185029, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326596998, 653688386045317, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326596999, 653689402680709, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597000, 653525628846981, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597001, 653526703580037, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597002, 653745302407109, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597003, 653756020922437, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597004, 653342584296133, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597005, 653689923114373, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597006, 654225897013253, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597007, 654226547773445, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597008, 654227048943621, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597009, 654227565006853, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597010, 654243405697093, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597011, 654333310177925, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597012, 654442132821701, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597013, 657670977337285, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597014, 657668727089093, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597015, 654523403131077, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597016, 654523795179717, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597017, 654442722764485, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597018, 654455068768133, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597019, 657670470342597, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597020, 657665676666821, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326597021, 657666023151557, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326601093, 657666452023237, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326601094, 657666958747589, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (658096326601095, 657667115956165, 653682250118405);
INSERT INTO `sys_role_menu_relation` VALUES (826704465780805, 812955682157829, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854533, 812956047721733, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854534, 812956163073285, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854535, 813963861050629, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854536, 813964328215813, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854537, 813963541873925, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854538, 813963702568197, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854539, 812982941320453, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854540, 812983083382021, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854541, 814007767123205, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854542, 813964515616005, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854543, 813964643558661, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854544, 815425963181317, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854545, 813964725294341, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854546, 813964847981829, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854547, 657665676666821, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854548, 657666023151557, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854549, 657666337880005, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854550, 657666599712709, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854551, 657666452023237, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854552, 657666958747589, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854553, 657667115956165, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854554, 812956383307013, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854555, 812957308704005, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465854556, 812956596425989, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858629, 812956861986053, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858630, 812653792118021, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858631, 812890595538181, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858632, 814648632751365, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858633, 812654410413317, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858634, 812890927891717, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858635, 812890810012933, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858636, 812912411931909, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858637, 653342080185029, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858638, 653688386045317, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858639, 653688962147717, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858640, 653689048724869, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858641, 653689299236229, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858642, 653689402680709, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858643, 653525628846981, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858644, 653525880882053, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858645, 653525982651269, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858646, 653526164857733, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858647, 653526703580037, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858648, 654788688007877, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858649, 653745302407109, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858650, 653745429395397, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858651, 653745520240581, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858652, 653756020922437, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858653, 653787841784005, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858654, 653804678302149, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858655, 653805800937925, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858656, 653805917993413, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858657, 653342584296133, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858658, 653343418946245, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858659, 653389651534725, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858660, 653524636169093, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858661, 653689923114373, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858662, 654225897013253, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858663, 654226073489413, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858664, 654226273665029, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858665, 654226371764229, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858666, 654226547773445, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858667, 654227048943621, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858668, 654227246395397, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858669, 654227348602885, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858670, 654227455537157, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858671, 654227565006853, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858672, 654243405697093, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858673, 654332804104837, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858674, 654332952756869, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858675, 654333157950085, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858676, 654333310177925, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858677, 654442132821701, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858678, 657670977337285, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858679, 657668727089093, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858680, 654523403131077, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858681, 654523795179717, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858682, 654442722764485, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858683, 654455068768133, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858684, 657670470342597, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858685, 920442132821701, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858686, 920442132821711, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465858687, 920442132821712, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862725, 920442132821713, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862726, 920442132821714, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862727, 920442132821751, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862728, 920442132821752, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862729, 920442132821753, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862730, 920442132821754, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862731, 920442132821755, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862732, 920442132821756, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862733, 920442132821731, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862734, 920442132821732, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862735, 920442132821733, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862736, 920442132821734, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862737, 920442132821735, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862738, 920442132821736, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862739, 920442132821737, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862740, 920442132821741, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862741, 920442132821742, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862742, 920442132821743, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862743, 920442132821744, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862744, 920442132821745, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862745, 920442132821746, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862746, 920442132821747, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862747, 920442132821761, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862748, 920442132821762, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862749, 920442132821763, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862750, 920442132821764, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862751, 920442132821771, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862752, 920442132821772, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862753, 920442132821773, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862754, 920442132821774, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862755, 920442132821781, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862756, 920442132821782, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862757, 920442132821783, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862758, 920442132821791, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862759, 920442132821792, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862760, 920442132821793, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862761, 920442132821794, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (826704465862762, 920442132821795, 653344679641925);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822701, 920442132821701, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822711, 920442132821711, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822712, 920442132821712, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822713, 920442132821713, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822714, 920442132821714, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822731, 920442132821731, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822732, 920442132821732, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822733, 920442132821733, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822734, 920442132821734, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822735, 920442132821735, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822736, 920442132821736, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822737, 920442132821737, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822741, 920442132821741, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822742, 920442132821742, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822743, 920442132821743, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822744, 920442132821744, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822745, 920442132821745, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822746, 920442132821746, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822747, 920442132821747, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822751, 920442132821751, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822752, 920442132821752, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822753, 920442132821753, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822754, 920442132821754, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822755, 920442132821755, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822756, 920442132821756, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822761, 920442132821761, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822762, 920442132821762, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822763, 920442132821763, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822764, 920442132821764, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822791, 920442132821791, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822792, 920442132821792, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822793, 920442132821793, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822794, 920442132821794, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822795, 920442132821795, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822801, 920442132821801, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822802, 920442132821802, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822803, 920442132821803, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822804, 920442132821804, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132822805, 920442132821805, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132831762, 920442132821762, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132831763, 920442132821763, 1);
INSERT INTO `sys_role_menu_relation` VALUES (920442132831764, 920442132821764, 1);

-- ----------------------------
-- Table structure for sys_role_user_relation
-- ----------------------------
DROP TABLE IF EXISTS `sys_role_user_relation`;
CREATE TABLE `sys_role_user_relation`  (
  `id` bigint(20) NOT NULL,
  `userid` bigint(20) NOT NULL,
  `roleid` bigint(20) NOT NULL,
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'User-role relation' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_role_user_relation
-- ----------------------------
INSERT INTO `sys_role_user_relation` VALUES (658284478040646, 658284478040645, 653682250118405);
INSERT INTO `sys_role_user_relation` VALUES (658284667353670, 658284667353669, 653682250118405);
INSERT INTO `sys_role_user_relation` VALUES (658284849875525, 658284256315973, 653682250118405);
INSERT INTO `sys_role_user_relation` VALUES (658284876995141, 653337659433029, 653344679641925);
INSERT INTO `sys_role_user_relation` VALUES (658284902369861, 653335112912901, 653344679641925);
INSERT INTO `sys_role_user_relation` VALUES (658285201709637, 658285103086149, 653344679641925);

-- ----------------------------
-- Table structure for sys_user
-- ----------------------------
DROP TABLE IF EXISTS `sys_user`;
CREATE TABLE `sys_user`  (
  `id` bigint(20) NOT NULL,
  `isdeleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT 'Deletion flag',
  `createby` bigint(20) NOT NULL,
  `createtime` datetime(6) NOT NULL,
  `modifyby` bigint(20) NOT NULL,
  `modifytime` datetime(6) NOT NULL,
  `account` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Account',
  `avatar` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Avatar path',
  `birthday` datetime(6) NULL DEFAULT NULL COMMENT 'Birthday',
  `deptid` bigint(20) NOT NULL COMMENT 'Department ID',
  `email` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'email',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Name',
  `password` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Password',
  `mobile` varchar(11) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Mobile number',
  `salt` varchar(6) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Password salt',
  `gender` int(11) NOT NULL COMMENT 'Gender',
  `status` tinyint(1) NOT NULL COMMENT 'Status',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci COMMENT = 'Administrator' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of sys_user
-- ----------------------------
INSERT INTO `sys_user` VALUES (653335112912901, 0, 1000000000000, '2025-03-11 13:27:25.038287', 653335112912901, '2025-03-25 13:40:52.000000', 'alpha2008', '', '2025-03-11 14:11:08.062000', 653725132137989, 'user@example.com', '余大猫', '3B6791E9AB14DFF278A3C2AF4B97F1E9', '', '846vm', 2, 1);
INSERT INTO `sys_user` VALUES (653337659433029, 0, 1000000000000, '2025-03-11 13:37:46.724327', 653335112912901, '2025-03-25 13:40:48.000000', 'alpha2009', '', '2025-03-11 13:24:22.360000', 653726253618757, 'user@example.com', '余大猫', 'DE325BC108FD5B42D45500C3720F6628', '19964946688', '7vkvf', 2, 1);
INSERT INTO `sys_user` VALUES (653838533808773, 1, 653335112912901, '2025-03-12 23:35:50.884954', 653335112912901, '2025-03-12 23:36:58.000000', 'test1', '', NULL, 653725132137989, 'alphacn@foxmail.com', '测试用户', '86A961C57306BAC569B9FBB4EC6BA638', '', 'xfgiq', 0, 1);
INSERT INTO `sys_user` VALUES (653838713631365, 1, 653335112912901, '2025-03-12 23:36:34.421153', 653335112912901, '2025-03-12 23:36:58.000000', 'test2', '', NULL, 653726253618757, 'alphacn@foxmail.com', '测试用户2', '0C54EFB2BAF6F1A13E2F39195D6AA8EB', '18898666555', 'so32e', 2, 1);
INSERT INTO `sys_user` VALUES (653838923670149, 1, 653335112912901, '2025-03-12 23:37:25.701911', 653335112912901, '2025-03-12 23:37:29.000000', 'test1', '', NULL, 653726253618757, 'alphacn@foxmail.com', '测试用户1', '2A04D26E4CA62451402A1AC6F7515667', '', '3j8mi', 0, 0);
INSERT INTO `sys_user` VALUES (658284069145157, 1, 653335112912901, '2025-03-25 13:04:46.170019', 653335112912901, '2025-03-25 13:06:45.000000', 'alpha2000', '', NULL, 653725132137989, 'alpha2000@tom.com', '2000', '60861703F6F7102ECF0DBB09CABD841B', '', 'v3pfy', 1, 1);
INSERT INTO `sys_user` VALUES (658284256315973, 0, 653335112912901, '2025-03-25 13:05:31.786621', 653335112912901, '2025-03-25 13:40:45.000000', 'alpha2010', '', '2025-03-11 13:24:22.360000', 653725132137989, '2010@tom.com', '2010', 'C82AF7A87AE221D4D5C2624025BA318B', '', 'zi9j6', 1, 1);
INSERT INTO `sys_user` VALUES (658284478040645, 0, 653335112912901, '2025-03-25 13:06:25.922623', 653335112912901, '2025-03-25 13:40:41.000000', 'alpha2011', '', '2025-03-11 13:24:22.360000', 653725132137989, '2011@tom.com', '2011', '4B75645227A161690BD0CDEAD09B3067', '', '1v7ho', 1, 1);
INSERT INTO `sys_user` VALUES (658284667353669, 0, 653335112912901, '2025-03-25 13:07:12.139040', 653335112912901, '2025-03-25 13:40:37.000000', 'alpha2012', '', '2025-03-11 13:24:22.360000', 653725132137989, '2012@tom.com', '2012', '1011AD5C3D8665905E9358E385349C5B', '', '4ix1k', 1, 1);
INSERT INTO `sys_user` VALUES (658285103086149, 0, 653335112912901, '2025-03-25 13:08:58.517647', 653335112912901, '2025-03-25 13:40:32.000000', 'alpha2007', '', NULL, 653725132137989, '2007@tom.com', '余大猫', '6DA705722E3CB40890B7CEA884821F7C', '', '3wjku', 2, 1);

SET FOREIGN_KEY_CHECKS = 1;
