-- =============================================
-- 桥梁振动数据管理系统 - 模拟数据插入脚本
-- 数据库: SQL Server
-- 根据 EF Core 配置生成的正确表名
-- =============================================

-- 设置日期格式
SET DATEFORMAT ymd;
GO

-- =============================================
-- 1. 插入权限数据 (Permission)
-- =============================================
INSERT INTO Permission (PermissionName, Description) VALUES
('ViewDashboard', '查看仪表盘'),
('ViewRealtime', '查看实时监测'),
('ViewHistory', '查看历史数据'),
('ViewAnalysis', '查看分析报告'),
('ManageAnalysis', '管理分析报告'),
('ViewAlarms', '查看报警记录'),
('ManageAlarms', '处理报警记录'),
('ViewSensors', '查看传感器信息'),
('ManageSensors', '管理传感器配置'),
('ViewBridges', '查看桥梁信息'),
('ManageBridges', '管理桥梁配置'),
('ViewMaintenance', '查看养护任务'),
('ManageMaintenance', '管理养护任务'),
('ViewRecords', '查看维修记录'),
('ManageRecords', '管理维修记录'),
('ViewUsers', '查看用户信息'),
('ManageUsers', '管理用户账户'),
('ViewRoles', '查看角色权限'),
('ManageRoles', '管理角色权限'),
('ViewLogs', '查看系统日志');
GO

-- =============================================
-- 2. 插入角色数据 (Role)
-- =============================================
INSERT INTO Role (RoleName, Description) VALUES
('系统管理员', '拥有系统的所有权限，负责系统配置和用户管理'),
('数据监测工程师', '负责实时数据监测、历史数据查询和分析报告生成'),
('养护工程师', '负责养护任务管理和维修记录维护'),
('普通操作员', '只能查看数据，无法修改配置');
GO

-- =============================================
-- 3. 插入角色权限关联 (RolePermission)
-- =============================================
-- 系统管理员拥有所有权限
INSERT INTO RolePermission (RoleId, PermissionId)
SELECT 1, PermissionId FROM Permission;

-- 数据监测工程师权限
INSERT INTO RolePermission (RoleId, PermissionId) VALUES
(2, 1), (2, 2), (2, 3), (2, 4), (2, 5), (2, 6), (2, 7), (2, 8), (2, 10), (2, 19);

-- 养护工程师权限
INSERT INTO RolePermission (RoleId, PermissionId) VALUES
(3, 1), (3, 3), (3, 6), (3, 10), (3, 12), (3, 13), (3, 14), (3, 15);

-- 普通操作员权限
INSERT INTO RolePermission (RoleId, PermissionId) VALUES
(4, 1), (4, 2), (4, 3), (4, 4), (4, 6), (4, 8), (4, 10), (4, 12), (4, 14);
GO

-- =============================================
-- 4. 插入用户数据 (User)
-- =============================================
-- 密码哈希使用简单的示例值（实际应使用加密后的值）
INSERT INTO [User] (Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt, LastLoginAt) VALUES
('admin', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '系统管理员', 'admin@bridge.com', '13800138000', 1, '2024-01-01 08:00:00', '2025-03-20 10:30:00'),
('engineer1', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '张工程师', 'zhang@bridge.com', '13800138001', 1, '2024-01-15 09:00:00', '2025-03-19 16:45:00'),
('engineer2', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '李工程师', 'li@bridge.com', '13800138002', 1, '2024-02-01 10:00:00', '2025-03-18 14:20:00'),
('maintainer1', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '王养护师', 'wang@bridge.com', '13800138003', 1, '2024-02-15 11:00:00', '2025-03-17 09:15:00'),
('operator1', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '赵操作员', 'zhao@bridge.com', '13800138004', 1, '2024-03-01 08:30:00', '2025-03-16 11:00:00'),
('operator2', 'AQAAAAEAACcQAAAAEHzKq1x8V7qM7Q8K3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q3Q==', '陈操作员', 'chen@bridge.com', '13800138005', 0, '2024-03-10 14:00:00', NULL);
GO

