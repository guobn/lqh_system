from __future__ import annotations

import xml.etree.ElementTree as ET
from pathlib import Path


OUT_DIR = Path("thesis_tools") / "drawio_files"

NODE_STYLE = (
    "rounded=1;whiteSpace=wrap;html=1;"
    "fillColor=#ffffff;strokeColor=#000000;fontSize=14;"
)
EDGE_STYLE = (
    "endArrow=block;rounded=1;whiteSpace=wrap;html=1;"
    "strokeColor=#000000;orthogonalLoop=1;jettySize=auto;"
)


class DrawioPage:
    def __init__(self, name: str):
        self.name = name
        self.cells: list[ET.Element] = []
        self.next_id = 2

    def _id(self) -> str:
        value = str(self.next_id)
        self.next_id += 1
        return value

    def node(self, value: str, x: int, y: int, w: int = 180, h: int = 60) -> str:
        node_id = self._id()
        cell = ET.Element(
            "mxCell",
            {
                "id": node_id,
                "value": value,
                "style": NODE_STYLE,
                "vertex": "1",
                "parent": "1",
            },
        )
        ET.SubElement(
            cell,
            "mxGeometry",
            {"x": str(x), "y": str(y), "width": str(w), "height": str(h), "as": "geometry"},
        )
        self.cells.append(cell)
        return node_id

    def edge(self, source: str, target: str, value: str = "") -> str:
        edge_id = self._id()
        cell = ET.Element(
            "mxCell",
            {
                "id": edge_id,
                "value": value,
                "style": EDGE_STYLE,
                "edge": "1",
                "parent": "1",
                "source": source,
                "target": target,
            },
        )
        ET.SubElement(cell, "mxGeometry", {"relative": "1", "as": "geometry"})
        self.cells.append(cell)
        return edge_id

    def build(self) -> ET.ElementTree:
        mxfile = ET.Element("mxfile", {"host": "app.diagrams.net", "agent": "Codex", "version": "26.0.0"})
        diagram = ET.SubElement(mxfile, "diagram", {"id": "diagram-1", "name": self.name})
        model = ET.SubElement(
            diagram,
            "mxGraphModel",
            {
                "dx": "1200",
                "dy": "800",
                "grid": "1",
                "gridSize": "10",
                "guides": "1",
                "tooltips": "1",
                "connect": "1",
                "arrows": "1",
                "fold": "1",
                "page": "1",
                "pageScale": "1",
                "pageWidth": "1600",
                "pageHeight": "1200",
                "math": "0",
                "shadow": "0",
            },
        )
        root = ET.SubElement(model, "root")
        ET.SubElement(root, "mxCell", {"id": "0"})
        ET.SubElement(root, "mxCell", {"id": "1", "parent": "0"})
        for cell in self.cells:
            root.append(cell)
        return ET.ElementTree(mxfile)


def save_page(name: str, builder) -> None:
    page = DrawioPage(name)
    builder(page)
    tree = page.build()
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    path = OUT_DIR / f"{name}.drawio"
    ET.indent(tree, space="  ")
    tree.write(path, encoding="UTF-8", xml_declaration=True)


def make_usecase(page: DrawioPage, actors_left: list[str], actors_right: list[str], usecases: list[str], edges: list[tuple[str, str, str]]):
    ids: dict[str, str] = {}
    for idx, label in enumerate(actors_left):
        ids[label] = page.node(label, 40, 60 + idx * 100, 180, 60)
    for idx, label in enumerate(usecases):
        col = idx % 2
        row = idx // 2
        ids[label] = page.node(label, 360 + col * 240, 60 + row * 100, 200, 60)
    for idx, label in enumerate(actors_right):
        ids[label] = page.node(label, 1040, 60 + idx * 100, 180, 60)
    for src, dst, text in edges:
        page.edge(ids[src], ids[dst], text)


def make_flow(page: DrawioPage, steps: list[str], labels: list[str] | None = None):
    ids = []
    for idx, step in enumerate(steps):
        ids.append(page.node(step, 360, 40 + idx * 100, 360, 60))
    for idx in range(len(ids) - 1):
        page.edge(ids[idx], ids[idx + 1], labels[idx] if labels else "")


