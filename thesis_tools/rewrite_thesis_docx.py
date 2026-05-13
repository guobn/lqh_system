from pathlib import Path

from docx import Document
from docx.oxml import OxmlElement
from docx.shared import Inches, Pt
from docx.text.paragraph import Paragraph
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT


DOCX_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文.docx"
FALLBACK_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文_重写中.docx"
FIG_DIR = Path("毕业论文") / "图件"


def delete_paragraph(paragraph: Paragraph) -> None:
    p = paragraph._element
    p.getparent().remove(p)
    paragraph._p = paragraph._element = None


def insert_paragraph_before(paragraph: Paragraph, text: str = "", style: str | None = None) -> Paragraph:
    new_p = OxmlElement("w:p")
    paragraph._p.addprevious(new_p)
    new_para = Paragraph(new_p, paragraph._parent)
    if style:
        new_para.style = style
    if text:
        new_para.add_run(text)
    return new_para


def add_body_paragraph(anchor: Paragraph, text: str) -> Paragraph:
    p = insert_paragraph_before(anchor, text, "Normal")
    p.paragraph_format.first_line_indent = Pt(24)
    p.paragraph_format.space_after = Pt(0)
    return p


def add_heading(anchor: Paragraph, text: str, level: int) -> Paragraph:
    return insert_paragraph_before(anchor, text, f"Heading {level}")


def add_caption(anchor: Paragraph, text: str) -> Paragraph:
    p = insert_paragraph_before(anchor, text, "Normal")
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    return p


def add_table(anchor: Paragraph, doc: Document, headers: list[str], rows: list[list[str]], style: str = "Table Grid"):
    table = doc.add_table(rows=1, cols=len(headers))
    table.style = style
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    hdr = table.rows[0].cells
    for i, h in enumerate(headers):
        hdr[i].text = h
        hdr[i].vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        for p in hdr[i].paragraphs:
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            for r in p.runs:
                r.bold = True
                r.font.size = Pt(10)
    for row in rows:
        cells = table.add_row().cells
        for i, val in enumerate(row):
            cells[i].text = str(val)
            cells[i].vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
            for p in cells[i].paragraphs:
                if i in (1, 2, 3):
                    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                for r in p.runs:
                    r.font.size = Pt(9)
    anchor._p.addprevious(table._tbl)
    return table


def add_figure(anchor: Paragraph, filename: str, caption: str, width_inches: float = 6.0) -> None:
    p = insert_paragraph_before(anchor, "", "Normal")
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Pt(0)
    run = p.add_run()
    run.add_picture(str(FIG_DIR / filename), width=Inches(width_inches))
    add_caption(anchor, caption)


