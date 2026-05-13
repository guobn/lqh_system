from __future__ import annotations

import importlib.util
from pathlib import Path

from docx import Document


ROOT = Path(__file__).resolve().parents[1]
TEMP_OUTPUT = ROOT / "revised_requirements_clean.docx"
FINAL_OUTPUT = ROOT / "毕业论文" / "刘泉宏-初稿_修订版.docx"


def load_revision_module():
    script_path = ROOT / "thesis_tools" / "revise_initial_draft_docx.py"
    spec = importlib.util.spec_from_file_location("revmod", script_path)
    mod = importlib.util.module_from_spec(spec)
    assert spec.loader is not None
    spec.loader.exec_module(mod)
    return mod


def rewrite_requirement_analysis(doc: Document) -> None:
    updates = {
        99: "系统应支持用户注册、登录、退出登录、个人信息查看与修改、密码修改等基础身份管理功能，并能够根据不同用户角色分配相应的业务权限。用户能够在完成身份认证后访问与自身职责相匹配的功能页面，管理员能够对用户信息、角色分配和权限范围进行统一管理。因此，本模块的需求不仅是完成登录操作本身，更是建立一套覆盖身份识别、角色授权和个人信息维护的统一权限体系。用户认证与权限管理的参与者及核心用例见图3-1。",
        100: "",
        103: "系统应支持桥梁基础信息的新增、查看、修改、删除、检索和统计等管理功能，并能够围绕单座桥梁形成完整的信息档案。用户能够维护桥梁的结构参数、位置属性、运行状态和监测阈值等关键信息，系统需要支持以桥梁为核心组织传感器归属、监测数据、报警信息和分析记录。因此，桥梁不仅是基础档案对象，也是后续实时监测、历史分析和报警处理所依赖的核心业务对象，其主要参与者及核心业务用例如图3-2所示。",
        106: "系统应支持传感器类型维护、传感器新增与编辑、状态更新、按桥梁查询传感器以及设备统计等基础档案管理功能。用户能够维护传感器编号、所属桥梁、类型、安装位置、量程范围、采样频率和运行状态等信息，并根据桥梁或设备分类快速完成查询与筛选。因此，本模块需要为实时监测、历史分析和模拟数据接入提供完整、准确、可持续维护的设备基础档案，其主要业务交互关系如图3-3所示。",
        107: "",
        111: "系统应能够接收传感器数据模拟器发送的监测数据，并对不同来源、不同类型的监测值进行统一识别、整理和存储。系统需要支持温度、湿度、风速、压力、振动、位移、应变、交通等多类监测数据的接入，保证模拟数据进入系统后能够与已有传感器档案正确对应，并形成统一的监测数据记录。",
        112: "该模块的需求包含三层含义：第一，系统应能够稳定接收模拟器批量发送的监测数据；第二，系统应能够依据传感器类型完成统一的数据组织与存储；第三，系统应能够在数据接入前后保留必要的业务处理信息，例如未匹配设备的异常提示、采样控制、监测记录留存以及后续报警判断触发。系统需要在保证数据完整性的同时兼顾监测场景下的实时性与可追溯性。监测数据接入与存储的主要业务用例如图3-4所示，传感器数据模拟器驱动的数据接入流程如图3-5所示。",
        113: "",
        115: "",
        118: "系统应支持历史监测数据的条件查询、时间聚合、统计分析、多传感器对比以及结果导出等功能，满足用户对历史数据回溯与趋势研判的需求。同时，系统需要支持基于历史监测数据的智能分析能力，对监测结果进行解释、归纳和风险辅助判断，从而使结构化分析与智能分析共同构成完整的历史分析业务能力。",
        119: "在智能分析场景下，用户能够选择桥梁、传感器、时间范围和分析范围发起分析请求，其中分析范围应支持所选传感器、同类传感器和整桥传感器等模式。系统应根据所选历史数据生成分析结论、风险提示和建议结果，并支持用户围绕同一分析主题继续追问、查看已有分析内容以及导出分析报告。因此，本模块的需求不仅是补充一个智能分析入口，更是把历史数据回溯、分析结果沉淀和运维决策辅助整合进同一条分析链路。",
        121: "系统应支持养护任务的新增、查看、修改、删除、状态跟踪以及根据报警信息生成任务等功能，并能够支持维修记录的新增、查看、修改和删除。用户能够围绕任务执行过程完成任务派发、进度跟踪和结果回填，使报警处置后的执行工作形成连续的业务闭环。因此，本模块需要同时满足任务派发、任务状态跟踪和维修执行留痕三项需求，其主要业务用例如图3-6所示。",
        122: "",
        127: "除核心监测与处置流程外，系统还应具备个人工作台、统计分析、桥梁分析记录管理和系统日志查看等支撑性业务功能。用户能够查看个人资料、我的任务和我的记录，管理人员能够查看报警与任务联动统计结果、桥梁分析记录以及系统运行日志。这些模块虽然不直接参与实时监测数据接入，但构成了系统的管理支撑面，负责个人工作组织、统计决策支撑、桥梁分析沉淀以及审计追踪。",
        128: "",
    }

    for idx, text in updates.items():
        doc.paragraphs[idx].text = text