-- =============================================
-- 5. 插入用户角色关联 (UserRole)
-- =============================================
INSERT INTO UserRole (UserId, RoleId) VALUES
(1, 1),  -- admin -> 系统管理员
(2, 2),  -- engineer1 -> 数据监测工程师
(3, 2),  -- engineer2 -> 数据监测工程师
(4, 3),  -- maintainer1 -> 养护工程师
(5, 4),  -- operator1 -> 普通操作员
(6, 4);  -- operator2 -> 普通操作员
GO

-- =============================================
-- 6. 插入桥梁数据 (Bridge)
-- =============================================
INSERT INTO Bridge (
    BridgeName, Location, BridgeType, ConstructionYear, Description,
    CreatedAt, UpdatedAt, Length, Width, NaturalFrequency, DampingRatio,
    ThermalExpansion, RoughnessCoeff, MaxDisplacement, MaxStrain,
    FrequencyLowerBound, FrequencyUpperBound, MaxAcceleration,
    MinTemperature, MaxTemperature, MinHumidity, MaxHumidity, MaxWindSpeed,
    MaxVehicleCount, MaxAvgSpeed, MaxTrafficIntensity
) VALUES
('长江大桥', '江苏省南京市', '斜拉桥', 2005, '连接南京市区与江北新区的重要交通枢纽，主跨跨度达500米',
'2024-01-01 08:00:00', '2025-03-20 10:00:00', 2100.50, 35.20, 0.85, 0.025,
0.000012, 0.0008, 150.00, 2000.00, 0.75, 1.20, 0.30,
-20.00, 45.00, 30.00, 85.00, 25.00, 5000, 80.00, 8000),

('黄浦江大桥', '上海市浦东新区', '悬索桥', 2010, '上海重要的跨江通道，承担大量通勤交通',
'2024-01-05 09:00:00', '2025-03-19 15:30:00', 3200.00, 42.00, 0.65, 0.030,
0.000011, 0.0010, 200.00, 2500.00, 0.55, 0.95, 0.35,
-10.00, 40.00, 35.00, 90.00, 30.00, 6000, 70.00, 10000),

('珠江大桥', '广东省广州市', '梁桥', 1998, '广州老城区重要桥梁，历史悠久，需加强监测',
'2024-01-10 10:00:00', '2025-03-18 11:20:00', 850.30, 28.50, 1.20, 0.020,
0.000013, 0.0012, 100.00, 1500.00, 1.00, 1.50, 0.25,
5.00, 42.00, 40.00, 95.00, 28.00, 4000, 60.00, 6000),

('钱塘江大桥', '浙江省杭州市', '拱桥', 2008, '杭州市标志性建筑，采用现代拱桥技术',
'2024-01-15 11:00:00', '2025-03-17 09:45:00', 1560.80, 32.00, 0.95, 0.028,
0.000011, 0.0009, 120.00, 1800.00, 0.85, 1.35, 0.28,
-5.00, 38.00, 38.00, 88.00, 22.00, 4500, 75.00, 7000);
GO

-- =============================================
-- 7. 插入传感器类型数据 (SensorType)
-- =============================================
INSERT INTO SensorType (TypeName, Unit, Description) VALUES
('Temperature', '°C', '温度传感器，监测环境温度'),
('Humidity', '%RH', '湿度传感器，监测环境湿度'),
('WindSpeed', 'm/s', '风速传感器，监测风速'),
('WindDirection', '°', '风向传感器，监测风向'),
('Vibration', 'g', '振动传感器，监测桥梁振动加速度'),
('Displacement', 'mm', '位移传感器，监测桥梁位移'),
('Strain', 'µε', '应变传感器，监测结构应变'),
('TrafficFlow', '辆/小时', '车流量传感器，监测交通流量'),
('VehicleSpeed', 'km/h', '车速传感器，监测车辆平均速度'),
('TrafficIntensity', '辆', '交通强度传感器，监测交通密集度'),
('AirPressure', 'hPa', '气压传感器，监测大气压力'),
('Rainfall', 'mm', '雨量传感器，监测降雨量');
GO