def find_paragraph(doc: Document, text: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip() == text:
            return p
    raise ValueError(f"Paragraph not found: {text}")


def replace_paragraph_start(doc: Document, old_start: str, new_text: str, required: bool = True) -> None:
    for p in doc.paragraphs:
        if p.text.strip().startswith(old_start):
            p.text = new_text
            return
    if required:
        raise ValueError(f"Paragraph starting with '{old_start}' not found")


def build_chapters(doc: Document) -> None:
    paragraphs = list(doc.paragraphs)
    start_index = next(i for i, p in enumerate(paragraphs) if p.text.strip() == "第3章 系统需求分析")
    end_index = next(i for i, p in enumerate(paragraphs) if p.text.strip() == "第6章 系统测试")

    anchor = paragraphs[end_index]
    for p in paragraphs[start_index:end_index]:
        delete_paragraph(p)

    add_heading(anchor, "第3章 系统需求分析", 1)
    add_body_paragraph(anchor, "本章以当前实际项目实现为依据，对桥梁振动数据管理服务器的业务边界、参与者和功能需求进行重新梳理。系统的数据来源统一定义为传感器数据模拟器生成模拟监测数据，并发送至后端接入链路，后端在接收数据后完成解析、入库、实时推送、报警判断以及后续历史分析验证。论文中的需求描述不再扩展未在项目中实现的真实采集端、现场网关或外部采集终端。")

    add_heading(anchor, "3.1 系统目标与业务边界", 2)
    add_body_paragraph(anchor, "从实际实现看，系统主体由前端管理平台、ASP.NET Core Web API 后端、SQL Server 数据库以及传感器数据模拟器四部分组成。前端负责仪表盘、实时监测、历史分析、报警管理、养护任务、维修记录、桥梁概览、我的工作台、联动统计和系统日志等页面展示；后端负责身份认证、业务校验、数据存储、报警判断、实时广播和日志记录；数据库负责保存桥梁、传感器、监测数据、报警、养护和用户权限等业务数据；传感器数据模拟器仅作为毕业设计环境下的数据驱动组件，用于持续生成多类型模拟监测值并验证系统的接入和处理能力。")
    add_body_paragraph(anchor, "因此，本系统的业务边界可以概括为“模拟数据接入—监测展示—报警处置—运维闭环—历史分析”。论文中凡涉及监测数据来源的描述，均以模拟器驱动的业务流程为准；凡涉及管理、分析和处置的描述，均以当前项目中的控制器、服务层、前端页面和实体模型为准。")

    add_heading(anchor, "3.2 系统参与者分析", 2)
    add_body_paragraph(anchor, "结合项目的角色控制、前端页面划分和实际数据流向，系统的主要参与者包括六类：系统管理员、监测工程师、维护工程师、普通操作员、传感器数据模拟器以及实时监测客户端。系统管理员侧重用户、角色、桥梁、传感器和系统运行支撑信息的维护；监测工程师侧重实时监测、历史分析、报警确认、桥梁分析和联动统计；维护工程师侧重报警处置、养护任务执行和维修记录录入；普通操作员主要参与基础浏览和维修记录配合录入；传感器数据模拟器负责向后端持续发送模拟监测数据；实时监测客户端通过 SignalR 订阅并接收实时数据与报警推送。")
    add_figure(anchor, "图3-1_系统总体用例图.png", "图3-1 系统总体用例图", 6.1)

    add_heading(anchor, "3.3 功能需求分析", 2)

    add_heading(anchor, "3.3.1 用户认证与权限管理需求", 3)
    add_body_paragraph(anchor, "项目后端通过 LoginController 和 UserController 实现用户注册、登录、获取当前用户信息、刷新令牌、退出登录、用户管理、角色分配以及密码修改等能力，并在 Program.cs 中配置 JWT 认证与基于角色的授权策略。前端对应提供 Login、Register 和 Settings 页面，同时在路由守卫中根据用户角色控制维护任务、维修记录和系统日志等页面的访问范围。因此，本模块的需求不仅是完成登录操作本身，更是建立一套覆盖令牌签发、身份识别、角色授权和个人信息维护的统一权限体系。")
    add_figure(anchor, "图3-2_用户与权限管理用例图.png", "图3-2 用户与权限管理用例图", 5.8)

    add_heading(anchor, "3.3.2 桥梁信息管理需求", 3)
    add_body_paragraph(anchor, "BridgeController 提供桥梁列表、详情、传感器列表、桥梁统计、桥梁概览、新增、更新、删除和搜索等接口。结合 Bridge 实体中的结构参数、阈值参数以及前端 BridgeOverview 页面可以看出，桥梁不仅是档案信息对象，还是传感器归属、报警阈值判断和桥梁分析记录的业务主对象。因此，系统需要支持桥梁基础信息和监测阈值参数的统一维护，并能够为后续实时监测、历史分析和报警处理提供桥梁维度的数据视图。")
    add_figure(anchor, "图3-3_桥梁信息管理用例图.png", "图3-3 桥梁信息管理用例图", 5.8)

    add_heading(anchor, "3.3.3 传感器与类型管理需求", 3)
    add_body_paragraph(anchor, "SensorTypeController 和 SensorController 共同实现传感器类型维护、传感器新增与编辑、状态更新、传感器树查询、按桥梁查询传感器以及设备统计等能力。项目中的 SensorType、Sensor 实体以及前端实时监测和历史分析页面均依赖这些基础档案，因此本模块需要支持对传感器编号、所属桥梁、类型、安装位置、量程范围、采样频率和运行状态等信息的维护，并为模拟器数据匹配提供可查询的传感器编码集合。")
    add_figure(anchor, "图3-4_传感器与类型管理用例图.png", "图3-4 传感器与类型管理用例图", 5.8)

    add_heading(anchor, "3.3.4 监测数据接入与存储需求", 3)
    add_body_paragraph(anchor, "根据 SimulatorWebSocketMiddleware 与 SensorMonitoringService 的实际实现，监测数据接入链路并不是一个抽象的“采集端”接口，而是由传感器数据模拟器通过 WebSocket `/ws` 将 JSON 监测载荷发送至后端。中间件在收到消息后对数组、对象或 `data` 集合形式的载荷进行反序列化，再调用 SensorMonitoringService 按传感器编码匹配系统中的传感器档案，并将温度、湿度、风速、压力、振动、位移、应变、交通等不同类型的模拟数据转换为 SensorData 宽表结构。")
    add_body_paragraph(anchor, "该模块的需求包含三层含义：第一，系统要能够稳定接收模拟器批量发送的监测数据；第二，系统要能够依据传感器类型完成统一的数据结构映射与存储；第三，系统要能够在入库前后保留必要的业务处理信息，例如无法匹配的传感器编码、采样窗口控制、监测日志写入和后续报警判断触发。项目中 SensorMonitoringService 对普通数据按一分钟采样窗口写库，对触发报警的数据直接保留，这一策略也是论文需求分析中需要体现的实际实现细节。")
    add_figure(anchor, "图3-5_监测数据接入与存储用例图.png", "图3-5 监测数据接入与存储用例图", 5.8)
    add_figure(anchor, "图3-11_传感器数据模拟器驱动的数据接入流程图.png", "图3-11 传感器数据模拟器驱动的数据接入流程图", 5.6)

    add_heading(anchor, "3.3.5 实时监测与订阅推送需求", 3)
    add_body_paragraph(anchor, "项目通过 SignalR 实现实时监测推送：后端在 Program.cs 中注册 SensorDataHub，并映射 `/sensorhub` 端点；前端 RealtimeMonitor 页面使用 SignalR 客户端建立长连接；客户端可按桥梁加入或离开订阅分组；RealTimeDataService 在接收到新的实时监测数据或报警信息后负责广播。由此可见，本模块的需求不仅是“看见新数据”，还包括订阅连接建立、按桥梁分组推送、前端状态自动刷新以及报警事件的同步到达。")
    add_figure(anchor, "图3-6_实时监测与订阅推送用例图.png", "图3-6 实时监测与订阅推送用例图", 5.8)

    add_heading(anchor, "3.3.6 历史数据分析与导出需求", 3)
    add_body_paragraph(anchor, "HistoryDataController 提供分页查询、聚合分析、统计分析、多传感器对比以及 CSV、Excel 导出等接口，前端 HistoryAnalysis 页面利用这些接口配合 ECharts 实现趋势分析和多序列对比。因此，系统需要支持按桥梁、传感器和时间范围对历史数据进行检索，支持最大值、最小值、平均值等统计指标计算，并支持将分析结果导出，以满足监测人员对数据回溯、比对和离线处理的需求。")
    add_figure(anchor, "图3-7_历史数据分析与导出用例图.png", "图3-7 历史数据分析与导出用例图", 5.8)

    add_heading(anchor, "3.3.7 报警管理与处置需求", 3)
    add_body_paragraph(anchor, "报警功能在项目中由 AlarmService、AlarmController 以及实时推送链路共同完成。SensorMonitoringService 在处理每批模拟监测数据时调用 `_alarmService.CheckAndGenerateAlarmsAsync`，根据桥梁阈值判断是否生成报警；AlarmController 提供报警查询、详情、统计、最新报警、手工创建、确认、批量确认、解决和删除等接口；前端 AlarmManagement 页面承担报警处置入口。基于这一实现，本模块需要满足自动报警生成、报警记录持久化、报警状态流转和报警信息可视化管理等需求。")
    add_body_paragraph(anchor, "此外，报警需求还必须体现处置闭环。项目中既有报警确认与解决状态的更新逻辑，也有从报警直接创建养护任务的接口，因此报警模块不是孤立的提示模块，而是连接实时监测与运维处置的业务中枢。")
    add_figure(anchor, "图3-8_报警管理与处置用例图.png", "图3-8 报警管理与处置用例图", 5.8)
    add_figure(anchor, "图3-12_报警处置业务流程图.png", "图3-12 报警处置业务流程图", 5.6)

    add_heading(anchor, "3.3.8 维护任务与维修记录需求", 3)
    add_body_paragraph(anchor, "MaintenanceTaskController 与 MaintenanceRecordController 共同实现了养护任务和维修记录的管理。其中养护任务支持列表、详情、新增、更新、状态修改、删除以及根据报警创建任务；维修记录支持列表、详情、新增、更新和删除。配合前端 MaintenanceTaskManagement、MaintenanceRecordManagement 与 MyWorkspace 页面，系统能够形成“报警触发—任务下发—维修执行—记录回填”的完整闭环。因此，本模块需要同时满足任务派发、任务状态跟踪和维修执行留痕三项需求。")
    add_figure(anchor, "图3-9_维护任务与维修记录用例图.png", "图3-9 维护任务与维修记录用例图", 5.8)

    add_heading(anchor, "3.3.9 工作台、统计分析与系统日志需求", 3)
    add_body_paragraph(anchor, "除核心监测与处置流程外，项目还实现了若干支撑性业务模块。UserController 中的 `me`、`me/tasks`、`me/records` 接口为 MyWorkspace 页面提供个人资料、我的任务和我的记录数据； StatisticsController 提供报警与任务联动统计； BridgeAnalysisController 提供分析类型查询、分析记录增删改查和按桥梁查询； SystemLogController 提供系统日志列表和详情。这些模块虽然不直接参与实时监测数据接入，但构成了系统的管理支撑面，负责个人工作组织、统计决策支撑、桥梁分析沉淀以及审计追踪。")
    add_figure(anchor, "图3-10_工作台统计与系统支撑用例图.png", "图3-10 工作台、统计与系统支撑用例图", 5.8)

    add_heading(anchor, "3.4 非功能性需求分析", 2)
    add_body_paragraph(anchor, "在性能方面，系统既要保证桥梁、传感器、报警和历史分析等常规接口的稳定响应，也要保证模拟器持续发送数据时实时监测页面仍能获得较低延迟的推送体验。项目中使用分页查询、基于传感器和时间字段的索引、批量入库以及 SignalR 广播等方式支撑这一目标。")
    add_body_paragraph(anchor, "在安全方面，系统通过 JWT 令牌、基于角色的授权、用户密码哈希存储以及前端路由鉴权实现基础访问控制；在运维方面，通过 SystemLog 记录关键用户操作，通过实体与服务分层控制业务边界。")
    add_body_paragraph(anchor, "在可维护性与可扩展性方面，项目按照控制器、服务、实体和实时通信组件分层组织代码，监测数据采用统一宽表建模，前端按页面和 API 模块拆分职责，这使系统能够在后续继续扩展新的传感器类型、桥梁分析方法或更多运维统计能力。")

    add_heading(anchor, "3.5 本章小结", 2)
    add_body_paragraph(anchor, "本章严格依据当前项目实现，对系统目标、业务边界、参与者和九组核心功能需求进行了重新梳理。与原有描述相比，重写后的需求分析明确了系统的数据来源仅为传感器数据模拟器，并把监测数据接入、实时推送、报警处置、维护闭环以及工作台支撑等实际已实现能力完整纳入需求范围，为后续系统概要设计与详细设计提供了准确依据。")

    add_heading(anchor, "第4章 系统概要设计", 1)
    add_body_paragraph(anchor, "在需求分析明确之后，需要将各项业务能力进一步落实为系统架构、模块划分、接口通信和静态结构设计。本章以当前代码结构和运行链路为依据，对桥梁振动数据管理服务器的总体架构、模块组织、核心通信关系和数据库实体关系进行说明，其中数据库字段级细节不再逐表重写，而重点突出与项目实现直接相关的实体关系和模块协作方式。")

    add_heading(anchor, "4.1 系统总体架构设计", 2)
    add_body_paragraph(anchor, "系统采用前后端分离架构，整体上由传感器数据模拟器、前端管理平台、后端 Web API、SignalR Hub 和 SQL Server 数据库构成。与一般管理系统不同，本项目除了常规 REST 接口外，还包含模拟器到后端的 WebSocket 接入链路，以及后端到前端的 SignalR 实时广播链路。数据在架构中的总体流向为：传感器数据模拟器向后端发送模拟监测数据；后端完成数据解析、业务处理、入库和报警判断；实时结果通过 SignalR 推送到前端；用户通过前端页面再执行查询、确认、分析和运维处置操作。")
    add_figure(anchor, "图4-1_系统总体架构图.png", "图4-1 系统总体架构图", 6.3)

    add_heading(anchor, "4.2 系统分层与模块设计", 2)
    add_body_paragraph(anchor, "从代码组织看，系统可划分为前端展示层、接口与通信层、业务服务层和数据持久层四个层次。前端展示层对应 Vue 页面与 API 调用模块；接口与通信层对应各类 Controller、SignalR Hub 以及模拟器 WebSocket 中间件；业务服务层对应桥梁、传感器、历史数据、报警、维护、统计、日志和实时监测等服务；数据持久层则由实体模型、DbContext 和 SQL Server 构成。这样的分层使管理接口、实时推送和模拟器接入可以共享统一的领域模型与业务规则，同时又保持各层职责清晰。")
    add_figure(anchor, "图4-2_系统分层模块图.png", "图4-2 系统分层模块图", 6.0)

    add_heading(anchor, "4.3 接口与通信设计", 2)
    add_body_paragraph(anchor, "系统存在两类核心通信方式。第一类是面向前端管理平台的 RESTful API，负责登录注册、桥梁与传感器维护、历史数据查询、报警管理、任务记录维护、桥梁分析、统计查询和日志查看。第二类是实时与接入通信链路，其中模拟器通过 WebSocket `/ws` 向后端发送模拟监测数据，前端通过 SignalR `/sensorhub` 接收后端推送的实时监测数据与报警信息。")
    add_body_paragraph(anchor, "这种双通道设计使系统既能覆盖管理类业务的请求—响应模式，又能覆盖监测类业务的持续数据流模式。对论文而言，必须明确模拟器并不是通过一个虚构的采集端进入系统，而是直接接入后端 WebSocket 中间件；前端也并不是主动轮询每一条新数据，而是通过 SignalR 订阅服务端广播。")
    add_figure(anchor, "图4-3_模拟监测数据接入与处理流程图.png", "图4-3 模拟监测数据接入与处理流程图", 5.6)
    add_figure(anchor, "图4-4_历史数据分析与导出流程图.png", "图4-4 历史数据分析与导出流程图", 5.5)

    add_heading(anchor, "4.4 数据库设计", 2)
    add_body_paragraph(anchor, "数据库设计围绕系统的实际业务对象展开，既要支持用户认证、桥梁与传感器档案管理，又要支撑模拟监测数据接入、报警判断、维护处置、桥梁分析和系统日志记录。根据当前项目中的实体模型和数据库脚本，系统核心数据表主要包括 User、Role、Permission、UserRole、RolePermission、Bridge、SensorType、Sensor、SensorData、AnalysisType、BridgeAnalysisData、AlarmRecord、MaintenanceTask、MaintenanceRecord 和 SystemLog。")
    add_body_paragraph(anchor, "在设计思路上，用户权限数据、桥梁设备数据、监测数据和运维数据分别按对象职责建模；各实体之间通过主键、外键和必要索引建立关联；其中 SensorData 采用宽表结构统一保存多类型监测值，以适应温度、湿度、风速、振动、位移、应变和交通等异构数据的统一接入。")
    add_heading(anchor, "4.4.1 核心实体关系", 3)
    add_body_paragraph(anchor, "系统中的主要实体关系如下：用户与角色为多对多关系，通过 UserRole 关联；角色与权限为多对多关系，通过 RolePermission 关联；桥梁与传感器为一对多关系，一座桥梁可挂接多个传感器；传感器与传感器数据为一对多关系，一个传感器对应多条历史监测记录；桥梁与报警记录、养护任务、桥梁分析数据之间也均为一对多关系；养护任务与维修记录之间为一对多关系。上述关系共同支撑了从用户登录、桥梁管理到监测、报警和维护闭环的完整业务流程。")
    add_figure(anchor, "图4-5_ER图.png", "图4-5 系统核心实体关系图", 6.3)
    add_heading(anchor, "4.4.2 用户与权限相关表设计", 3)
    add_body_paragraph(anchor, "用户与权限模块对应系统的认证与授权基础。为满足用户登录、角色分配和接口授权控制等需求，数据库中设计了用户表、角色表、权限表及两张关联表。各表的关键结构如下。")
    add_body_paragraph(anchor, "（1）用户表（User）。用户表用于保存系统登录账号的基础资料，是认证流程的起点，也是后续角色分配、个人信息维护、系统日志记录和工作台数据关联的基础。系统中的注册、登录、获取当前用户信息和修改密码等功能都直接依赖该表。")
    add_caption(anchor, "表4-1 用户表（User）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["UserId", "INT", "PK", "否", "用户主键，自增"],
        ["Username", "NVARCHAR(50)", "UK", "否", "登录用户名，唯一"],
        ["PasswordHash", "NVARCHAR(255)", "-", "否", "密码哈希值"],
        ["FullName", "NVARCHAR(100)", "-", "是", "用户姓名"],
        ["Email", "NVARCHAR(100)", "-", "是", "电子邮箱"],
        ["Phone", "NVARCHAR(20)", "-", "是", "联系电话"],
        ["IsActive", "BIT", "-", "否", "是否启用"],
        ["CreatedAt", "DATETIME", "-", "否", "创建时间"],
        ["LastLoginAt", "DATETIME", "-", "是", "最后登录时间"],
    ])
    add_body_paragraph(anchor, "用户表中的 Username 字段用于唯一标识登录账号，PasswordHash 字段用于保存经过哈希处理后的密码摘要，IsActive 字段用于控制账号是否可继续访问系统，这些字段共同支撑了项目中的 JWT 认证与用户状态管理逻辑。")
    add_body_paragraph(anchor, "（2）角色表（Role）。角色表用于表示系统中的职责划分，如系统管理员、监测工程师和维护相关角色。它的作用是将“用户身份”与“权限范围”解耦，使系统可以通过统一角色配置控制不同页面和接口的访问范围。")
    add_caption(anchor, "表4-2 角色表（Role）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["RoleId", "INT", "PK", "否", "角色主键，自增"],
        ["RoleName", "NVARCHAR(50)", "UK", "否", "角色名称"],
        ["Description", "NVARCHAR(200)", "-", "是", "角色说明"],
    ])
    add_body_paragraph(anchor, "在当前项目中，角色信息会在登录成功后写入令牌声明，并进一步用于前端路由守卫和后端 `[Authorize]` 授权判断，因此角色表是系统权限控制体系中的核心支撑表。")
    add_body_paragraph(anchor, "（3）权限表（Permission）。权限表用于描述系统可授予的最小操作能力，例如查看仪表盘、查看实时数据、管理报警和管理养护任务等。通过权限表可以把系统功能拆分为更细粒度的操作单元，从而提高授权配置的灵活性。")
    add_caption(anchor, "表4-3 权限表（Permission）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["PermissionId", "INT", "PK", "否", "权限主键，自增"],
        ["PermissionName", "NVARCHAR(100)", "UK", "否", "权限名称"],
        ["Description", "NVARCHAR(200)", "-", "是", "权限说明"],
    ])
    add_body_paragraph(anchor, "虽然当前项目在访问控制上以角色为主，但权限表仍然为系统后续细粒度授权预留了扩展空间，使角色—权限映射能够在后续版本中继续细化。")
    add_body_paragraph(anchor, "（4）用户角色关联表（UserRole）。由于一个用户可能同时承担多个职责，因此系统不能简单在用户表中保留单一角色字段，而是通过用户角色关联表维护多对多关系。该表主要用于记录某个用户拥有哪些角色。")
    add_caption(anchor, "表4-4 用户角色关联表（UserRole）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["UserRoleId", "INT", "PK", "否", "关联主键，自增"],
        ["UserId", "INT", "FK", "否", "关联用户表 User"],
        ["RoleId", "INT", "FK", "否", "关联角色表 Role"],
    ])
    add_body_paragraph(anchor, "该表的存在使 UserController 和 UserService 可以完成角色分配、角色更新和角色查询等功能，也使系统能够支持同一账号拥有多重业务身份。")
    add_body_paragraph(anchor, "（5）角色权限关联表（RolePermission）。角色权限关联表用于建立角色与权限之间的对应关系，使系统能够通过角色统一组合多项操作权限。该表在整体授权模型中承担桥接作用。")
    add_caption(anchor, "表4-5 角色权限关联表（RolePermission）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["RolePermissionId", "INT", "PK", "否", "关联主键，自增"],
        ["RoleId", "INT", "FK", "否", "关联角色表 Role"],
        ["PermissionId", "INT", "FK", "否", "关联权限表 Permission"],
    ])
    add_body_paragraph(anchor, "通过该表，系统可以在保持角色数量相对稳定的前提下灵活调整权限分配方案，这对于毕业设计后续功能扩展具有较好的可维护性。")
    add_heading(anchor, "4.4.3 桥梁与传感器相关表设计", 3)
    add_body_paragraph(anchor, "桥梁与传感器模块是系统监测业务的基础数据层。桥梁表保存桥梁基本资料、结构参数和监测阈值；传感器类型表定义支持的数据类型；传感器表保存实际设备实例及其与桥梁的关联关系。")
    add_body_paragraph(anchor, "（6）桥梁表（Bridge）。桥梁表是整个监测业务的主实体，用于保存被监测桥梁的基础档案、结构参数和各类监测阈值。系统中的桥梁概览、报警判断、实时监测归属和桥梁分析等功能均围绕该表展开。")
    add_caption(anchor, "表4-6 桥梁表（Bridge）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["BridgeId", "INT", "PK", "否", "桥梁主键，自增"],
        ["BridgeName", "NVARCHAR(100)", "-", "否", "桥梁名称"],
        ["Location", "NVARCHAR(200)", "-", "是", "桥梁位置"],
        ["BridgeType", "NVARCHAR(50)", "-", "是", "桥梁类型"],
        ["ConstructionYear", "INT", "-", "是", "建造年份"],
        ["Description", "NVARCHAR(500)", "-", "是", "桥梁描述"],
        ["CreatedAt", "DATETIME", "-", "否", "创建时间"],
        ["UpdatedAt", "DATETIME", "-", "是", "更新时间"],
        ["Length", "DECIMAL(10,2)", "-", "否", "桥长（m）"],
        ["Width", "DECIMAL(10,2)", "-", "否", "桥宽（m）"],
        ["NaturalFrequency", "DECIMAL(10,3)", "-", "否", "自振频率（Hz）"],
        ["DampingRatio", "DECIMAL(10,4)", "-", "否", "阻尼比"],
        ["ThermalExpansion", "DECIMAL(20,10)", "-", "否", "热膨胀系数"],
        ["RoughnessCoeff", "DECIMAL(10,4)", "-", "否", "路面粗糙度"],
        ["MaxDisplacement", "DECIMAL(10,2)", "-", "否", "最大允许位移"],
        ["MaxStrain", "DECIMAL(10,2)", "-", "否", "最大允许应变"],
        ["FrequencyLowerBound", "DECIMAL(10,3)", "-", "否", "频率下限"],
        ["FrequencyUpperBound", "DECIMAL(10,3)", "-", "否", "频率上限"],
        ["MaxAcceleration", "DECIMAL(10,3)", "-", "否", "最大允许加速度"],
        ["MinTemperature", "DECIMAL(10,2)", "-", "否", "最低允许温度"],
        ["MaxTemperature", "DECIMAL(10,2)", "-", "否", "最高允许温度"],
        ["MinHumidity", "DECIMAL(10,2)", "-", "否", "最低允许湿度"],
        ["MaxHumidity", "DECIMAL(10,2)", "-", "否", "最高允许湿度"],
        ["MaxWindSpeed", "DECIMAL(10,2)", "-", "否", "最大允许风速"],
        ["MaxVehicleCount", "INT", "-", "否", "最大车流量"],
        ["MaxAvgSpeed", "DECIMAL(10,2)", "-", "否", "最大平均车速"],
        ["MaxTrafficIntensity", "INT", "-", "否", "最大交通强度"],
    ])
    add_body_paragraph(anchor, "桥梁表之所以包含较多阈值字段，是因为项目中的 AlarmService 在进行超限判断时需要直接读取桥梁对应的温度、湿度、风速、位移、应变和交通阈值。如果将这些阈值拆散存储，会增加运行时的查询复杂度和业务处理成本。")
    add_body_paragraph(anchor, "（7）传感器类型表（SensorType）。传感器类型表用于定义系统支持的监测类型及其单位，例如温度、湿度、风速、压力、振动和交通。该表的作用是把同类传感器共享的类型信息抽取出来，避免在传感器实例表中重复存储。")
    add_caption(anchor, "表4-7 传感器类型表（SensorType）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["SensorTypeId", "INT", "PK", "否", "类型主键，自增"],
        ["TypeName", "NVARCHAR(50)", "UK", "否", "监测类型名称"],
        ["Unit", "NVARCHAR(20)", "-", "是", "计量单位"],
        ["Description", "NVARCHAR(200)", "-", "是", "类型说明"],
    ])
    add_body_paragraph(anchor, "独立设计类型表还有一个重要意义，即为后续新增监测类型预留空间。当前项目虽然主要围绕几类常见监测数据展开，但数据模型并未被固定死在当前类型集合上。")
    add_body_paragraph(anchor, "（8）传感器表（Sensor）。传感器表用于保存实际传感器设备实例信息，是桥梁与监测数据之间的直接连接对象。模拟器发送的数据在进入系统后，首先要依据 SensorCode 在该表中完成设备匹配，然后才能进入后续的数据转换、报警判断和入库流程。")
    add_caption(anchor, "表4-8 传感器表（Sensor）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["SensorId", "INT", "PK", "否", "传感器主键，自增"],
        ["SensorCode", "NVARCHAR(50)", "UK", "否", "传感器编号"],
        ["SensorTypeId", "INT", "FK", "否", "关联 SensorType"],
        ["BridgeId", "INT", "FK", "否", "关联 Bridge"],
        ["Location", "NVARCHAR(100)", "-", "是", "安装位置"],
        ["InstallationDate", "DATE", "-", "是", "安装日期"],
        ["Status", "NVARCHAR(20)", "-", "否", "设备状态"],
        ["MinRange", "DECIMAL(18,6)", "-", "是", "量程下限"],
        ["MaxRange", "DECIMAL(18,6)", "-", "是", "量程上限"],
        ["SampleRate", "INT", "-", "是", "采样频率（Hz）"],
        ["Remarks", "NVARCHAR(200)", "-", "是", "备注"],
    ])
    add_body_paragraph(anchor, "因此，传感器表不仅承担设备档案管理作用，也是监测数据接入链路中的关键映射表。桥梁管理、传感器树查询、实时监测和历史分析等模块都需要通过该表确定设备所属桥梁和设备类型。")
    add_heading(anchor, "4.4.4 监测数据与分析相关表设计", 3)
    add_body_paragraph(anchor, "监测数据与分析模块承担数据落库、历史追溯和桥梁健康评估的任务。其中 SensorData 表采用宽表设计，AnalysisType 与 BridgeAnalysisData 表用于分析结果的分类与保存。")
    add_body_paragraph(anchor, "（9）传感器数据表（SensorData）。传感器数据表用于统一保存各类监测数据，是本系统最核心、数据量最大的业务表。由于不同传感器类型的输出维度不同，系统没有为每一类监测值单独建表，而是使用宽表结构统一承载多种类型数据。")
    add_caption(anchor, "表4-9 传感器数据表（SensorData）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["DataId", "BIGINT", "PK", "否", "数据主键，自增"],
        ["SensorId", "INT", "FK", "否", "关联 Sensor"],
        ["RecordTime", "DATETIME", "-", "否", "记录时间"],
        ["ValueFloat1", "DECIMAL(18,6)", "-", "是", "通用数值1"],
        ["ValueFloat2", "DECIMAL(18,6)", "-", "是", "通用数值2"],
        ["ValueFloat3", "DECIMAL(18,6)", "-", "是", "通用数值3"],
        ["ValueFloat4", "DECIMAL(18,6)", "-", "是", "通用数值4"],
        ["ValueFloat5", "DECIMAL(18,6)", "-", "是", "通用数值5"],
        ["ValueFloat6", "DECIMAL(18,6)", "-", "是", "通用数值6"],
        ["ValueInt1", "INT", "-", "是", "通用整型值"],
        ["Status", "NVARCHAR(20)", "-", "是", "状态标识"],
    ])
    add_body_paragraph(anchor, "在当前项目实现中，ValueFloat1 至 ValueFloat6 与 ValueInt1 的业务含义由传感器类型决定。例如温度、湿度主要使用 ValueFloat1；风速类数据使用 ValueFloat1 和 ValueFloat2；振动类数据使用多组浮点字段保存三轴加速度、频率、位移和应变。该设计与 SensorMonitoringService 中的实际转换逻辑保持一致。")
    add_body_paragraph(anchor, "（10）分析类型表（AnalysisType）。分析类型表用于定义桥梁分析记录的分类方式，例如日报、周报、月报、季报和年报。该表的作用是为桥梁分析结果提供统一的分类依据，使分析记录能够按照固定周期进行组织和查询。")
    add_caption(anchor, "表4-10 分析类型表（AnalysisType）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["AnalysisTypeId", "INT", "PK", "否", "分析类型主键"],
        ["TypeName", "NVARCHAR(50)", "UK", "否", "分析类型名称"],
        ["Description", "NVARCHAR(200)", "-", "是", "类型说明"],
        ["IntervalDays", "INT", "-", "是", "生成周期天数"],
    ])
    add_body_paragraph(anchor, "通过该表，BridgeAnalysis 模块可以把不同周期的健康评估结果区分开来，从而满足后续报表组织和分类查询的需要。")
    add_body_paragraph(anchor, "（11）桥梁分析数据表（BridgeAnalysisData）。桥梁分析数据表用于保存某座桥梁在某个时间区间内的分析结果，是桥梁分析模块的核心持久化对象。它记录综合健康指数以及频率、应变、位移、加速度、风速和交通等多个评分指标。")
    add_caption(anchor, "表4-11 桥梁分析数据表（BridgeAnalysisData）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["AnalysisId", "INT", "PK", "否", "分析记录主键"],
        ["BridgeId", "INT", "FK", "否", "关联 Bridge"],
        ["AnalysisTypeId", "INT", "FK", "否", "关联 AnalysisType"],
        ["AnalysisTime", "DATETIME", "-", "否", "分析生成时间"],
        ["StartTime", "DATETIME", "-", "否", "分析起始时间"],
        ["EndTime", "DATETIME", "-", "否", "分析结束时间"],
        ["HealthIndex", "DECIMAL(5,2)", "-", "是", "综合健康指数"],
        ["FrequencyScore", "DECIMAL(5,2)", "-", "是", "频率评分"],
        ["StrainScore", "DECIMAL(5,2)", "-", "是", "应变评分"],
        ["DisplacementScore", "DECIMAL(5,2)", "-", "是", "位移评分"],
        ["AccelerationScore", "DECIMAL(5,2)", "-", "是", "加速度评分"],
        ["WindScore", "DECIMAL(5,2)", "-", "是", "风速评分"],
        ["TrafficScore", "DECIMAL(5,2)", "-", "是", "交通评分"],
        ["DetailsJson", "NVARCHAR(MAX)", "-", "是", "分析详情JSON"],
        ["CreatedBy", "INT", "FK", "是", "创建人用户ID"],
    ])
    add_body_paragraph(anchor, "在当前项目中，BridgeAnalysisController 和 BridgeAnalysisService 直接围绕该表完成分析记录的新增、修改、删除、查询和按桥梁检索，因此该表承担的是“分析结果沉淀”职责，而不是原始监测值存储职责。")
    add_heading(anchor, "4.4.5 报警、维护与系统支撑相关表设计", 3)
    add_body_paragraph(anchor, "报警、维护和系统支撑模块用于构建异常识别后的业务闭环。报警记录表保存异常事件，养护任务和维修记录表保存处置过程，系统日志表保存关键操作痕迹。")
    add_body_paragraph(anchor, "（12）报警记录表（AlarmRecord）。报警记录表用于保存系统在监测过程中识别出的异常事件，是连接实时监测与运维处置的核心中间表。当模拟监测数据超过桥梁阈值时，系统会生成对应的报警记录，并在前端页面中进行展示和后续处理。")
    add_caption(anchor, "表4-12 报警记录表（AlarmRecord）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["AlarmId", "INT", "PK", "否", "报警主键，自增"],
        ["BridgeId", "INT", "FK", "否", "关联 Bridge"],
        ["SensorId", "INT", "FK", "是", "关联 Sensor"],
        ["AlarmTime", "DATETIME", "-", "否", "报警时间"],
        ["AlarmLevel", "NVARCHAR(20)", "-", "否", "报警级别"],
        ["AlarmType", "NVARCHAR(50)", "-", "否", "报警类型"],
        ["Message", "NVARCHAR(500)", "-", "是", "报警说明"],
        ["Value", "DECIMAL(18,6)", "-", "是", "触发值"],
        ["Threshold", "DECIMAL(18,6)", "-", "是", "阈值"],
        ["IsAcknowledged", "BIT", "-", "否", "是否确认"],
        ["AcknowledgedBy", "INT", "FK", "是", "确认人用户ID"],
        ["AcknowledgedTime", "DATETIME", "-", "是", "确认时间"],
        ["Resolved", "BIT", "-", "否", "是否解决"],
        ["Resolution", "NVARCHAR(500)", "-", "是", "处理说明"],
    ])
    add_body_paragraph(anchor, "该表中的 IsAcknowledged、AcknowledgedBy、AcknowledgedTime、Resolved 和 Resolution 等字段共同支撑了报警确认、报警解决和处置过程留痕等业务功能。")
    add_body_paragraph(anchor, "（13）养护任务表（MaintenanceTask）。养护任务表用于承接报警后的运维处理工作，是报警处置向执行环节传递的关键业务表。系统既支持手工新增任务，也支持从报警记录直接生成养护任务。")
    add_caption(anchor, "表4-13 养护任务表（MaintenanceTask）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["TaskId", "INT", "PK", "否", "任务主键，自增"],
        ["BridgeId", "INT", "FK", "否", "关联 Bridge"],
        ["Title", "NVARCHAR(200)", "-", "否", "任务标题"],
        ["Description", "NVARCHAR(500)", "-", "是", "任务描述"],
        ["Priority", "NVARCHAR(20)", "-", "否", "优先级"],
        ["Status", "NVARCHAR(20)", "-", "否", "任务状态"],
        ["AssignedTo", "INT", "FK", "是", "负责人用户ID"],
        ["CreatedBy", "INT", "FK", "是", "创建人用户ID"],
        ["CreatedAt", "DATETIME", "-", "否", "创建时间"],
        ["DueDate", "DATETIME", "-", "是", "截止时间"],
        ["CompletedAt", "DATETIME", "-", "是", "完成时间"],
        ["CompletionNotes", "NVARCHAR(500)", "-", "是", "完成备注"],
    ])
    add_body_paragraph(anchor, "该表中的 Priority、Status、AssignedTo 和 CompletedAt 等字段用于支撑任务分派、任务跟踪和任务完成管理，是项目中维护工程师开展处置工作的主要数据依据。")
    add_body_paragraph(anchor, "（14）维修记录表（MaintenanceRecord）。维修记录表用于记录具体维修或养护执行情况，是任务执行结果的落地表。它保存维修日期、维修类型、执行内容、执行人、费用和附件等信息，用于形成可追溯的运维历史。")
    add_caption(anchor, "表4-14 维修记录表（MaintenanceRecord）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["RecordId", "INT", "PK", "否", "记录主键，自增"],
        ["BridgeId", "INT", "FK", "否", "关联 Bridge"],
        ["TaskId", "INT", "FK", "是", "关联 MaintenanceTask"],
        ["MaintenanceDate", "DATETIME", "-", "否", "维修日期"],
        ["MaintenanceType", "NVARCHAR(50)", "-", "否", "维修类型"],
        ["Description", "NVARCHAR(1000)", "-", "否", "维修描述"],
        ["PerformedBy", "NVARCHAR(200)", "-", "是", "执行人"],
        ["Cost", "DECIMAL(10,2)", "-", "是", "维修费用"],
        ["Attachments", "NVARCHAR(500)", "-", "是", "附件信息"],
        ["CreatedAt", "DATETIME", "-", "否", "创建时间"],
    ])
    add_body_paragraph(anchor, "维修记录表与养护任务表结合后，可以形成“报警触发—任务下发—现场执行—结果回填”的完整业务闭环，这也是本课题运维协同设计的重要体现。")
    add_body_paragraph(anchor, "（15）系统日志表（SystemLog）。系统日志表用于保存关键用户操作和系统审计信息，例如用户创建、角色更新、密码修改等行为。该表不直接参与监测业务判断，但对于系统运行追踪、问题排查和权限审计具有重要意义。")
    add_caption(anchor, "表4-15 系统日志表（SystemLog）结构设计")
    add_table(anchor, doc, ["字段名", "类型", "键", "可空", "说明"], [
        ["LogId", "BIGINT", "PK", "否", "日志主键，自增"],
        ["LogTime", "DATETIME", "-", "否", "日志时间"],
        ["UserId", "INT", "FK", "是", "关联 User"],
        ["Action", "NVARCHAR(200)", "-", "否", "操作名称"],
        ["Details", "NVARCHAR(MAX)", "-", "是", "操作详情"],
        ["IPAddress", "NVARCHAR(50)", "-", "是", "访问IP"],
    ])
    add_body_paragraph(anchor, "在当前项目中，SystemLogService 会在多个关键控制器操作后写入该表，因此系统日志表承担的是“系统行为留痕”职责，而不是一般业务数据存储职责。")
    add_heading(anchor, "4.5 系统静态结构设计", 2)
    add_body_paragraph(anchor, "从静态结构看，系统中的核心协作对象可抽象为三类：第一类是面向外提供接口的控制器与通信端点，例如 SensorDataController、HistoryDataController、AlarmController 和 SensorDataHub；第二类是承载业务规则的服务类，例如 SensorMonitoringService、RealTimeDataService、AlarmService 和 HistoryDataService；第三类是持久化实体，如 Bridge、Sensor、SensorData 和 AlarmRecord。控制器负责接收请求或连接，服务类负责领域处理和流程编排，实体负责业务数据的组织与落库。")
    add_figure(anchor, "图4-6_核心类图.png", "图4-6 系统核心类图", 6.3)

    add_heading(anchor, "4.6 本章小结", 2)
    add_body_paragraph(anchor, "本章依据实际项目代码重写了系统概要设计内容，明确了系统的总体架构、分层模块、接口通信方式、核心实体关系和静态结构。相比原有表述，重写后的章节完整体现了传感器数据模拟器、WebSocket 接入链路、SignalR 实时推送链路以及工作台、统计、日志等支撑模块在整体架构中的位置。")

    add_heading(anchor, "第5章 系统详细设计与实现", 1)
    add_body_paragraph(anchor, "在概要设计的基础上，本章进一步结合后端控制器、服务实现和前端页面，说明各核心模块的详细设计与实现方式。章节描述严格以当前项目中的实际代码为依据，不再抽象出未实现的硬件采集链路，而重点说明模拟器驱动的数据接入、实时推送、报警触发以及管理与分析功能如何在现有系统中完成。")

    add_heading(anchor, "5.1 系统技术实现方案", 2)
    add_body_paragraph(anchor, "系统后端入口位于 Program.cs。应用启动时，项目完成控制器注册、数据库上下文注册、依赖注入服务配置、JWT 认证、跨域策略、SignalR 服务、WebSocket 服务以及 SimulatorWebSocketMiddleware 中间件挂载。与此同时，前端基于 Vue 3、Element Plus 和 ECharts 组织页面与组件，并通过 Axios 和 SignalR 客户端分别访问后端 REST 接口和实时推送端点。这个启动和装配过程决定了后续各模块能够在统一运行时环境中协同工作。")

    add_heading(anchor, "5.2 用户认证与权限控制实现", 2)
    add_body_paragraph(anchor, "认证模块主要由 LoginController、UserController、UserService 和 JwtService 实现。LoginController 负责注册、登录、获取当前登录用户、刷新令牌和退出登录；UserController 负责用户增删改查、角色分配、密码修改以及个人资料、我的任务、我的记录等工作台接口；UserService 负责用户数据与角色关系处理；JwtService 负责令牌生成。当前实现使用令牌声明中的用户标识与角色信息完成后续接口访问控制，并通过 `[Authorize]` 与角色集合约束部分管理操作。")
    add_figure(anchor, "图5-1_登录认证时序图.png", "图5-1 登录认证时序图", 6.2)

    add_heading(anchor, "5.3 桥梁与传感器管理实现", 2)
    add_body_paragraph(anchor, "桥梁管理由 BridgeController 和 BridgeService 完成，支持桥梁列表、详情、桥梁概览、桥梁统计、按桥梁查询传感器、新增、更新、删除和搜索等操作。桥梁实体中除名称、位置和桥型等基本字段外，还保存自然频率、阻尼比、位移阈值、应变阈值、温湿度范围和交通阈值等参数，这些字段在报警判断和桥梁分析中被直接使用。")
    add_body_paragraph(anchor, "传感器管理由 SensorController、SensorTypeController 以及对应服务类完成。系统同时维护传感器类型和传感器实例两层数据：前者定义监测类型和单位，后者定义具体设备编号、所属桥梁、安装位置和状态。实时监测、历史分析和模拟器数据匹配都依赖这些基础档案，因此本模块在整个系统中承担基础数据底座作用。")

    add_heading(anchor, "5.4 模拟监测数据接入实现", 2)
    add_body_paragraph(anchor, "模拟监测数据接入是本项目区别于普通后台管理系统的关键实现点。SimulatorWebSocketMiddleware 监听 `/ws` 路径，在收到模拟器连接后持续接收文本消息，并支持三种载荷形式：直接数组、单对象以及包含 `data` 集合的包装对象。中间件完成反序列化后，通过依赖注入取得 ISensorMonitoringService，并调用 ProcessBatchAsync 执行后续业务处理。")
    add_body_paragraph(anchor, "SensorMonitoringService 的核心工作包括：按照传感器编码批量匹配已有传感器；将不同类型的源数据转换为 SensorData 宽表记录；调用 AlarmService 执行阈值判断；根据采样窗口决定是否入库；将处理结果写入监测日志；构造实时数据对象并交由 RealTimeDataService 广播。这里的“数据来源”始终是传感器数据模拟器发送的模拟监测值，而不是未实现的采集终端。")
    add_figure(anchor, "图5-2_模拟器发送数据时序图.png", "图5-2 模拟器发送数据时序图", 6.3)

    add_heading(anchor, "5.5 实时监测与 SignalR 推送实现", 2)
    add_body_paragraph(anchor, "后端通过 SensorDataHub 管理前端客户端的连接与分组订阅，客户端可调用加入和离开桥梁分组的方法控制接收范围。RealTimeDataService 使用 HubContext 将实时监测数据和报警消息广播到对应客户端。前端 RealtimeMonitor 页面在建立连接后订阅桥梁数据流，并在收到推送后刷新表格、状态卡片和图表，从而实现从模拟器到页面的完整动态展示链路。")

    add_heading(anchor, "5.6 历史数据分析与导出实现", 2)
    add_body_paragraph(anchor, "历史数据模块由 HistoryDataController 和 HistoryDataService 负责。控制器暴露 `paged`、`aggregation/{sensorId}`、`statistics/{sensorId}`、`comparison`、`export/csv` 和 `export/excel` 等接口，服务层根据筛选条件执行分页查询、指标聚合、多传感器对比以及文件导出。前端 HistoryAnalysis 页面利用这些接口进行条件筛选、统计卡片展示和趋势图对比，满足对历史数据回溯与对外导出的双重需求。")

    add_heading(anchor, "5.7 报警管理与处置实现", 2)
    add_body_paragraph(anchor, "报警模块的入口来自监测数据处理过程。SensorMonitoringService 在每批数据处理中调用 AlarmService 的阈值判断逻辑，当实际值超过桥梁配置阈值时生成 AlarmRecord，并将报警结果一起广播给前端。AlarmController 提供报警列表、详情、统计、最近报警、确认、批量确认、解决和删除等接口，前端 AlarmManagement 页面基于这些接口完成报警查询与状态流转。")

    add_heading(anchor, "5.8 维护任务、维修记录与工作台实现", 2)
    add_body_paragraph(anchor, "维护模块由 MaintenanceTaskController、MaintenanceRecordController 和 MyWorkspace 相关接口共同组成。养护任务既可以直接新增，也可以通过 `from-alarm` 接口由报警记录转化而来；任务创建后可继续维护状态、分派人员和桥梁关联信息。维修记录用于登记执行内容与结果，并与任务、桥梁和人员建立关联。MyWorkspace 页面则从个人视角聚合当前用户的资料、我的任务和我的记录，使报警处置后的执行工作能够在统一页面中被跟踪。")
    add_figure(anchor, "图5-3_报警转养护任务时序图.png", "图5-3 报警转养护任务时序图", 6.2)

    add_heading(anchor, "5.9 桥梁分析、联动统计与系统日志实现", 2)
    add_body_paragraph(anchor, "桥梁分析模块由 BridgeAnalysisController 和 BridgeAnalysisService 实现，支持分析类型查询、分析记录新增、修改、删除、列表查询和按桥梁查询。联动统计模块由 StatisticsController 和 StatisticsService 实现，用于为前端 AlarmTaskStatistics 页面提供报警与任务联动统计结果。系统日志模块由 SystemLogController 和 SystemLogService 实现，用于记录关键操作并按当前用户角色控制日志查看范围。")

    add_heading(anchor, "5.10 前端页面组织与交互实现", 2)
    add_body_paragraph(anchor, "前端路由文件中定义了 Dashboard、RealtimeMonitor、HistoryAnalysis、AlarmManagement、AlarmTaskStatistics、BridgeOverview、MyWorkspace、MaintenanceTaskManagement、MaintenanceRecordManagement、SystemLogManagement 和 Settings 等页面。各页面按业务模块调用对应 API，并由路由守卫结合角色辅助函数控制访问范围。这样的页面组织方式使桥梁概览、实时监测、历史分析和运维管理既能在导航层面清晰分区，又能通过共享用户状态和公共组件保持一致的使用体验。")

    add_heading(anchor, "5.11 传感器数据模拟器联调实现", 2)
    add_body_paragraph(anchor, "在当前毕业设计环境中，传感器数据模拟器承担的是联调与验证角色，而不是一个被单独建模为真实硬件采集系统的核心业务模块。它负责生成温度、湿度、风速、振动、位移、应变和交通等多类型模拟监测数据，并通过 WebSocket 发送到后端。后端在接收到这些数据后，依次触发数据转换、采样入库、报警判断、实时推送和历史查询验证，从而为整套系统提供可重复、可观察的数据驱动环境。")
    add_body_paragraph(anchor, "因此，在论文中对模拟器的描述应定位为“模拟监测数据来源”和“系统联调工具”，而不扩展为未在项目中实现的真实采集硬件、现场采集网络或设备驱动模块。")

    add_heading(anchor, "5.12 本章小结", 2)
    add_body_paragraph(anchor, "本章围绕认证权限、桥梁与传感器管理、模拟监测数据接入、实时推送、历史分析、报警处置、维护闭环以及桥梁分析与系统支撑等模块，对当前项目的详细设计与实现进行了说明。重写后的内容与控制器、服务层、前端页面以及实时通信链路保持一致，尤其明确了传感器数据模拟器在系统中的真实位置和作用。")