def verify_requirement_analysis(doc: Document) -> None:
    expected = {
        99: "系统应支持用户注册、登录、退出登录、个人信息查看与修改、密码修改等基础身份管理功能",
        103: "系统应支持桥梁基础信息的新增、查看、修改、删除、检索和统计等管理功能",
        106: "系统应支持传感器类型维护、传感器新增与编辑、状态更新、按桥梁查询传感器以及设备统计等基础档案管理功能",
        111: "系统应能够接收传感器数据模拟器发送的监测数据",
        118: "系统应支持历史监测数据的条件查询、时间聚合、统计分析、多传感器对比以及结果导出等功能",
        121: "系统应支持养护任务的新增、查看、修改、删除、状态跟踪以及根据报警信息生成任务等功能",
        127: "除核心监测与处置流程外，系统还应具备个人工作台、统计分析、桥梁分析记录管理和系统日志查看等支撑性业务功能",
    }
    forbidden = [
        "LoginController",
        "UserController",
        "BridgeController",
        "Program.cs",
        "JWT",
        "SensorTypeController",
        "SensorController",
        "WebSocket",
        "/ws",
        "SensorMonitoringService",
        "HistoryDataController",
        "HistoryAiController",
        "HistoryAiAnalysisService",
        "MaintenanceTaskController",
        "MaintenanceRecordController",
        "StatisticsController",
        "BridgeAnalysisController",
        "SystemLogController",
    ]

    section_text = "\n".join(doc.paragraphs[i].text for i in range(96, 129))
    for idx, prefix in expected.items():
        if not doc.paragraphs[idx].text.startswith(prefix):
            raise ValueError(f"paragraph {idx} verification failed")
    for term in forbidden:
        if term in section_text:
            raise ValueError(f"forbidden term remains in requirements chapter: {term}")


def main() -> None:
    mod = load_revision_module()

    doc = Document(str(mod.SOURCE_DOCX))
    mod.rewrite_front_matter(doc)
    mod.replace_all_text(
        doc,
        [
            ("ASP dot NET Core", "ASP.NET Core"),
            ("ASP NET Core", "ASP.NET Core"),
            ("ASP. NET Core", "ASP.NET Core"),
            ("Vue3", "Vue 3"),
        ],
    )
    mod.renumber_captions_and_references(doc)
    mod.restructure_database_sections(doc)
    mod.finalize_heading_and_table_fixes(doc)
    mod.insert_and_refresh_figures(doc)
    mod.apply_ai_history_analysis_updates(doc)
    rewrite_requirement_analysis(doc)
    verify_requirement_analysis(doc)

    doc.save(str(TEMP_OUTPUT))
    doc.save(str(FINAL_OUTPUT))
    print("rebuilt")


if __name__ == "__main__":
    main()