-- =============================================
-- 8. 插入传感器数据 (Sensor)
-- =============================================
-- 长江大桥传感器
INSERT INTO Sensor (SensorCode, SensorTypeId, BridgeId, Location, InstallationDate, Status, MinRange, MaxRange, SampleRate, Remarks) VALUES
('TEMP-CJ-001', 1, 1, '主跨中段', '2024-01-20', 'Active', -40.00, 80.00, 1, '主温度监测点'),
('TEMP-CJ-002', 1, 1, '北侧桥塔', '2024-01-20', 'Active', -40.00, 80.00, 1, '桥塔温度监测'),
('HUMI-CJ-001', 2, 1, '主跨中段', '2024-01-20', 'Active', 0.00, 100.00, 1, '湿度监测'),
('WIND-CJ-001', 3, 1, '主跨最高点', '2024-01-22', 'Active', 0.00, 60.00, 10, '风速监测'),
('WIND-CJ-002', 4, 1, '主跨最高点', '2024-01-22', 'Active', 0.00, 360.00, 10, '风向监测'),
('VIBR-CJ-001', 5, 1, '主跨1/4处', '2024-01-25', 'Active', -2.00, 2.00, 100, '振动监测点1'),
('VIBR-CJ-002', 5, 1, '主跨1/2处', '2024-01-25', 'Active', -2.00, 2.00, 100, '振动监测点2'),
('DISP-CJ-001', 6, 1, '主跨中段', '2024-01-28', 'Active', -200.00, 200.00, 50, '位移监测'),
('STRA-CJ-001', 7, 1, '主梁底部', '2024-01-28', 'Active', -3000.00, 3000.00, 50, '应变监测'),
('TRAF-CJ-001', 8, 1, '桥面北侧', '2024-02-01', 'Active', 0.00, 10000.00, 1, '车流量监测'),
('SPED-CJ-001', 9, 1, '桥面中段', '2024-02-01', 'Active', 0.00, 150.00, 1, '车速监测'),
('INTS-CJ-001', 10, 1, '桥面中段', '2024-02-01', 'Active', 0.00, 15000.00, 1, '交通强度监测');

-- 黄浦江大桥传感器
INSERT INTO Sensor (SensorCode, SensorTypeId, BridgeId, Location, InstallationDate, Status, MinRange, MaxRange, SampleRate, Remarks) VALUES
('TEMP-HP-001', 1, 2, '主跨中段', '2024-02-05', 'Active', -40.00, 80.00, 1, '主温度监测点'),
('TEMP-HP-002', 1, 2, '南侧桥塔', '2024-02-05', 'Active', -40.00, 80.00, 1, '桥塔温度监测'),
('HUMI-HP-001', 2, 2, '主跨中段', '2024-02-05', 'Active', 0.00, 100.00, 1, '湿度监测'),
('WIND-HP-001', 3, 2, '主跨最高点', '2024-02-08', 'Active', 0.00, 60.00, 10, '风速监测'),
('VIBR-HP-001', 5, 2, '主跨1/3处', '2024-02-10', 'Active', -2.00, 2.00, 100, '振动监测点1'),
('VIBR-HP-002', 5, 2, '主跨2/3处', '2024-02-10', 'Active', -2.00, 2.00, 100, '振动监测点2'),
('DISP-HP-001', 6, 2, '主跨中段', '2024-02-12', 'Active', -250.00, 250.00, 50, '位移监测'),
('STRA-HP-001', 7, 2, '主缆', '2024-02-12', 'Active', -3500.00, 3500.00, 50, '主缆应变监测'),
('TRAF-HP-001', 8, 2, '桥面南侧', '2024-02-15', 'Active', 0.00, 12000.00, 1, '车流量监测'),
('SPED-HP-001', 9, 2, '桥面中段', '2024-02-15', 'Active', 0.00, 150.00, 1, '车速监测');