def make_two_lane_flow(page: DrawioPage, left_steps: list[str], right_steps: list[str], cross_edges: list[tuple[int, int, str]]):
    left_ids = [page.node(v, 180, 40 + i * 100, 260, 60) for i, v in enumerate(left_steps)]
    right_ids = [page.node(v, 640, 40 + i * 100, 260, 60) for i, v in enumerate(right_steps)]
    for i in range(len(left_ids) - 1):
        page.edge(left_ids[i], left_ids[i + 1], "")
    for i in range(len(right_ids) - 1):
        page.edge(right_ids[i], right_ids[i + 1], "")
    for s, t, text in cross_edges:
        page.edge(left_ids[s], right_ids[t], text)


def make_sequence(page: DrawioPage, participants: list[str], messages: list[tuple[int, int, str]]):
    ids = []
    xs = [80 + i * 220 for i in range(len(participants))]
    for x, p in zip(xs, participants):
        ids.append(page.node(p, x, 40, 180, 60))
    for idx, (src, dst, text) in enumerate(messages):
        y = 180 + idx * 100
        msg_id = page.node(text, min(xs[src], xs[dst]) + 40, y, abs(xs[dst] - xs[src]) + 100 or 180, 40)
        page.edge(ids[src], msg_id, "")
        page.edge(msg_id, ids[dst], "")


def fig_3_1(page: DrawioPage):
    make_usecase(
        page,
        ["系统管理员", "数据监测工程师", "桥梁养护管理员"],
        ["普通操作员", "数据模拟器", "前端客户端"],
        ["登录与权限管理", "桥梁管理", "传感器管理", "数据接入与存储", "实时监测与推送", "历史分析与导出", "报警管理与处置", "任务与维修记录", "工作台与系统支撑"],
        [
            ("系统管理员", "登录与权限管理", "管理"),
            ("系统管理员", "桥梁管理", "维护"),
            ("系统管理员", "传感器管理", "维护"),
            ("系统管理员", "工作台与系统支撑", "查看"),
            ("数据监测工程师", "实时监测与推送", "使用"),
            ("数据监测工程师", "历史分析与导出", "分析"),
            ("数据监测工程师", "报警管理与处置", "研判"),
            ("桥梁养护管理员", "任务与维修记录", "分派"),
            ("桥梁养护管理员", "报警管理与处置", "协同"),
            ("普通操作员", "任务与维修记录", "执行"),
            ("数据模拟器", "数据接入与存储", "发送"),
            ("前端客户端", "实时监测与推送", "订阅"),
        ],
    )


def fig_3_2(page: DrawioPage):
    make_usecase(
        page,
        ["系统管理员"],
        ["普通用户"],
        ["用户注册", "用户登录", "用户管理", "角色分配", "权限控制", "个人信息维护", "密码修改"],
        [
            ("系统管理员", "用户管理", "管理"),
            ("系统管理员", "角色分配", "配置"),
            ("系统管理员", "权限控制", "配置"),
            ("普通用户", "用户注册", "发起"),
            ("普通用户", "用户登录", "认证"),
            ("普通用户", "个人信息维护", "维护"),
            ("普通用户", "密码修改", "修改"),
        ],
    )


def fig_3_3(page: DrawioPage):
    make_usecase(
        page,
        ["系统管理员"],
        ["数据监测工程师"],
        ["桥梁新增", "桥梁查询", "桥梁修改", "桥梁删除", "桥梁统计", "桥梁概览"],
        [
            ("系统管理员", "桥梁新增", "维护"),
            ("系统管理员", "桥梁修改", "维护"),
            ("系统管理员", "桥梁删除", "维护"),
            ("数据监测工程师", "桥梁查询", "查看"),
            ("数据监测工程师", "桥梁统计", "分析"),
            ("数据监测工程师", "桥梁概览", "查看"),
        ],
    )


def fig_3_4(page: DrawioPage):
    make_usecase(
        page,
        ["系统管理员"],
        ["数据监测工程师"],
        ["类型维护", "传感器新增", "传感器编辑", "状态更新", "设备查询", "设备统计"],
        [
            ("系统管理员", "类型维护", "维护"),
            ("系统管理员", "传感器新增", "维护"),
            ("系统管理员", "传感器编辑", "维护"),
            ("系统管理员", "状态更新", "维护"),
            ("数据监测工程师", "设备查询", "查看"),
            ("数据监测工程师", "设备统计", "分析"),
        ],
    )


def fig_3_5(page: DrawioPage):
    make_usecase(
        page,
        ["传感器数据模拟器"],
        ["数据监测工程师"],
        ["建立连接", "发送监测载荷", "解析与识别", "匹配传感器", "存储监测数据", "触发报警判断"],
        [
            ("传感器数据模拟器", "建立连接", "连接"),
            ("传感器数据模拟器", "发送监测载荷", "发送"),
            ("数据监测工程师", "存储监测数据", "追溯"),
            ("数据监测工程师", "触发报警判断", "查看"),
        ],
    )


