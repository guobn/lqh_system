from __future__ import annotations

from io import BytesIO
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.shared import Emu, Pt
from docx.text.paragraph import Paragraph


ROOT = Path(__file__).resolve().parents[1]
DOC_PATH = ROOT / "thesis_tools" / "thesis_revision_final2.docx"
ORIG_PATH = ROOT / "orig_thesis.docx"


def set_body(p: Paragraph, text: str) -> None:
    p.text = text
    p.style = "Normal"
    p.paragraph_format.first_line_indent = Pt(24)
    p.paragraph_format.space_after = Pt(0)


def insert_paragraph_before(paragraph: Paragraph, text: str = "", style: str = "Normal") -> Paragraph:
    new_p = OxmlElement("w:p")
    paragraph._p.addprevious(new_p)
    new_para = Paragraph(new_p, paragraph._parent)
    new_para.style = style
    if text:
        new_para.add_run(text)
    return new_para


def insert_body_before(paragraph: Paragraph, text: str) -> Paragraph:
    p = insert_paragraph_before(paragraph, text, "Normal")
    p.paragraph_format.first_line_indent = Pt(24)
    p.paragraph_format.space_after = Pt(0)
    return p


def find_exact(doc: Document, text: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip() == text:
            return p
    raise ValueError(f"paragraph not found: {text}")


def has_drawing(p: Paragraph) -> bool:
    return bool(p._p.xpath(".//w:drawing"))


def image_blob_from_paragraph(doc: Document, index: int) -> bytes:
    blips = doc.paragraphs[index]._p.xpath(".//a:blip")
    rid = blips[0].get("{http://schemas.openxmlformats.org/officeDocument/2006/relationships}embed")
    return doc.part.related_parts[rid].blob


def insert_image_before(paragraph: Paragraph, blob: bytes, width: int, height: int) -> Paragraph:
    image_p = insert_paragraph_before(paragraph, "", "Normal")
    image_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = image_p.add_run()
    run.add_picture(BytesIO(blob), width=Emu(width), height=Emu(height))
    return image_p


def ensure_caption(doc: Document, caption: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip() == caption:
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            return p
    raise ValueError(f"caption not found: {caption}")


def main() -> None:
    doc = Document(str(DOC_PATH))
    orig = Document(str(ORIG_PATH))

    # 3.2.5 add explicit AI requirement paragraph
    p325 = find_exact(doc, "3.2.6 养护任务与维修记录需求")
    need_ai_para = "此外，系统还应支持基于大语言模型的历史数据智能分析功能。用户能够针对指定桥梁、传感器集合和时间范围发起分析请求，并获得关于趋势、异常和维护建议的结构化说明。系统需要记录分析会话，支持继续追问和报告导出，并将分析结果与既有桥梁分析记录关联。"
    if not any(need_ai_para in p.text for p in doc.paragraphs):
        insert_body_before(p325, need_ai_para)

    # 4.2 explicit figure reference
    p42 = find_exact(
        doc,
        "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI分析结果展示以及任务与日志页面的统一交互；接口与通信层负责同步业务请求与异步数据推送；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和AI历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。",
    )
    set_body(
        p42,
        "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI分析结果展示以及任务与日志页面的统一交互；接口与通信层负责同步业务请求与异步数据推送；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和AI历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。系统分层关系如图4-2所示。",
    )

    # 4.3 explicit references and restore figure 4-3 / 4-4 if missing
    p43a = find_exact(
        doc,
        "系统存在两类核心通信方式。第一类是面向前端管理平台的同步业务通信，用于完成登录认证、桥梁与传感器档案维护、历史数据查询、AI分析请求、报警管理、任务记录维护和日志查看等操作。第二类是面向实时监测场景的异步通信链路，其中模拟器负责持续发送模拟监测数据，系统在完成处理后再将实时数据和报警结果主动推送到前端监测页面。",
    )
    set_body(
        p43a,
        "系统存在两类核心通信方式。第一类是面向前端管理平台的同步业务通信，用于完成登录认证、桥梁与传感器档案维护、历史数据查询、AI分析请求、报警管理、任务记录维护和日志查看等操作。第二类是面向实时监测场景的异步通信链路，其中模拟器负责持续发送模拟监测数据，系统在完成处理后再将实时数据和报警结果主动推送到前端监测页面。模拟监测数据接入与处理流程如图4-3所示。",
    )
    p43b = find_exact(
        doc,
        "除实时数据接入链路外，系统还包含面向历史分析场景的AI能力接入链路。用户在历史分析页面发起智能分析请求后，后端统一完成权限校验、分析摘要组织、外部模型调用、结果解析和会话状态维护，再将分析结论返回前端页面展示。由此，历史分析模块既保留了结构化统计分析能力，也扩展了智能解释与报告生成能力。",
    )
    set_body(
        p43b,
        "除实时数据接入链路外，系统还包含面向历史分析场景的AI能力接入链路。用户在历史分析页面发起智能分析请求后，后端统一完成权限校验、分析摘要组织、外部模型调用、结果解析和会话状态维护，再将分析结论返回前端页面展示。由此，历史分析模块既保留了结构化统计分析能力，也扩展了智能解释与报告生成能力。历史数据分析与导出流程如图4-4所示。",
    )

    if not any(p.text.strip() == "图4-3 模拟监测数据接入与处理流程图" for p in doc.paragraphs):
        anchor = find_exact(doc, "4.4 数据库设计")
        cap4 = insert_paragraph_before(anchor, "图4-4 历史数据分析与导出流程图", "Normal")
        cap4.alignment = WD_ALIGN_PARAGRAPH.CENTER
        insert_image_before(cap4, image_blob_from_paragraph(orig, 150), 5303520, 3286765)
        cap3 = insert_paragraph_before(cap4, "图4-3 模拟监测数据接入与处理流程图", "Normal")
        cap3.alignment = WD_ALIGN_PARAGRAPH.CENTER
        insert_image_before(cap3, image_blob_from_paragraph(orig, 148), 5303520, 3006720)

    # 4.5 heading restore
    p45_anchor = find_exact(
        doc,
        "从静态结构角度看，系统中的核心协作对象可概括为四类：第一类是面向外部提供业务接入和结果返回的接口接入组件；第二类是承载领域规则、分析处理和流程编排的业务服务组件；第三类是用于保存桥梁、设备、监测、报警、任务和分析结果的实体对象；第四类是负责数据库访问、结果持久化和日志留痕的数据持久化组件。各类对象之间通过清晰的依赖方向组织起来，共同支撑系统的分层运行结构。",
    )
    if not any(p.text.strip() == "4.5 系统静态结构设计" for p in doc.paragraphs):
        insert_paragraph_before(p45_anchor, "4.5 系统静态结构设计", "Heading 2")

    # 5.x explicit figure references
    p52 = find_exact(
        doc,
        "认证模块主要由 LoginController、UserController、UserService 和 JwtService 实现。LoginController 负责注册、登录、获取当前登录用户、刷新令牌和退出登录；UserController 负责用户增删改查、角色分配、密码修改以及个人资料、我的任务、我的记录等工作台接口；UserService 负责用户数据与角色关系处理；JwtService 负责令牌生成。当前实现使用令牌声明中的用户标识与角色信息完成后续接口访问控制，并通过 `[Authorize]` 与角色集合约束部分管理操作。",
    )
    set_body(
        p52,
        "认证模块主要由 LoginController、UserController、UserService 和 JwtService 实现。LoginController 负责注册、登录、获取当前登录用户、刷新令牌和退出登录；UserController 负责用户增删改查、角色分配、密码修改以及个人资料、我的任务、我的记录等工作台接口；UserService 负责用户数据与角色关系处理；JwtService 负责令牌生成。当前实现使用令牌声明中的用户标识与角色信息完成后续接口访问控制，并通过 `[Authorize]` 与角色集合约束部分管理操作。登录认证的主要交互过程如图5-1所示。",
    )
    p54 = find_exact(
        doc,
        "模拟监测数据接入是本项目区别于普通后台管理系统的关键实现点。传感器数据模拟器持续生成多类型监测数据并发送到后端，后端在接收后完成数据解析、设备匹配、结构转换、报警判断、采样入库和实时广播等处理，从而把模拟数据稳定转化为系统内部可用的监测记录与实时状态信息，其整体交互过程如图5-2所示。",
    )
    set_body(
        p54,
        "模拟监测数据接入是本项目区别于普通后台管理系统的关键实现点。传感器数据模拟器持续生成多类型监测数据并发送到后端，后端在接收后完成数据解析、设备匹配、结构转换、报警判断、采样入库和实时广播等处理，从而把模拟数据稳定转化为系统内部可用的监测记录与实时状态信息。模拟器发送数据的时序关系如图5-2所示。",
    )
    p57 = find_exact(
        doc,
        "报警管理、养护任务与维修记录模块共同承担异常处置闭环的实现工作。报警模块负责生成、查询、确认、解决和删除报警记录，并支持基于报警创建后续处置任务；养护任务模块负责任务创建、分派、状态跟踪和完成管理；维修记录模块负责登记执行内容、处理结果和现场留痕。三者协同后，系统能够形成从异常识别到任务执行再到结果回填的连续业务链路，其交互过程如图5-3所示。",
    )
    set_body(
        p57,
        "报警管理、养护任务与维修记录模块共同承担异常处置闭环的实现工作。报警模块负责生成、查询、确认、解决和删除报警记录，并支持基于报警创建后续处置任务；养护任务模块负责任务创建、分派、状态跟踪和完成管理；维修记录模块负责登记执行内容、处理结果和现场留痕。三者协同后，系统能够形成从异常识别到任务执行再到结果回填的连续业务链路，报警转养护任务的主要时序关系如图5-3所示。",
    )

    # 6.2.4 content and renumbering
    p624 = find_exact(
        doc,
        "历史数据分析功能的测试用例覆盖条件检索、统计聚合、AI分析会话和数据导出四个环节。测试用例6-12（时间范围查询）中，指定明确的起始时间和结束时间后，系统实际返回了对应时间段内的全部数据点，范围外数据未被包含。测试用例6-13（统计聚合计算）中，验证结果显示最大值、最小值和平均值与手工计算结果一致。测试用例6-14（AI历史分析生成）中，调用 AI 分析接口后，系统能够返回围绕所选桥梁、传感器与时间范围生成的趋势说明、风险提示和维护建议，并支持基于同一会话继续追问与导出分析结果。测试结果表明，历史分析与AI分析链路能够满足设计预期。",
    )
    set_body(
        p624,
        "历史数据分析功能的测试用例覆盖条件检索、统计聚合、AI分析生成、AI会话追问与数据导出五个环节。测试用例6-12（时间范围查询）中，指定明确的起始时间和结束时间后，系统实际返回了对应时间段内的全部数据点，范围外数据未被包含。测试用例6-13（统计聚合计算）中，验证结果显示最大值、最小值和平均值与手工计算结果一致。测试用例6-14（AI历史分析生成）中，调用 AI 分析接口后，系统能够返回围绕所选桥梁、传感器与时间范围生成的趋势说明、风险提示和维护建议。测试用例6-15（AI会话追问与导出）中，系统能够基于既有分析会话继续追问，并生成对应的结构化分析结果。测试用例6-16（数据导出）中，系统能够按查询条件导出历史数据与分析结果文件。测试结果表明，历史分析与AI分析链路能够满足设计预期。",
    )
    p625 = find_exact(
        doc,
        "报警管理功能的测试用例从报警产生、报警确认到养护任务创建的完整流程出发进行验证。测试用例6-15（超限报警触发）：通过模拟器推送超过阈值的数据，预期结果为系统在AlarmRecord表中创建对应等级的报警记录。实际测试中，推送超过阈值的数值后，数据库中生成了正确的报警记录，报警级别与超限幅度匹配。测试用例6-16（报警确认操作）：对未确认的报警记录执行确认操作，预期结果为记录确认人和确认时间。实际测试中，确认信息被正确写入数据库。测试用例6-17（关联养护任务创建）：从报警记录出发创建养护任务，预期结果为任务记录正确关联到对应的报警和桥梁。实际测试中，养护任务成功创建且关联关系正确。所有测试用例均通过。",
    )
    set_body(
        p625,
        "报警管理功能的测试用例从报警产生、报警确认到养护任务创建的完整流程出发进行验证。测试用例6-17（超限报警触发）：通过模拟器推送超过阈值的数据，预期结果为系统在AlarmRecord表中创建对应等级的报警记录。实际测试中，推送超过阈值的数值后，数据库中生成了正确的报警记录，报警级别与超限幅度匹配。测试用例6-18（报警确认操作）：对未确认的报警记录执行确认操作，预期结果为记录确认人和确认时间。实际测试中，确认信息被正确写入数据库。测试用例6-19（关联养护任务创建）：从报警记录出发创建养护任务，预期结果为任务记录正确关联到对应的报警和桥梁。实际测试中，养护任务成功创建且关联关系正确。所有测试用例均通过。",
    )
    p63 = find_exact(
        doc,
        "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。测试用例6-18（接口响应时间测试）中，对桥梁列表、传感器列表和报警列表三个常用查询接口进行了多次请求，测试环境下测得三者的平均响应时间分别约为 87 毫秒、94 毫秒和 112 毫秒，满足第3.3.1节提出的常规查询性能指标。测试用例6-19（并发数据推送测试）中，模拟器以较高频率并发发送多条监测数据，验证结果显示从模拟器发送到前端页面完成刷新之间的端到端平均延迟约为 186 毫秒，同样满足第3.3.1节提出的实时推送延迟指标。综合来看，系统在当前测试环境下能够较稳定地支撑常规查询与实时监测业务。",
    )
    set_body(
        p63,
        "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。测试用例6-20（接口响应时间测试）中，对桥梁列表、传感器列表和报警列表三个常用查询接口进行了多次请求，测试环境下测得三者的平均响应时间分别约为 87 毫秒、94 毫秒和 112 毫秒，满足第3.3.1节提出的常规查询性能指标。测试用例6-21（并发数据推送测试）中，模拟器以较高频率并发发送多条监测数据，验证结果显示从模拟器发送到前端页面完成刷新之间的端到端平均延迟约为 186 毫秒，同样满足第3.3.1节提出的实时推送延迟指标。综合来看，系统在当前测试环境下能够较稳定地支撑常规查询与实时监测业务。",
    )

    doc.save(str(DOC_PATH))
    print(DOC_PATH)


if __name__ == "__main__":
    main()