-- 珠江大桥传感器
INSERT INTO Sensor (SensorCode, SensorTypeId, BridgeId, Location, InstallationDate, Status, MinRange, MaxRange, SampleRate, Remarks) VALUES
('TEMP-ZJ-001', 1, 3, '主跨中段', '2024-02-20', 'Active', -40.00, 80.00, 1, '主温度监测点'),
('HUMI-ZJ-001', 2, 3, '主跨中段', '2024-02-20', 'Active', 0.00, 100.00, 1, '湿度监测'),
('WIND-ZJ-001', 3, 3, '桥面北侧', '2024-02-22', 'Active', 0.00, 60.00, 10, '风速监测'),
('VIBR-ZJ-001', 5, 3, '主跨中段', '2024-02-25', 'Active', -2.00, 2.00, 100, '振动监测'),
('DISP-ZJ-001', 6, 3, '主跨中段', '2024-02-28', 'Fault', -150.00, 150.00, 50, '位移监测-故障待修'),
('STRA-ZJ-001', 7, 3, '主梁底部', '2024-02-28', 'Active', -2500.00, 2500.00, 50, '应变监测'),
('TRAF-ZJ-001', 8, 3, '桥面北侧', '2024-03-01', 'Active', 0.00, 8000.00, 1, '车流量监测');

-- 钱塘江大桥传感器
INSERT INTO Sensor (SensorCode, SensorTypeId, BridgeId, Location, InstallationDate, Status, MinRange, MaxRange, SampleRate, Remarks) VALUES
('TEMP-QT-001', 1, 4, '主拱顶', '2024-03-05', 'Active', -40.00, 80.00, 1, '拱顶温度监测'),
('TEMP-QT-002', 1, 4, '主跨中段', '2024-03-05', 'Active', -40.00, 80.00, 1, '主温度监测点'),
('HUMI-QT-001', 2, 4, '主跨中段', '2024-03-05', 'Active', 0.00, 100.00, 1, '湿度监测'),
('WIND-QT-001', 3, 4, '拱顶', '2024-03-08', 'Active', 0.00, 60.00, 10, '风速监测'),
('VIBR-QT-001', 5, 4, '主跨1/4处', '2024-03-10', 'Active', -2.00, 2.00, 100, '振动监测点1'),
('VIBR-QT-002', 5, 4, '主跨3/4处', '2024-03-10', 'Active', -2.00, 2.00, 100, '振动监测点2'),
('DISP-QT-001', 6, 4, '主跨中段', '2024-03-12', 'Inactive', -180.00, 180.00, 50, '位移监测-暂停使用'),
('STRA-QT-001', 7, 4, '拱脚', '2024-03-12', 'Active', -2800.00, 2800.00, 50, '拱脚应变监测'),
('TRAF-QT-001', 8, 4, '桥面北侧', '2024-03-15', 'Active', 0.00, 9000.00, 1, '车流量监测'),
('SPED-QT-001', 9, 4, '桥面中段', '2024-03-15', 'Active', 0.00, 150.00, 1, '车速监测');
GO

-- =============================================
-- 9. 插入分析类型数据 (AnalysisType)
-- =============================================
INSERT INTO AnalysisType (TypeName, Description, IntervalDays) VALUES
('日报', '每日桥梁健康状态分析报告', 1),
('周报', '每周桥梁健康状态综合分析报告', 7),
('月报', '每月桥梁健康状态深度分析报告', 30),
('季报', '每季度桥梁健康状态评估报告', 90),
('年报', '每年桥梁健康状态全面评估报告', 365),
('专项分析', '针对特定事件或问题的专项分析报告', NULL),
('实时评估', '基于实时数据的即时健康评估', NULL);
GO

-- =============================================
-- 10. 插入传感器数据 (SensorData) - 最近7天的模拟数据
-- =============================================
-- 生成温度传感器数据（每小时一条）
DECLARE @i INT = 0;
DECLARE @sensorId INT;
DECLARE @recordTime DATETIME;