def fig_3_6(page: DrawioPage):
    make_usecase(
        page,
        ["前端客户端"],
        ["数据监测工程师"],
        ["建立订阅", "选择桥梁", "接收实时数据", "接收报警消息", "刷新图表与状态"],
        [
            ("前端客户端", "建立订阅", "发起"),
            ("前端客户端", "选择桥梁", "筛选"),
            ("数据监测工程师", "接收实时数据", "查看"),
            ("数据监测工程师", "接收报警消息", "查看"),
            ("数据监测工程师", "刷新图表与状态", "使用"),
        ],
    )


def fig_3_7(page: DrawioPage):
    make_usecase(
        page,
        ["数据监测工程师"],
        ["系统管理员"],
        ["条件查询", "统计聚合", "多传感器对比", "AI分析", "继续追问", "导出结果"],
        [
            ("数据监测工程师", "条件查询", "发起"),
            ("数据监测工程师", "统计聚合", "分析"),
            ("数据监测工程师", "多传感器对比", "分析"),
            ("数据监测工程师", "AI分析", "发起"),
            ("数据监测工程师", "继续追问", "会话"),
            ("数据监测工程师", "导出结果", "导出"),
            ("系统管理员", "条件查询", "查看"),
        ],
    )


def fig_3_8(page: DrawioPage):
    make_usecase(
        page,
        ["数据监测工程师"],
        ["桥梁养护管理员"],
        ["报警生成", "报警查询", "报警确认", "报警处置", "创建养护任务", "关闭报警"],
        [
            ("数据监测工程师", "报警查询", "查看"),
            ("数据监测工程师", "报警确认", "确认"),
            ("数据监测工程师", "报警处置", "研判"),
            ("桥梁养护管理员", "创建养护任务", "分派"),
            ("桥梁养护管理员", "关闭报警", "闭环"),
        ],
    )


def fig_3_9(page: DrawioPage):
    make_usecase(
        page,
        ["桥梁养护管理员"],
        ["普通操作员"],
        ["任务创建", "任务分派", "任务跟踪", "维修记录录入", "结果回填", "任务关闭"],
        [
            ("桥梁养护管理员", "任务创建", "创建"),
            ("桥梁养护管理员", "任务分派", "分派"),
            ("桥梁养护管理员", "任务跟踪", "跟踪"),
            ("桥梁养护管理员", "任务关闭", "关闭"),
            ("普通操作员", "维修记录录入", "填报"),
            ("普通操作员", "结果回填", "提交"),
        ],
    )


def fig_3_10(page: DrawioPage):
    make_usecase(
        page,
        ["系统管理员", "数据监测工程师"],
        ["桥梁养护管理员", "普通操作员"],
        ["个人工作台", "统计分析", "桥梁分析记录", "系统日志查看", "我的任务", "我的记录"],
        [
            ("系统管理员", "系统日志查看", "审计"),
            ("系统管理员", "统计分析", "总览"),
            ("数据监测工程师", "统计分析", "分析"),
            ("数据监测工程师", "桥梁分析记录", "维护"),
            ("桥梁养护管理员", "个人工作台", "查看"),
            ("桥梁养护管理员", "我的任务", "查看"),
            ("普通操作员", "个人工作台", "查看"),
            ("普通操作员", "我的记录", "查看"),
        ],
    )


def fig_3_11(page: DrawioPage):
    make_flow(
        page,
        [
            "模拟器生成监测数据",
            "通过 WebSocket /ws 建立连接",
            "中间件接收消息",
            "解析 JSON 载荷",
            "匹配传感器与类型",
            "转换为 SensorData 宽表",
            "写入数据库",
            "触发报警判断",
            "推送实时数据到前端",
        ],
    )


def fig_3_12(page: DrawioPage):
    make_flow(
        page,
        [
            "接收超限监测数据",
            "生成报警记录",
            "推送报警提醒",
            "监测工程师确认与研判",
            "创建处置任务",
            "养护管理员分派任务",
            "操作员执行维修",
            "回填维修记录",
            "关闭报警并形成闭环",
        ],
    )


