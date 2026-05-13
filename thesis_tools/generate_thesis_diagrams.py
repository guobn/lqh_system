from pathlib import Path
import subprocess
import textwrap


OUT_DIR = Path("毕业论文") / "图件"


def render(name: str, dot_source: str) -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    dot_path = OUT_DIR / f"{name}.dot"
    png_path = OUT_DIR / f"{name}.png"
    svg_path = OUT_DIR / f"{name}.svg"
    dot_path.write_text(dot_source, encoding="utf-8")
    subprocess.run(["dot", "-Tpng", str(dot_path), "-o", str(png_path)], check=True)
    subprocess.run(["dot", "-Tsvg", str(dot_path), "-o", str(svg_path)], check=True)


def wrap(text: str) -> str:
    return textwrap.dedent(text).strip() + "\n"


def usecase_common(body: str) -> str:
    return wrap(
        f"""
        digraph G {{
          graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, pad=0.3, nodesep=0.4, ranksep=1.0];
          node [fontname="Microsoft YaHei", fontsize=14];
          edge [fontname="Microsoft YaHei", fontsize=12];

          subgraph cluster_system {{
            label="桥梁振动数据管理平台";
            color="#7aa2f7";
            style="rounded";
            penwidth=1.5;
            {body}
          }}
        }}
        """
    )