-- 温度传感器数据 (SensorTypeId = 1)
WHILE @i < 168  -- 7天 * 24小时
BEGIN
    SET @recordTime = DATEADD(HOUR, -@i, GETDATE());
    
    -- TEMP-CJ-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (1, @recordTime, 15 + SIN(@i * 0.3) * 10 + RAND() * 2, 'NORMAL');
    
    -- TEMP-CJ-002
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (2, @recordTime, 14 + SIN(@i * 0.3) * 9 + RAND() * 2, 'NORMAL');
    
    -- TEMP-HP-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (13, @recordTime, 16 + SIN(@i * 0.3) * 8 + RAND() * 2, 'NORMAL');
    
    -- TEMP-ZJ-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (23, @recordTime, 20 + SIN(@i * 0.3) * 5 + RAND() * 2, 'NORMAL');
    
    -- TEMP-QT-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (30, @recordTime, 12 + SIN(@i * 0.3) * 11 + RAND() * 2, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 湿度传感器数据
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 168
BEGIN
    SET @recordTime = DATEADD(HOUR, -@i, GETDATE());
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (3, @recordTime, 60 + RAND() * 20, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (14, @recordTime, 65 + RAND() * 15, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (24, @recordTime, 70 + RAND() * 20, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (32, @recordTime, 55 + RAND() * 25, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 风速传感器数据
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 168
BEGIN
    SET @recordTime = DATEADD(HOUR, -@i, GETDATE());
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, Status)
    VALUES (4, @recordTime, RAND() * 15, RAND() * 360, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, Status)
    VALUES (15, @recordTime, RAND() * 12, RAND() * 360, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, Status)
    VALUES (25, @recordTime, RAND() * 10, RAND() * 360, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, Status)
    VALUES (33, @recordTime, RAND() * 18, RAND() * 360, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 振动传感器数据（每10分钟一条，最近24小时）
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 144  -- 24小时 * 6 (每10分钟)
BEGIN
    SET @recordTime = DATEADD(MINUTE, -@i * 10, GETDATE());
    
    -- VIBR-CJ-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueFloat3, ValueFloat4, Status)
    VALUES (6, @recordTime, RAND() * 0.1 - 0.05, RAND() * 0.1 - 0.05, RAND() * 0.1 - 0.05, 0.85 + RAND() * 0.1, 'NORMAL');
    
    -- VIBR-CJ-002
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueFloat3, ValueFloat4, Status)
    VALUES (7, @recordTime, RAND() * 0.12 - 0.06, RAND() * 0.12 - 0.06, RAND() * 0.12 - 0.06, 0.82 + RAND() * 0.1, 'NORMAL');
    
    -- VIBR-HP-001
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueFloat3, ValueFloat4, Status)
    VALUES (16, @recordTime, RAND() * 0.15 - 0.075, RAND() * 0.15 - 0.075, RAND() * 0.15 - 0.075, 0.65 + RAND() * 0.1, 'NORMAL');
    
    -- VIBR-HP-002
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueFloat3, ValueFloat4, Status)
    VALUES (17, @recordTime, RAND() * 0.14 - 0.07, RAND() * 0.14 - 0.07, RAND() * 0.14 - 0.07, 0.68 + RAND() * 0.1, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 位移传感器数据（每30分钟一条，最近3天）
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 144  -- 3天 * 48 (每30分钟)
BEGIN
    SET @recordTime = DATEADD(MINUTE, -@i * 30, GETDATE());
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (8, @recordTime, SIN(@i * 0.1) * 20 + RAND() * 5, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (18, @recordTime, SIN(@i * 0.1) * 25 + RAND() * 5, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (34, @recordTime, SIN(@i * 0.1) * 18 + RAND() * 5, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 应变传感器数据
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 144
BEGIN
    SET @recordTime = DATEADD(MINUTE, -@i * 30, GETDATE());
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (9, @recordTime, RAND() * 400 - 200, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (19, @recordTime, RAND() * 500 - 250, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (27, @recordTime, RAND() * 300 - 150, 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, Status)
    VALUES (35, @recordTime, RAND() * 350 - 175, 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- 交通流量数据（每小时）
DECLARE @i INT = 0;
DECLARE @recordTime DATETIME;

WHILE @i < 168
BEGIN
    SET @recordTime = DATEADD(HOUR, -@i, GETDATE());
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueInt1, Status)
    VALUES (10, @recordTime, 2000 + RAND() * 2000, 40 + RAND() * 30, 3000 + CAST(RAND() * 2000 AS INT), 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueInt1, Status)
    VALUES (20, @recordTime, 2500 + RAND() * 2500, 35 + RAND() * 25, 4000 + CAST(RAND() * 2500 AS INT), 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueInt1, Status)
    VALUES (28, @recordTime, 1500 + RAND() * 1500, 30 + RAND() * 25, 2000 + CAST(RAND() * 1500 AS INT), 'NORMAL');
    
    INSERT INTO SensorData (SensorId, RecordTime, ValueFloat1, ValueFloat2, ValueInt1, Status)
    VALUES (36, @recordTime, 1800 + RAND() * 1800, 38 + RAND() * 28, 2500 + CAST(RAND() * 1800 AS INT), 'NORMAL');
    
    SET @i = @i + 1;
END;
GO

-- =============================================
-- 11. 插入报警记录 (AlarmRecord)
-- =============================================
INSERT INTO AlarmRecord (BridgeId, SensorId, AlarmTime, AlarmLevel, AlarmType, Message, Value, Threshold, IsAcknowledged, AcknowledgedBy, AcknowledgedTime, Resolved, Resolution) VALUES
(1, 6, DATEADD(HOUR, -2, GETDATE()), '红色', '加速度超限', '振动传感器VIBR-CJ-001检测到加速度超过阈值', 0.35, 0.30, 1, 2, DATEADD(HOUR, -1, GETDATE()), 1, '经检查为重型车辆通过所致，桥梁结构正常'),
(1, 8, DATEADD(HOUR, -5, GETDATE()), '橙色', '位移超限', '位移传感器DISP-CJ-001检测到位移异常', 165.5, 150.00, 1, 2, DATEADD(HOUR, -4, GETDATE()), 0, NULL),
(2, 16, DATEADD(HOUR, -8, GETDATE()), '黄色', '频率异常', '振动传感器VIBR-HP-001检测到频率偏低', 0.52, 0.55, 1, 3, DATEADD(HOUR, -7, GETDATE()), 1, '环境温度降低导致频率下降，属正常现象'),
(3, NULL, DATEADD(DAY, -1, GETDATE()), '橙色', '综合健康指数下降', '珠江大桥综合健康指数下降至78分', 78.0, 80.0, 1, 4, DATEADD(HOUR, -20, GETDATE()), 0, NULL),
(4, 33, DATEADD(HOUR, -12, GETDATE()), '黄色', '风速过高', '风速传感器WIND-QT-001检测到风速较大', 24.5, 22.0, 0, NULL, NULL, 0, NULL),
(1, 1, DATEADD(HOUR, -24, GETDATE()), '黄色', '温度过低', '温度传感器TEMP-CJ-001检测到温度偏低', -18.5, -20.0, 1, 2, DATEADD(HOUR, -23, GETDATE()), 1, '寒潮天气，已加强监测'),
(2, 20, DATEADD(DAY, -2, GETDATE()), '红色', '车流量超限', '车流量传感器TRAF-HP-001检测到车流量异常', 12500, 12000, 1, 2, DATEADD(HOUR, -46, GETDATE()), 1, '节假日车流量激增，已启动应急预案'),
(3, 26, DATEADD(DAY, -3, GETDATE()), '橙色', '传感器故障', '位移传感器DISP-ZJ-001通信中断', NULL, NULL, 1, 4, DATEADD(DAY, -2, GETDATE()), 0, '已安排维修人员现场检修');
GO

-- =============================================
-- 12. 插入桥梁分析数据 (BridgeAnalysisData)
-- =============================================
INSERT INTO BridgeAnalysisData (BridgeId, AnalysisTypeId, AnalysisTime, StartTime, EndTime, HealthIndex, FrequencyScore, StrainScore, DisplacementScore, AccelerationScore, WindScore, TrafficScore, DetailsJson, CreatedBy) VALUES
(1, 1, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -1, GETDATE()), 92.5, 95.0, 90.0, 88.0, 93.0, 96.0, 94.0, '{"daily_summary": "桥梁整体状态良好", "recommendations": ["继续保持常规监测"]}', 2),
(1, 2, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -3, GETDATE()), 91.0, 94.0, 89.0, 87.0, 92.0, 95.0, 93.0, '{"weekly_summary": "本周桥梁运行平稳", "issues": []}', 2),
(2, 1, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -1, GETDATE()), 88.5, 85.0, 92.0, 90.0, 87.0, 89.0, 88.0, '{"daily_summary": "桥梁状态正常", "recommendations": ["关注风速变化"]}', 3),
(2, 3, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -35, GETDATE()), DATEADD(DAY, -5, GETDATE()), 87.0, 84.0, 91.0, 89.0, 86.0, 88.0, 87.0, '{"monthly_summary": "本月桥梁整体健康", "trends": ["频率略有下降"]}', 2),
(3, 1, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -1, GETDATE()), 78.0, 82.0, 75.0, 73.0, 80.0, 85.0, 78.0, '{"daily_summary": "健康指数偏低，需关注", "recommendations": ["安排专项检查", "加强位移监测"]}', 2),
(3, 6, DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -14, GETDATE()), DATEADD(DAY, -7, GETDATE()), 76.5, 80.0, 74.0, 70.0, 78.0, 83.0, 77.0, '{"special_summary": "针对位移异常进行专项分析", "findings": ["温度变化影响较大"]}', 3),
(4, 1, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -1, GETDATE()), 90.0, 93.0, 88.0, 87.0, 91.0, 85.0, 92.0, '{"daily_summary": "桥梁状态良好", "recommendations": ["继续常规监测"]}', 2),
(4, 2, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -11, GETDATE()), DATEADD(DAY, -4, GETDATE()), 89.5, 92.0, 87.0, 86.0, 90.0, 84.0, 91.0, '{"weekly_summary": "本周运行平稳", "issues": []}', 3);
GO

