-- 修复：采购入库 / 生产入库 共用 routename=stockInbound、routepath=stockInbound
-- Vue Router 同名路由后注册覆盖先注册 → 采购入库菜单打不开或进错页（表现为 404）
--
-- 重要：改完库必须删 Redis 菜单缓存，否则 /admin/menus/routers 仍返回旧数据：
--   redis-cli -a '你的密码' DEL admin:menus:list
--   （若有前缀则带前缀，如 nxai:admin:menus:list）
-- 然后重新登录 Console。

UPDATE sys_menu
SET routename = 'purchaseStockInbound',
    routepath = 'purchaseStockInbound',
    component = 'supplychain/stockInbound/index',
    modifytime = NOW(6)
WHERE id = 812956163073285;

UPDATE sys_menu
SET routename = 'productionStockInbound',
    routepath = 'productionStockInbound',
    component = 'manufacturing/stockInbound/index',
    modifytime = NOW(6)
WHERE id = 815425963181317;

SELECT id, name, routename, routepath, component
FROM sys_menu
WHERE id IN (812956163073285, 815425963181317, 812956047721733);
