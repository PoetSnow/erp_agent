-- =============================================================================
-- Console：企业智能助手菜单（可重复执行）
-- 前置：已有 sys_menu / sys_role_menu_relation；角色 1 为超管（与其它种子一致）
-- 执行后：重新登录 Console，侧栏出现「智能助手」
-- =============================================================================
SET NAMES utf8mb4;

-- 一级目录
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132822001, 0, '[0]', '智能助手', '', 'AgentCenter', '/agent', 'CATALOG', 'Layout',
  1, 'agent-chat', 'chat-dot-round', 0, 1, '', 48,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `routepath` = VALUES(`routepath`), `component` = VALUES(`component`),
  `redirect` = VALUES(`redirect`), `icon` = VALUES(`icon`), `ordinal` = VALUES(`ordinal`);

-- 智能对话
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132822011, 920442132822001, '[0][920442132822001]', '智能对话', 'agent-chat', 'AgentChat', 'agent-chat', 'MENU', 'agent/chat/index',
  1, '', 'chat-line-round', 1, 0, '', 1,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

-- 知识库
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132822021, 920442132822001, '[0][920442132822001]', '知识库', 'agent-knowledge', 'AgentKnowledge', 'agent-knowledge', 'MENU', 'agent/knowledge/index',
  1, '', 'notebook', 1, 0, '', 2,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132822022, 920442132822021, '[0][920442132822001][920442132822021]', '上传知识', 'agent-knowledge-upload', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6)),
(920442132822023, 920442132822021, '[0][920442132822001][920442132822021]', '删除知识', 'agent-knowledge-delete', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 2, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- 会话审计
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132822031, 920442132822001, '[0][920442132822001]', '会话审计', 'agent-audit', 'AgentAudit', 'agent-audit', 'MENU', 'agent/audit/index',
  1, '', 'document', 1, 0, '', 3,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

-- LLM 运行时
INSERT INTO `sys_menu` (
  `id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`,
  `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`,
  `createby`, `createtime`, `modifyby`, `modifytime`
) VALUES (
  920442132822041, 920442132822001, '[0][920442132822001]', 'LLM 运行时', 'agent-llm', 'AgentLlmRuntime', 'agent-llm', 'MENU', 'agent/llm/index',
  1, '', 'cpu', 1, 0, '', 4,
  0, NOW(6), 0, NOW(6)
) ON DUPLICATE KEY UPDATE
  `name` = VALUES(`name`), `component` = VALUES(`component`), `perm` = VALUES(`perm`);

INSERT INTO `sys_menu` (`id`, `parentid`, `parentids`, `name`, `perm`, `routename`, `routepath`, `type`, `component`, `visible`, `redirect`, `icon`, `keepalive`, `alwaysshow`, `params`, `ordinal`, `createby`, `createtime`, `modifyby`, `modifytime`) VALUES
(920442132822042, 920442132822041, '[0][920442132822001][920442132822041]', '切换模型', 'agent-llm-manage', '', '', 'BUTTON', '', 1, '', '', 0, 0, '', 1, 0, NOW(6), 0, NOW(6))
ON DUPLICATE KEY UPDATE `perm` = VALUES(`perm`), `name` = VALUES(`name`);

-- 授权给角色 1（超管）
INSERT IGNORE INTO `sys_role_menu_relation` (`id`, `roleid`, `menuid`)
SELECT `id` + 2000, 1, `id`
FROM `sys_menu`
WHERE `id` IN (
  920442132822001,
  920442132822011,
  920442132822021, 920442132822022, 920442132822023,
  920442132822031,
  920442132822041, 920442132822042
);