-- =============================================
-- 13. 插入养护任务 (MaintenanceTask)
-- =============================================
INSERT INTO MaintenanceTask (BridgeId, Title, Description, Priority, Status, AssignedTo, CreatedBy, CreatedAt, DueDate, CompletedAt, CompletionNotes) VALUES
(1, '长江大桥传感器校准', '对主跨振动传感器进行定期校准，确保数据准确性', '高', '已完成', 4, 2, DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -8, GETDATE()), '已完成所有传感器校准，数据精度符合要求'),
(3, '珠江大桥位移传感器维修', '更换故障的位移传感器DISP-ZJ-001', '高', '进行中', 4, 2, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 2, GETDATE()), NULL, NULL),
(2, '黄浦江大桥定期检查', '季度定期检查，包括结构外观检查和传感器巡检', '中', '待处理', 4, 2, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, 7, GETDATE()), NULL, NULL),
(4, '钱塘江大桥养护', '拱脚区域清洁和防锈处理', '低', '待处理', NULL, 4, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 14, GETDATE()), NULL, NULL),
(1, '长江大桥数据备份', '备份最近3个月的监测数据', '中', '已完成', 5, 1, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -4, GETDATE()), '数据备份完成，存储至云端'),
(2, '黄浦江大桥应急预案演练', '组织桥梁突发事件应急演练', '高', '待处理', 2, 1, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 30, GETDATE()), NULL, NULL),
(3, '珠江大桥专项检查', '针对健康指数下降进行专项结构检查', '高', '进行中', 4, 2, DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, 5, GETDATE()), NULL, NULL),
(1, '长江大桥年度评估准备', '收集整理年度评估所需数据', '中', '待处理', 3, 2, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 20, GETDATE()), NULL, NULL);
GO

