-- 首次启动 MySQL 容器时自动执行（docker-entrypoint-initdb.d）
CREATE DATABASE IF NOT EXISTS `nxai` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE DATABASE IF NOT EXISTS `nxai_syslog` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE DATABASE IF NOT EXISTS `nx_devices_erp` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE DATABASE IF NOT EXISTS `nx_devices_erp_log` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