def apply_consistency_fixes(doc: Document) -> None:
    replace_paragraph_start(
        doc,
        "系统测试在以下环境中完成：",
        "系统测试在以下环境中完成：开发与测试用服务器配置为 Intel Core i7 处理器、16GB 内存和 512GB 固态硬盘，操作系统为 Windows 10 Professional，数据库采用 SQL Server 2019，后端运行于 ASP.NET Core 6.0 运行时之上。前端测试在 Google Chrome 浏览器上完成，传感器数据模拟器负责生成并发送模拟监测数据，用于验证后端接入、实时推送和报警处理链路。",
        required=False
    )
    replace_paragraph_start(
        doc,
        "实时监测功能的测试验证了从模拟器数据生成到前端页面展示的完整链路。",
        "实时监测功能的测试验证了从传感器数据模拟器生成数据到前端页面展示的完整链路。测试用例6-9（数据推送延迟测试）：模拟器以 1 秒间隔生成监测数据，并通过 WebSocket 接入链路发送到服务器，记录后端接收时间与前端页面刷新时间之间的差异。经多次测试，端到端延迟平均在 200 毫秒以内，满足实时监测的响应需求。测试用例6-10（分组广播正确性测试）：同时打开两座不同桥梁的监测页面，向桥梁A推送数据时，仅桥梁A的页面刷新显示新数据，桥梁B的页面不受影响。测试结果表明 SignalR Group 分组广播机制工作正常。测试用例6-11（断线重连测试）：在实时监测过程中手动断开网络连接后重新连接，预期结果为前端页面自动恢复数据更新。实际测试中，网络恢复后页面在数秒内重新建立 WebSocket 连接并恢复了数据推送。所有测试用例均通过。",
        required=False
    )
    replace_paragraph_start(
        doc,
        "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。",
        "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。测试用例6-18（接口响应时间测试）：对桥梁列表、传感器列表和报警列表三个常用查询接口进行多次请求测试，记录平均响应时间。测试结果为所有接口的平均响应时间均在可接受范围内。测试用例6-19（并发数据推送测试）：模拟器以高频率并发发送多条监测数据，验证后端接入链路、入库处理和 SignalR 广播在压力条件下是否能够正常运行。测试结果表明，在测试环境配置下，系统能够稳定处理模拟器以 10 条/秒的速率发送的并发数据流，未出现数据丢失或服务中断的情况。",
        required=False
    )
    replace_paragraph_start(
        doc,
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但受研究时间和工程条件等因素的限制，系统仍然存在一些不足之处，主要体现在以下三个方面。",
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但受研究时间和工程条件等因素的限制，系统仍然存在一些不足之处，主要体现在以下三个方面。第一，当前系统主要依赖传感器数据模拟器完成端到端联调验证，尚未在真实桥梁监测现场进行长期部署与运行评估，因此现场噪声、网络波动和设备故障等复杂工况下的表现还有待进一步验证。第二，报警判断逻辑相对简单。系统目前基于固定阈值进行超限判断，报警级别的划分也采用了较为直接的规则方式。在桥梁结构健康监测的实际应用中，报警判断通常需要结合多参数联合分析、历史趋势变化和结构力学模型等进行综合判定，简单的单阈值判断方式可能产生误报或漏报。第三，系统的数据分析能力有限。目前系统的历史数据分析模块主要提供基础的统计聚合功能，数据挖掘和智能分析能力相对薄弱。在实际工程中，桥梁监测数据的深入分析往往需要借助频域分析、模态参数识别和机器学习等方法进行结构状态评估和损伤识别。",
        required=False
    )
    replace_paragraph_start(
        doc,
        "针对上述不足，未来的研究和改进工作可以从以下几个方面展开。",
        "针对上述不足，未来的研究和改进工作可以从以下几个方面展开。第一，在条件允许时将系统对接真实桥梁监测现场的数据来源，并在保持现有后端链路不变的前提下验证真实运行环境中的稳定性与准确性。第二，引入更智能的报警判断算法。在现有阈值判断的基础上，结合传感器历史数据的统计分析结果和桥梁结构力学模型的仿真输出，建立多参数联合判断和自适应阈值调整机制，降低误报率和漏报率。第三，增强数据分析与决策支持能力。在现有统计聚合功能的基础上，引入时频域分析、模态参数识别和基于深度学习的异常检测等方法，丰富系统的数据分析维度，为桥梁养护决策提供更充分的数据支撑。第四，优化系统的工程化程度。完善系统的日志记录、性能监控、灰度发布和容器化部署等工程化能力，为系统的长期稳定运行提供保障。",
        required=False
    )


def main() -> None:
    doc = Document(str(DOCX_PATH))
    build_chapters(doc)
    apply_consistency_fixes(doc)
    try:
        doc.save(str(DOCX_PATH))
        print(f"saved: {DOCX_PATH}")
    except PermissionError:
        doc.save(str(FALLBACK_PATH))
        print(f"saved_fallback: {FALLBACK_PATH}")


if __name__ == "__main__":
    main()