-- =============================================
-- 14. 插入维修记录 (MaintenanceRecord)
-- =============================================
INSERT INTO MaintenanceRecord (BridgeId, TaskId, MaintenanceDate, MaintenanceType, Description, PerformedBy, Cost, Attachments, CreatedAt) VALUES
(1, 1, DATEADD(DAY, -8, GETDATE()), '定期检查', '完成长江大桥所有传感器的校准工作，更换了2个老化部件', '张工程师、李技术员', 3500.00, '校准报告.pdf;传感器清单.xlsx', DATEADD(DAY, -8, GETDATE())),
(3, NULL, DATEADD(DAY, -20, GETDATE()), '紧急维修', '修复珠江大桥北侧桥面裂缝，进行防水处理', '外部维修队', 25000.00, '维修前后对比照片.zip', DATEADD(DAY, -20, GETDATE())),
(2, NULL, DATEADD(DAY, -45, GETDATE()), '日常养护', '黄浦江大桥桥面清洁，排水系统疏通', '养护班组A', 800.00, NULL, DATEADD(DAY, -45, GETDATE())),
(4, NULL, DATEADD(DAY, -60, GETDATE()), '定期检查', '钱塘江大桥拱脚区域检查，未发现异常', '张工程师', 1200.00, '检查报告.pdf', DATEADD(DAY, -60, GETDATE())),
(1, NULL, DATEADD(DAY, -90, GETDATE()), '设备更换', '更换长江大桥数据采集器，升级至新版本', '技术部', 15000.00, '设备更换记录.pdf', DATEADD(DAY, -90, GETDATE())),
(2, NULL, DATEADD(DAY, -120, GETDATE()), '日常养护', '黄浦江大桥护栏油漆翻新', '养护班组B', 5600.00, NULL, DATEADD(DAY, -120, GETDATE()));
GO