def fig_4_1(page: DrawioPage):
    ids = {}
    ids["模拟器"] = page.node("传感器数据模拟器", 80, 80, 220, 60)
    ids["前端"] = page.node("前端管理平台\nVue3 + Element Plus + ECharts", 1080, 80, 260, 80)
    ids["API"] = page.node("后端 Web API", 520, 80, 220, 60)
    ids["Hub"] = page.node("SignalR Hub", 800, 80, 180, 60)
    ids["Service"] = page.node("业务服务层", 520, 220, 220, 60)
    ids["DB"] = page.node("SQL Server 数据库", 520, 360, 220, 60)
    ids["AI"] = page.node("AI 模型服务", 800, 220, 180, 60)
    page.edge(ids["模拟器"], ids["API"], "发送监测数据")
    page.edge(ids["前端"], ids["API"], "REST 请求")
    page.edge(ids["API"], ids["Hub"], "广播")
    page.edge(ids["Hub"], ids["前端"], "实时推送")
    page.edge(ids["API"], ids["Service"], "调用")
    page.edge(ids["Service"], ids["DB"], "读写")
    page.edge(ids["Service"], ids["AI"], "分析调用")
    page.edge(ids["AI"], ids["API"], "返回结果")


def fig_4_2(page: DrawioPage):
    page.node("展示层\nDashboard / Realtime / History / Alarm / Task / Log", 260, 40, 700, 80)
    page.node("接口与通信层\nController / SignalR Hub / WebSocket Middleware", 260, 180, 700, 80)
    page.node("业务服务层\n用户 / 桥梁 / 传感器 / 历史分析 / 报警 / 任务 / 日志 / AI", 260, 320, 700, 80)
    page.node("数据持久层\nEntity / DbContext / SQL Server", 260, 460, 700, 80)
    for i in range(2, 5):
        page.edge(str(i), str(i + 1), "依赖")


def fig_4_3(page: DrawioPage):
    make_flow(
        page,
        [
            "模拟器发送监测数据",
            "WebSocket 中间件接收",
            "反序列化载荷",
            "匹配桥梁与传感器",
            "调用监测处理服务",
            "写入监测数据",
            "执行报警判断",
            "推送到前端页面",
        ],
    )


def fig_4_4(page: DrawioPage):
    make_flow(
        page,
        [
            "用户选择桥梁/传感器/时间范围",
            "前端发送分析请求",
            "后端查询历史数据",
            "执行统计聚合与对比",
            "组织 AI 分析上下文",
            "调用模型服务",
            "返回分析结果",
            "展示并支持导出",
        ],
    )


def fig_4_5(page: DrawioPage):
    ids = {}
    ids["用户"] = page.node("用户", 60, 40, 160, 60)
    ids["角色"] = page.node("角色", 320, 40, 160, 60)
    ids["权限"] = page.node("权限", 580, 40, 160, 60)
    ids["桥梁"] = page.node("桥梁", 60, 180, 160, 60)
    ids["传感器类型"] = page.node("传感器类型", 320, 180, 160, 60)
    ids["传感器"] = page.node("传感器", 580, 180, 160, 60)
    ids["监测数据"] = page.node("监测数据", 840, 180, 160, 60)
    ids["报警记录"] = page.node("报警记录", 320, 320, 160, 60)
    ids["养护任务"] = page.node("养护任务", 580, 320, 160, 60)
    ids["维修记录"] = page.node("维修记录", 840, 320, 160, 60)
    ids["分析记录"] = page.node("桥梁分析记录", 60, 320, 180, 60)
    for s, t, v in [
        ("用户", "角色", "多对多"),
        ("角色", "权限", "多对多"),
        ("桥梁", "传感器", "一对多"),
        ("传感器类型", "传感器", "一对多"),
        ("传感器", "监测数据", "一对多"),
        ("桥梁", "报警记录", "一对多"),
        ("桥梁", "养护任务", "一对多"),
        ("养护任务", "维修记录", "一对多"),
        ("桥梁", "分析记录", "一对多"),
        ("传感器", "报警记录", "关联"),
    ]:
        page.edge(ids[s], ids[t], v)


