from pathlib import Path

from docx import Document
from docx.text.paragraph import Paragraph


docx_path = max(Path("毕业论文").glob("*论文正文*.docx"), key=lambda p: p.stat().st_mtime)
doc = Document(docx_path)

targets = [
    "图3-1 系统总体用例图",
    "图3-2 用户与权限管理用例图",
    "图3-3 桥梁信息管理用例图",
    "图3-4 传感器与类型管理用例图",
    "图3-5 监测数据接入与存储用例图",
    "图3-6 实时监测与订阅推送用例图",
    "图3-7 历史数据分析与导出用例图",
    "图3-8 报警管理与处置用例图",
    "图3-9 维护任务与维修记录用例图",
    "图3-10 工作台、统计与系统支撑用例图",
    "图3-11 传感器数据模拟器驱动的数据接入流程图",
    "图3-12 报警处置业务流程图",
    "图4-1 系统总体架构图",
    "图4-2 系统分层模块图",
    "图4-3 模拟监测数据接入与处理流程图",
    "图4-4 历史数据分析与导出流程图",
    "图4-5 系统核心实体关系图",
    "图4-6 系统核心类图",
    "图5-1 登录认证时序图",
    "图5-2 模拟器发送数据时序图",
    "图5-3 报警转养护任务时序图",
]

for i, p in enumerate(doc.paragraphs):
    if p.text.strip() in targets:
        prev = p._p.getprevious()
        has_drawing = False
        if prev is not None:
            prev_para = Paragraph(prev, p._parent)
            has_drawing = bool(prev_para._element.xpath(".//w:drawing"))
        print(i, p.text.strip(), "有图" if has_drawing else "无图")