-- =============================================
-- 15. 插入系统日志 (SystemLog)
-- =============================================
INSERT INTO SystemLog (LogTime, UserId, Action, Details, IPAddress) VALUES
(GETDATE(), 1, '登录系统', '用户 admin 成功登录系统', '192.168.1.100'),
(DATEADD(MINUTE, -30, GETDATE()), 2, '查看实时监测', '用户 engineer1 查看长江大桥实时数据', '192.168.1.101'),
(DATEADD(HOUR, -1, GETDATE()), 2, '确认报警', '用户 engineer1 确认报警ID=1', '192.168.1.101'),
(DATEADD(HOUR, -2, GETDATE()), 3, '生成分析报告', '用户 engineer2 生成黄浦江大桥日报', '192.168.1.102'),
(DATEADD(HOUR, -3, GETDATE()), 4, '更新养护任务', '用户 maintainer1 更新任务状态', '192.168.1.103'),
(DATEADD(HOUR, -4, GETDATE()), 1, '创建用户', '用户 admin 创建新用户 operator3', '192.168.1.100'),
(DATEADD(HOUR, -5, GETDATE()), 5, '查看历史数据', '用户 operator1 查询历史数据', '192.168.1.104'),
(DATEADD(DAY, -1, GETDATE()), 2, '导出数据', '用户 engineer1 导出传感器数据', '192.168.1.101'),
(DATEADD(DAY, -1, GETDATE()), 3, '修改传感器配置', '用户 engineer2 修改采样频率', '192.168.1.102'),
(DATEADD(DAY, -2, GETDATE()), 1, '系统备份', '系统自动备份完成', NULL),
(DATEADD(DAY, -3, GETDATE()), 4, '添加维修记录', '用户 maintainer1 添加维修记录', '192.168.1.103'),
(DATEADD(DAY, -5, GETDATE()), 2, '处理报警', '用户 engineer1 解决报警问题', '192.168.1.101');
GO

-- =============================================
-- 数据插入完成
-- =============================================
PRINT '模拟数据插入完成！';
GO