def fig_4_6(page: DrawioPage):
    ids = {}
    ids["LoginController"] = page.node("LoginController", 60, 40, 180, 60)
    ids["BridgeController"] = page.node("BridgeController", 300, 40, 180, 60)
    ids["AlarmController"] = page.node("AlarmController", 540, 40, 180, 60)
    ids["HistoryDataController"] = page.node("HistoryDataController", 780, 40, 200, 60)
    ids["UserService"] = page.node("UserService", 60, 180, 180, 60)
    ids["BridgeService"] = page.node("BridgeService", 300, 180, 180, 60)
    ids["AlarmService"] = page.node("AlarmService", 540, 180, 180, 60)
    ids["HistoryDataService"] = page.node("HistoryDataService", 780, 180, 200, 60)
    ids["Entity层"] = page.node("Entity / DbContext / Repository", 360, 320, 320, 60)
    for s, t in [
        ("LoginController", "UserService"),
        ("BridgeController", "BridgeService"),
        ("AlarmController", "AlarmService"),
        ("HistoryDataController", "HistoryDataService"),
        ("UserService", "Entity层"),
        ("BridgeService", "Entity层"),
        ("AlarmService", "Entity层"),
        ("HistoryDataService", "Entity层"),
    ]:
        page.edge(ids[s], ids[t], "调用")


def fig_4_7(page: DrawioPage):
    make_flow(
        page,
        [
            "监测数据超限",
            "系统生成报警",
            "监测工程师确认",
            "研判处置需求",
            "养护管理员创建并分派任务",
            "操作员执行维修",
            "填报维修记录",
            "回写处理结果",
            "报警关闭并形成闭环",
        ],
    )


def fig_5_1(page: DrawioPage):
    make_sequence(
        page,
        ["前端页面", "LoginController", "UserService", "JwtService", "数据库"],
        [
            (0, 1, "提交用户名和密码"),
            (1, 2, "校验用户信息"),
            (2, 4, "查询用户"),
            (4, 2, "返回用户记录"),
            (2, 3, "生成 JWT"),
            (3, 1, "返回令牌"),
            (1, 0, "登录成功响应"),
        ],
    )


def fig_5_2(page: DrawioPage):
    make_sequence(
        page,
        ["数据模拟器", "接入中间件", "监测处理服务", "数据库", "报警服务", "实时推送服务", "前端页面"],
        [
            (0, 1, "发送 JSON 监测数据"),
            (1, 2, "转交处理"),
            (2, 3, "写入监测数据"),
            (3, 2, "返回写入结果"),
            (2, 4, "触发报警判断"),
            (4, 2, "返回报警结果"),
            (2, 5, "广播实时数据"),
            (5, 6, "页面刷新"),
        ],
    )


def fig_5_3(page: DrawioPage):
    make_sequence(
        page,
        ["前端页面", "AlarmController", "AlarmService", "MaintenanceTaskController", "MaintenanceTaskService", "数据库"],
        [
            (0, 1, "发起报警确认/转任务"),
            (1, 2, "查询并校验报警"),
            (2, 5, "读取报警记录"),
            (5, 2, "返回报警数据"),
            (2, 3, "创建养护任务请求"),
            (3, 4, "生成任务"),
            (4, 5, "写入任务记录"),
            (5, 4, "返回任务标识"),
            (4, 3, "返回创建结果"),
            (3, 0, "任务创建成功"),
        ],
    )


def main() -> None:
    figures = {
        "图3-1_系统总体用例图": fig_3_1,
        "图3-2_用户与权限管理用例图": fig_3_2,
        "图3-3_桥梁信息管理用例图": fig_3_3,
        "图3-4_传感器与类型管理用例图": fig_3_4,
        "图3-5_监测数据接入与存储用例图": fig_3_5,
        "图3-6_实时监测与订阅推送用例图": fig_3_6,
        "图3-7_历史数据分析与导出用例图": fig_3_7,
        "图3-8_报警管理与处置用例图": fig_3_8,
        "图3-9_维护任务与维修记录用例图": fig_3_9,
        "图3-10_工作台统计与系统支撑用例图": fig_3_10,
        "图3-11_传感器数据模拟器驱动的数据接入流程图": fig_3_11,
        "图3-12_报警处置业务流程图": fig_3_12,
        "图4-1_系统总体架构图": fig_4_1,
        "图4-2_系统分层模块图": fig_4_2,
        "图4-3_模拟监测数据接入与处理流程图": fig_4_3,
        "图4-4_历史数据分析与导出流程图": fig_4_4,
        "图4-5_系统核心实体关系图": fig_4_5,
        "图4-6_系统核心类图": fig_4_6,
        "图4-7_报警处置与养护闭环流程图": fig_4_7,
        "图5-1_登录认证时序图": fig_5_1,
        "图5-2_模拟器发送数据时序图": fig_5_2,
        "图5-3_报警转养护任务时序图": fig_5_3,
    }
    for name, builder in figures.items():
        save_page(name, builder)
    print(f"generated {len(figures)} drawio files in {OUT_DIR}")


if __name__ == "__main__":
    main()