def main() -> None:
    diagrams = {
        "图3-1_系统总体用例图": usecase_common(
            """
            admin [shape=box, label="系统管理员"];
            monitor [shape=box, label="监测工程师"];
            maint [shape=box, label="维护工程师"];
            operator [shape=box, label="普通操作员"];
            simulator [shape=box, label="传感器数据模拟器"];
            client [shape=box, label="实时监测客户端"];

            uc1 [shape=ellipse, label="用户认证与权限管理"];
            uc2 [shape=ellipse, label="桥梁信息管理"];
            uc3 [shape=ellipse, label="传感器与类型管理"];
            uc4 [shape=ellipse, label="监测数据接入与存储"];
            uc5 [shape=ellipse, label="实时监测与订阅推送"];
            uc6 [shape=ellipse, label="历史数据分析与导出"];
            uc7 [shape=ellipse, label="报警管理与处置"];
            uc8 [shape=ellipse, label="维护任务与维修记录"];
            uc9 [shape=ellipse, label="工作台/统计/日志/桥梁分析"];

            admin -> uc1; admin -> uc2; admin -> uc3; admin -> uc9;
            monitor -> uc5; monitor -> uc6; monitor -> uc7; monitor -> uc9;
            maint -> uc8; maint -> uc7; maint -> uc9;
            operator -> uc5; operator -> uc8;
            simulator -> uc4;
            client -> uc5;
            uc4 -> uc5 [label="触发"];
            uc4 -> uc7 [label="触发"];
            uc7 -> uc8 [label="转交"];
            """
        ),
        "图3-2_用户与权限管理用例图": usecase_common(
            """
            admin [shape=box, label="系统管理员"];
            operator [shape=box, label="普通操作员"];
            uc1 [shape=ellipse, label="注册"];
            uc2 [shape=ellipse, label="登录"];
            uc3 [shape=ellipse, label="刷新令牌"];
            uc4 [shape=ellipse, label="退出登录"];
            uc5 [shape=ellipse, label="用户管理"];
            uc6 [shape=ellipse, label="角色分配"];
            uc7 [shape=ellipse, label="修改密码"];
            admin -> uc2; admin -> uc3; admin -> uc4; admin -> uc5; admin -> uc6; admin -> uc7;
            operator -> uc1; operator -> uc2; operator -> uc3; operator -> uc4; operator -> uc7;
            """
        ),
        "图3-3_桥梁信息管理用例图": usecase_common(
            """
            admin [shape=box, label="系统管理员"];
            monitor [shape=box, label="监测工程师"];
            uc1 [shape=ellipse, label="新增桥梁"];
            uc2 [shape=ellipse, label="编辑桥梁"];
            uc3 [shape=ellipse, label="删除桥梁"];
            uc4 [shape=ellipse, label="查询桥梁列表"];
            uc5 [shape=ellipse, label="查看桥梁详情"];
            uc6 [shape=ellipse, label="查看桥梁概览与统计"];
            admin -> uc1; admin -> uc2; admin -> uc3; admin -> uc4; admin -> uc5; admin -> uc6;
            monitor -> uc4; monitor -> uc5; monitor -> uc6;
            """
        ),
        "图3-4_传感器与类型管理用例图": usecase_common(
            """
            admin [shape=box, label="系统管理员"];
            monitor [shape=box, label="监测工程师"];
            uc1 [shape=ellipse, label="维护传感器类型"];
            uc2 [shape=ellipse, label="新增传感器"];
            uc3 [shape=ellipse, label="编辑传感器"];
            uc4 [shape=ellipse, label="更新传感器状态"];
            uc5 [shape=ellipse, label="查看传感器树"];
            uc6 [shape=ellipse, label="按桥梁查询传感器"];
            admin -> uc1; admin -> uc2; admin -> uc3; admin -> uc4; admin -> uc5; admin -> uc6;
            monitor -> uc5; monitor -> uc6;
            """
        ),
        "图3-5_监测数据接入与存储用例图": usecase_common(
            """
            simulator [shape=box, label="传感器数据模拟器"];
            admin [shape=box, label="系统管理员"];
            uc1 [shape=ellipse, label="建立模拟器WebSocket连接"];
            uc2 [shape=ellipse, label="发送模拟监测数据"];
            uc3 [shape=ellipse, label="解析多类型数据载荷"];
            uc4 [shape=ellipse, label="匹配传感器编码"];
            uc5 [shape=ellipse, label="写入SensorData"];
            uc6 [shape=ellipse, label="记录监测日志"];
            simulator -> uc1; simulator -> uc2;
            admin -> uc6;
            uc2 -> uc3; uc3 -> uc4; uc4 -> uc5; uc5 -> uc6;
            """
        ),
        "图3-6_实时监测与订阅推送用例图": usecase_common(
            """
            monitor [shape=box, label="监测工程师"];
            client [shape=box, label="实时监测客户端"];
            simulator [shape=box, label="传感器数据模拟器"];
            uc1 [shape=ellipse, label="连接SignalR Hub"];
            uc2 [shape=ellipse, label="按桥梁订阅实时数据"];
            uc3 [shape=ellipse, label="接收实时监测数据"];
            uc4 [shape=ellipse, label="动态刷新图表与状态面板"];
            uc5 [shape=ellipse, label="接收实时报警推送"];
            simulator -> uc3 [label="数据触发"];
            monitor -> uc1; monitor -> uc2; monitor -> uc3; monitor -> uc4; monitor -> uc5;
            client -> uc1; client -> uc2; client -> uc3; client -> uc4; client -> uc5;
            """
        ),
        "图3-7_历史数据分析与导出用例图": usecase_common(
            """
            monitor [shape=box, label="监测工程师"];
            operator [shape=box, label="普通操作员"];
            uc1 [shape=ellipse, label="分页查询历史数据"];
            uc2 [shape=ellipse, label="统计聚合分析"];
            uc3 [shape=ellipse, label="多传感器对比分析"];
            uc4 [shape=ellipse, label="导出CSV"];
            uc5 [shape=ellipse, label="导出Excel"];
            monitor -> uc1; monitor -> uc2; monitor -> uc3; monitor -> uc4; monitor -> uc5;
            operator -> uc1;
            """
        ),
        "图3-8_报警管理与处置用例图": usecase_common(
            """
            monitor [shape=box, label="监测工程师"];
            maint [shape=box, label="维护工程师"];
            simulator [shape=box, label="传感器数据模拟器"];
            uc1 [shape=ellipse, label="触发报警判断"];
            uc2 [shape=ellipse, label="生成报警记录"];
            uc3 [shape=ellipse, label="查询报警列表"];
            uc4 [shape=ellipse, label="确认报警"];
            uc5 [shape=ellipse, label="批量确认报警"];
            uc6 [shape=ellipse, label="解决报警"];
            simulator -> uc1;
            uc1 -> uc2;
            monitor -> uc3; monitor -> uc4; monitor -> uc5; monitor -> uc6;
            maint -> uc3; maint -> uc4; maint -> uc6;
            """
        ),
        "图3-9_维护任务与维修记录用例图": usecase_common(
            """
            monitor [shape=box, label="监测工程师"];
            maint [shape=box, label="维护工程师"];
            operator [shape=box, label="普通操作员"];
            uc1 [shape=ellipse, label="由报警创建养护任务"];
            uc2 [shape=ellipse, label="新增养护任务"];
            uc3 [shape=ellipse, label="更新任务状态"];
            uc4 [shape=ellipse, label="录入维修记录"];
            uc5 [shape=ellipse, label="查询任务与记录"];
            monitor -> uc1; monitor -> uc2; monitor -> uc5;
            maint -> uc3; maint -> uc4; maint -> uc5;
            operator -> uc4; operator -> uc5;
            """
        ),
        "图3-10_工作台统计与系统支撑用例图": usecase_common(
            """
            admin [shape=box, label="系统管理员"];
            monitor [shape=box, label="监测工程师"];
            maint [shape=box, label="维护工程师"];
            uc1 [shape=ellipse, label="查看个人工作台"];
            uc2 [shape=ellipse, label="查看桥梁分析记录"];
            uc3 [shape=ellipse, label="查看报警任务联动统计"];
            uc4 [shape=ellipse, label="查看系统日志"];
            uc5 [shape=ellipse, label="查看桥梁概览页面"];
            admin -> uc1; admin -> uc2; admin -> uc3; admin -> uc4; admin -> uc5;
            monitor -> uc1; monitor -> uc2; monitor -> uc3; monitor -> uc5;
            maint -> uc1; maint -> uc3; maint -> uc5;
            """
        ),
        "图3-11_传感器数据模拟器驱动的数据接入流程图": wrap(
            """
            digraph G {
              graph [rankdir=TB, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.5, ranksep=0.45];
              node [shape=box, style="rounded,filled", color="#4c6ef5", fillcolor="#eef2ff", fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];
              n1 [label="传感器数据模拟器生成模拟监测数据"];
              n2 [label="通过 WebSocket /ws 发送到后端"];
              n3 [label="SimulatorWebSocketMiddleware 解析载荷"];
              n4 [label="SensorMonitoringService 匹配传感器编码"];
              n5 [label="转换为 SensorData 宽表结构"];
              n6 [label="批量入库并记录监测日志"];
              n7 [label="生成实时数据对象"];
              n8 [label="触发报警判断"];
              n9 [label="通过 SignalR 向前端推送实时数据/报警"];
              n1 -> n2 -> n3 -> n4 -> n5 -> n6 -> n7 -> n8 -> n9;
            }
            """
        ),
        "图3-12_报警处置业务流程图": wrap(
            """
            digraph G {
              graph [rankdir=TB, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.45, ranksep=0.45];
              node [fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];
              a1 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="模拟监测数据进入后端"];
              a2 [shape=diamond, style="filled", color="#f59f00", fillcolor="#fff4d6", label="是否超过桥梁阈值"];
              a3 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="生成报警记录"];
              a4 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="实时推送报警到前端"];
              a5 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="监测工程师确认/批量确认"];
              a6 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="需要处置时创建养护任务"];
              a7 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="维护工程师执行并录入维修记录"];
              a8 [shape=box, style="rounded,filled", color="#f59f00", fillcolor="#fff4d6", label="报警关闭并形成处置闭环"];
              a9 [shape=box, style="rounded,filled", color="#94d82d", fillcolor="#ebfbee", label="仅实时展示并继续监测"];
              a1 -> a2;
              a2 -> a3 [label="是"];
              a2 -> a9 [label="否"];
              a3 -> a4 -> a5 -> a6 -> a7 -> a8;
            }
            """
        ),
        "图4-1_系统总体架构图": wrap(
            """
            digraph G {
              graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, pad=0.3, nodesep=0.7, ranksep=0.9];
              node [shape=box, style="rounded,filled", fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];

              sim [label="传感器数据模拟器", fillcolor="#fff4d6", color="#f59f00"];
              fe [label="前端管理平台\\nVue 3 + Element Plus + ECharts", fillcolor="#e7f5ff", color="#228be6"];
              hub [label="SignalR Hub\\n/sensorhub", fillcolor="#e7f5ff", color="#228be6"];

              subgraph cluster_backend {
                label="后端 Web API";
                color="#4c6ef5";
                style="rounded";
                api1 [label="控制器层\\nLogin / Bridge / Sensor / Alarm ...", fillcolor="#eef2ff", color="#4c6ef5"];
                api2 [label="业务服务层\\nUserService / SensorMonitoringService\\nHistoryDataService / AlarmService ...", fillcolor="#eef2ff", color="#4c6ef5"];
                api3 [label="数据访问层\\nEF Core + DbContext", fillcolor="#eef2ff", color="#4c6ef5"];
                api1 -> api2 -> api3;
              }

              db [label="SQL Server 数据库", fillcolor="#f3f0ff", color="#7950f2"];

              sim -> api2 [label="WebSocket /ws"];
              fe -> api1 [label="RESTful API"];
              api2 -> hub [label="实时广播"];
              hub -> fe [label="SignalR"];
              api3 -> db [label="ORM 持久化"];
            }
            """
        ),
        "图4-2_系统分层模块图": wrap(
            """
            digraph G {
              graph [rankdir=TB, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.4, ranksep=0.55];
              node [shape=record, fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];
              n1 [label="{前端展示层|Dashboard|RealtimeMonitor|HistoryAnalysis|AlarmManagement|MaintenanceTaskManagement|MaintenanceRecordManagement|BridgeOverview|MyWorkspace|SystemLogManagement}"];
              n2 [label="{接口与通信层|REST Controller|SignalR Hub|SimulatorWebSocketMiddleware}"];
              n3 [label="{业务服务层|JwtService|BridgeService|SensorService|SensorDataService|HistoryDataService|AlarmService|MaintenanceTaskService|MaintenanceRecordService|BridgeAnalysisService|StatisticsService|SystemLogService|MyWorkspaceService|SensorMonitoringService|RealTimeDataService}"];
              n4 [label="{数据持久层|Entity Models|BridgeDbContext|SQL Server}"];
              n1 -> n2 -> n3 -> n4;
            }
            """
        ),
        "图4-3_模拟监测数据接入与处理流程图": wrap(
            """
            digraph G {
              graph [rankdir=TB, bgcolor=white, fontname="Microsoft YaHei", fontsize=18];
              node [shape=box, style="rounded,filled", color="#12b886", fillcolor="#e6fcf5", fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];
              n1 [label="模拟器生成多类型监测值"];
              n2 [label="按批次发送 JSON 数据"];
              n3 [label="中间件反序列化为 SensorDataBase 列表"];
              n4 [label="按传感器编码匹配系统传感器"];
              n5 [label="转换为 SensorData 宽表记录"];
              n6 [label="报警服务判断是否超限"];
              n7 [label="按采样策略批量入库"];
              n8 [label="广播实时数据与报警"];
              n1 -> n2 -> n3 -> n4 -> n5 -> n6 -> n7 -> n8;
            }
            """
        ),
        "图4-4_历史数据分析与导出流程图": wrap(
            """
            digraph G {
              graph [rankdir=TB, bgcolor=white, fontname="Microsoft YaHei", fontsize=18];
              node [shape=box, style="rounded,filled", color="#845ef7", fillcolor="#f3f0ff", fontname="Microsoft YaHei", fontsize=14];
              edge [fontname="Microsoft YaHei", fontsize=12];
              n1 [label="用户选择桥梁、传感器与时间范围"];
              n2 [label="调用 HistoryDataController 查询接口"];
              n3 [label="分页获取原始历史数据"];
              n4 [label="执行聚合统计或多传感器对比"];
              n5 [label="前端使用 ECharts 渲染趋势图"];
              n6 [label="根据需要导出 CSV/Excel"];
              n1 -> n2 -> n3 -> n4 -> n5 -> n6;
            }
            """
        ),
        "图4-5_ER图": wrap(
            """
            digraph G {
              graph [rankdir=TB, splines=ortho, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.5, ranksep=0.75];
              node [shape=record, fontname="Microsoft YaHei", fontsize=13];
              edge [fontname="Microsoft YaHei", fontsize=12, arrowhead=none];

              user [label="{User|UserId PK|Username|FullName|IsActive}"];
              role [label="{Role|RoleId PK|RoleName}"];
              permission [label="{Permission|PermissionId PK|PermissionName}"];
              userRole [label="{UserRole|UserId FK|RoleId FK}"];
              rolePermission [label="{RolePermission|RoleId FK|PermissionId FK}"];
              bridge [label="{Bridge|BridgeId PK|BridgeName|BridgeType|Thresholds}"];
              sensorType [label="{SensorType|SensorTypeId PK|TypeName|Unit}"];
              sensor [label="{Sensor|SensorId PK|SensorCode|BridgeId FK|SensorTypeId FK|Status}"];
              sensorData [label="{SensorData|DataId PK|SensorId FK|RecordTime|ValueFloat1..6|ValueInt1|Status}"];
              analysisType [label="{AnalysisType|AnalysisTypeId PK|TypeName}"];
              bridgeAnalysis [label="{BridgeAnalysisData|AnalysisId PK|BridgeId FK|AnalysisTypeId FK|HealthIndex}"];
              alarm [label="{AlarmRecord|AlarmId PK|BridgeId FK|SensorId FK|AlarmLevel|AlarmType|Resolved}"];
              task [label="{MaintenanceTask|TaskId PK|BridgeId FK|AlarmId FK|Title|Status}"];
              record [label="{MaintenanceRecord|RecordId PK|TaskId FK|BridgeId FK|UserId FK|RecordTime}"];
              log [label="{SystemLog|LogId PK|UserId FK|ActionType|CreatedAt}"];

              { rank=same; user; role; permission; userRole; rolePermission; }
              { rank=same; bridge; sensorType; sensor; sensorData; }
              { rank=same; analysisType; bridgeAnalysis; alarm; task; record; log; }

              user -> userRole; role -> userRole;
              role -> rolePermission; permission -> rolePermission;
              bridge -> sensor;
              sensorType -> sensor;
              sensor -> sensorData;
              bridge -> bridgeAnalysis;
              analysisType -> bridgeAnalysis;
              bridge -> alarm;
              sensor -> alarm;
              bridge -> task;
              alarm -> task;
              task -> record;
              user -> record;
              user -> log;
            }
            """
        ),
        "图4-6_核心类图": wrap(
            """
            digraph G {
              graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.8, ranksep=0.9];
              node [shape=record, fontname="Microsoft YaHei", fontsize=12];
              edge [fontname="Microsoft YaHei", fontsize=12];

              c1 [label="{SensorDataController|+GetRealtimeData()|+GetLatestData()|+GetHistoryData()|+AddSensorData()|+AddBulkSensorData()}"];
              c2 [label="{HistoryDataController|+GetPaged()|+GetAggregation()|+GetStatistics()|+GetComparison()|+ExportCsv()|+ExportExcel()}"];
              c3 [label="{AlarmController|+GetList()|+Create()|+Acknowledge()|+Resolve()|+Delete()}"];
              c4 [label="{SensorMonitoringService|+ProcessBatchAsync()|-ConvertToDbSensorData()|-CreateRealtimeSensorData()}"];
              c5 [label="{RealTimeDataService|+BroadcastSensorDataAsync()|+BroadcastAlarmsAsync()}"];
              c6 [label="{SensorDataHub|+JoinBridgeGroup()|+LeaveBridgeGroup()}"];
              c7 [label="{SensorData|SensorId|RecordTime|ValueFloat1..6|ValueInt1|Status}"];
              c8 [label="{AlarmRecord|AlarmLevel|AlarmType|Value|Threshold|Resolved}"];
              c9 [label="{Bridge|BridgeName|NaturalFrequency|MaxDisplacement|MaxStrain|MaxWindSpeed|MaxVehicleCount}"];
              c10 [label="{Sensor|SensorCode|BridgeId|SensorTypeId|Location|Status|MinRange|MaxRange}"];

              c1 -> c4 [label="调用/补充"];
              c2 -> c7 [label="查询"];
              c3 -> c8 [label="维护"];
              c4 -> c7 [label="生成并持久化"];
              c4 -> c8 [label="触发报警"];
              c4 -> c5 [label="广播"];
              c5 -> c6 [label="推送"];
              c10 -> c9 [label="归属"];
              c7 -> c10 [label="对应"];
            }
            """
        ),
        "图5-1_登录认证时序图": wrap(
            """
            digraph G {
              graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.7, ranksep=0.6];
              node [shape=box, style="rounded,filled", fontname="Microsoft YaHei", fontsize=13, fillcolor="#f8f9fa", color="#868e96"];
              edge [fontname="Microsoft YaHei", fontsize=12];
              a [label="前端登录页"];
              b [label="LoginController"];
              c [label="UserService"];
              d [label="JwtService"];
              e [label="SQL Server"];
              a -> b [label="1. 提交用户名和密码"];
              b -> c [label="2. 校验账号与密码哈希"];
              c -> e [label="3. 查询用户与角色"];
              e -> c [label="4. 返回用户数据"];
              c -> d [label="5. 生成 JWT"];
              d -> b [label="6. 返回令牌"];
              b -> a [label="7. 返回登录结果与用户信息"];
            }
            """
        ),
        "图5-2_模拟器发送数据时序图": wrap(
            """
            digraph G {
              graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.65, ranksep=0.6];
              node [shape=box, style="rounded,filled", fontname="Microsoft YaHei", fontsize=13, fillcolor="#f8f9fa", color="#868e96"];
              edge [fontname="Microsoft YaHei", fontsize=12];
              a [label="传感器数据模拟器"];
              b [label="SimulatorWebSocketMiddleware"];
              c [label="SensorMonitoringService"];
              d [label="AlarmService"];
              e [label="SensorDataService / SQL Server"];
              f [label="RealTimeDataService"];
              g [label="SensorDataHub / 前端"];
              a -> b [label="1. WebSocket 发送 JSON 数据"];
              b -> c [label="2. 反序列化并调用 ProcessBatchAsync"];
              c -> d [label="3. 按桥梁阈值执行报警判断"];
              d -> c [label="4. 返回报警结果"];
              c -> e [label="5. 批量保存 SensorData"];
              e -> c [label="6. 返回入库结果"];
              c -> f [label="7. 广播实时数据与报警"];
              f -> g [label="8. SignalR 推送到页面"];
            }
            """
        ),
        "图5-3_报警转养护任务时序图": wrap(
            """
            digraph G {
              graph [rankdir=LR, bgcolor=white, fontname="Microsoft YaHei", fontsize=18, nodesep=0.7, ranksep=0.6];
              node [shape=box, style="rounded,filled", fontname="Microsoft YaHei", fontsize=13, fillcolor="#f8f9fa", color="#868e96"];
              edge [fontname="Microsoft YaHei", fontsize=12];
              a [label="监测工程师"];
              b [label="AlarmController"];
              c [label="MaintenanceTaskController"];
              d [label="MaintenanceTaskService"];
              e [label="SQL Server"];
              a -> b [label="1. 查看并确认报警"];
              b -> e [label="2. 更新 AlarmRecord 状态"];
              a -> c [label="3. 发起 from-alarm 创建任务"];
              c -> d [label="4. 组装任务数据"];
              d -> e [label="5. 保存 MaintenanceTask"];
              e -> d [label="6. 返回任务记录"];
              d -> c [label="7. 返回创建结果"];
              c -> a [label="8. 前端展示任务信息"];
            }
            """
        ),
    }

    for name, dot in diagrams.items():
        render(name, dot)


if __name__ == "__main__":
    main()
