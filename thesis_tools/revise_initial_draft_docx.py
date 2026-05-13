from __future__ import annotations

from copy import deepcopy
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.shared import Inches, Pt
from docx.table import Table
from docx.text.paragraph import Paragraph

from polish_full_thesis_revision import apply_full_revision_cleanup


ROOT = Path(__file__).resolve().parents[1]
THESIS_DIR = ROOT / "毕业论文"
SOURCE_DOCX = THESIS_DIR / "刘泉宏-初稿.docx"
OUTPUT_DOCX = THESIS_DIR / "刘泉宏-初稿_修订版.docx"
CHANGELOG_PATH = THESIS_DIR / "刘泉宏-初稿_修改说明.md"
FIG_DIR = ROOT / "thesis_clean_figures"


NS_W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"


def iter_block_items(parent):
    body = parent.element.body
    for child in body.iterchildren():
        if child.tag == f"{NS_W}p":
            yield Paragraph(child, parent)
        elif child.tag == f"{NS_W}tbl":
            yield Table(child, parent)


def delete_block(block) -> None:
    elem = block._element
    parent = elem.getparent()
    if parent is not None:
        parent.remove(elem)


def delete_paragraph(paragraph: Paragraph) -> None:
    delete_block(paragraph)
    paragraph._p = paragraph._element = None


def insert_paragraph_before(paragraph: Paragraph, text: str = "", style: str = "Normal") -> Paragraph:
    new_p = OxmlElement("w:p")
    paragraph._p.addprevious(new_p)
    new_para = Paragraph(new_p, paragraph._parent)
    new_para.style = style
    if text:
        new_para.add_run(text)
    return new_para


def insert_paragraph_after(paragraph: Paragraph, text: str = "", style: str = "Normal") -> Paragraph:
    new_p = OxmlElement("w:p")
    paragraph._p.addnext(new_p)
    new_para = Paragraph(new_p, paragraph._parent)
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


def find_paragraph(doc: Document, text: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip() == text:
            return p
    raise ValueError(f"paragraph not found: {text}")


def find_paragraph_start(doc: Document, start: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip().startswith(start):
            return p
    raise ValueError(f"paragraph starting with '{start}' not found")


def replace_paragraph_start(
    doc: Document,
    old_start: str,
    new_text: str,
    style: str | None = None,
    required: bool = True,
) -> None:
    try:
        p = find_paragraph_start(doc, old_start)
    except ValueError:
        if required:
            raise
        return
    p.text = new_text
    if style:
        p.style = style


def has_drawing(paragraph: Paragraph) -> bool:
    return bool(paragraph._element.xpath(".//w:drawing"))


def insert_figure_for_caption(doc: Document, caption: str, filename: str, width_inches: float = 5.8) -> None:
    fig_path = FIG_DIR / filename
    if not fig_path.exists():
        raise FileNotFoundError(fig_path)

    caption_para = find_paragraph(doc, caption)
    prev = caption_para._p.getprevious()
    if prev is not None and prev.tag == f"{NS_W}p":
        prev_para = Paragraph(prev, caption_para._parent)
        if has_drawing(prev_para):
            delete_paragraph(prev_para)

    pic_para = insert_paragraph_before(caption_para, "", "Normal")
    pic_para.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pic_para.paragraph_format.first_line_indent = Pt(0)
    pic_para.paragraph_format.space_before = Pt(6)
    pic_para.paragraph_format.space_after = Pt(6)
    run = pic_para.add_run()
    run.add_picture(str(fig_path), width=Inches(width_inches))

    caption_para.alignment = WD_ALIGN_PARAGRAPH.CENTER
    caption_para.paragraph_format.first_line_indent = Pt(0)
    caption_para.paragraph_format.space_before = Pt(0)
    caption_para.paragraph_format.space_after = Pt(12)


def replace_all_text(doc: Document, replacements: list[tuple[str, str]]) -> None:
    for p in doc.paragraphs:
        text = p.text
        new_text = text
        for old, new in replacements:
            new_text = new_text.replace(old, new)
        if new_text != text:
            p.text = new_text

    for table in doc.tables:
        for row in table.rows:
            for cell in row.cells:
                for p in cell.paragraphs:
                    text = p.text
                    new_text = text
                    for old, new in replacements:
                        new_text = new_text.replace(old, new)
                    if new_text != text:
                        p.text = new_text


def get_body_children(doc: Document):
    return [child for child in doc.element.body.iterchildren() if child.tag in (f"{NS_W}p", f"{NS_W}tbl")]


def find_child_index_by_paragraph_text(doc: Document, text: str) -> int:
    children = get_body_children(doc)
    for idx, child in enumerate(children):
        if child.tag == f"{NS_W}p" and Paragraph(child, doc).text.strip() == text:
            return idx
    raise ValueError(f"body child not found for paragraph: {text}")


def copy_block_range(doc: Document, start_text: str, end_text_exclusive: str) -> list:
    children = get_body_children(doc)
    start_idx = find_child_index_by_paragraph_text(doc, start_text)
    end_idx = find_child_index_by_paragraph_text(doc, end_text_exclusive)
    return [deepcopy(child) for child in children[start_idx:end_idx]]


def remove_block_range(doc: Document, start_text: str, end_text_exclusive: str) -> None:
    children = get_body_children(doc)
    start_idx = find_child_index_by_paragraph_text(doc, start_text)
    end_idx = find_child_index_by_paragraph_text(doc, end_text_exclusive)
    for child in children[start_idx:end_idx]:
        child.getparent().remove(child)


def insert_blocks_before(anchor: Paragraph, blocks: list) -> None:
    for block in blocks:
        anchor._p.addprevious(deepcopy(block))


def collect_paragraphs_between(doc: Document, start_text: str, end_text_exclusive: str) -> list[Paragraph]:
    start = False
    result: list[Paragraph] = []
    for block in iter_block_items(doc):
        if isinstance(block, Paragraph):
            text = block.text.strip()
            if text == start_text:
                start = True
            if start:
                if text == end_text_exclusive:
                    break
                result.append(block)
    return result


def rewrite_front_matter(doc: Document) -> None:
    replace_paragraph_start(
        doc,
        "针对这一缺口，本研究围绕桥梁振动监测数据的全生命周期管理",
        "针对桥梁监测系统在通用性与可迁移性、实时服务能力以及运维业务协同性方面存在的不足，本文围绕桥梁振动监测数据的全生命周期管理，设计并实现了一套基于 ASP.NET Core Web API 与 Vue 3 技术栈的数据管理服务器系统。系统采用前后端分离架构：后端以 ASP.NET Core Web API 搭建业务服务层，通过 Entity Framework Core 实施对象关系映射与数据持久化，并引入 SignalR 实现基于 WebSocket 的实时数据推送；前端基于 Vue 3 框架，结合 Element Plus 与 ECharts 构建可视化管理界面，覆盖桥梁档案管理、实时监测、历史分析、报警处置和运维支撑等核心场景。"
    )
    replace_paragraph_start(
        doc,
        "关键词：",
        "关键词：桥梁健康监测；数据管理服务器；ASP.NET Core；SignalR；Vue 3；前后端分离；业务闭环管理"
    )
    replace_paragraph_start(
        doc,
        "To address this gap, this study focuses on the lifecycle management",
        "To address the shortcomings of limited portability, weak real-time service capability, and insufficient operational collaboration in existing bridge monitoring systems, this study focuses on the lifecycle management of bridge vibration monitoring data and designs a data management server based on the ASP.NET Core Web API and Vue 3 technology stack. The system adopts a front-end and back-end separated architecture. The back end uses ASP.NET Core Web API, Entity Framework Core, and SignalR to provide standardized data services, persistent storage, and real-time push capability, while the front end uses Vue 3 together with Element Plus and ECharts to support dashboard display, real-time monitoring, historical analysis, alarm handling, and maintenance coordination."
    )
    replace_paragraph_start(
        doc,
        "Keywords:",
        "Keywords: Bridge Health Monitoring; Data Management Server; ASP.NET Core; SignalR; Vue 3; Front-end and Back-end Separation; Closed-loop Management"
    )

    replace_paragraph_start(
        doc,
        "在理论意义方面，本文围绕桥梁振动监测数据的全生命周期管理这一具体场景",
        "在理论意义方面，本文围绕桥梁振动监测数据的全生命周期管理这一具体场景，对监测数据的接入、存储、查询分析、实时推送和报警处理等环节进行了系统化梳理，并将业务处理流程、数据结构组织和系统架构设计结合起来展开讨论。论文强调以标准化 Web 服务承载桥梁监测管理业务，并将监测—判断—处置—反馈的业务闭环作为系统设计主线，从而对桥梁监测后端的软件架构研究形成较为完整的工程化表达。"
    )
    replace_paragraph_start(
        doc,
        "在实践意义方面，本文设计并实现的桥梁振动数据管理服务器系统",
        "在实践意义方面，本文设计并实现的桥梁振动数据管理服务器系统，有助于缓解现有监测管理中数据分散存储、实时服务能力不足和运维业务流程协同性较弱等问题。系统通过 RESTful API 统一数据服务接口，通过 SignalR 实现实时数据推送，并以报警管理、养护任务和维修记录联动机制支撑业务闭环管理，为桥梁监测工程中的数据管理提供了一套具备工程可实现性的软件方案。"
    )
    replace_paragraph_start(
        doc,
        "从国外发展情况来看",
        "从国外发展情况来看，欧美和日本等国家自20世纪80年代起已在多座大型桥梁上部署了永久性监测系统，英国 Foyle 大桥、丹麦 Great Belt 大桥和日本明石海峡大桥等均建立了较为完善的监测体系，在传感器布设、数据采集硬件可靠性及结构评估算法方面积累了丰富经验。但需要指出的是，这些早期系统的软件平台多为定制开发，通用性和可迁移性不足，且数据管理架构多基于传统桌面应用或早期 Web 技术，在面向现代 Web 服务的数据接口标准化与实时推送能力方面仍存在明显差距。"
    )
    replace_paragraph_start(
        doc,
        "从国内来看",
        "从国内来看，围绕桥梁健康监测系统的整体方案设计已有一系列探索。有研究以东莞东江大桥为对象，提出了涵盖自动化采集、巡检养护管理、数据存储管理、结构预警与安全评估等六大子系统的方案，采用 C/S 与 B/S 混合架构，数据管理层以离线归档和定期评估为主。也有研究从物联网视角出发构建城市桥群监测平台，将系统划分为感知层、网络层和平台层，由平台层承担设备管理、大数据分析和监测预警等功能。"
    )
    replace_paragraph_start(
        doc,
        "但同样需要看到",
        "但同样需要看到，现有研究多数仍聚焦于传感器硬件选型、测点布设优化和信号处理算法等环节，对监测数据管理服务器的软件架构设计关注相对不足。已有的 Web 系统实践多面向通用管理场景，尚未充分考虑桥梁监测数据在实时性、多源异构接入和业务协同方面的特殊需求。在报警管理方面，现有系统多停留在阈值触发层面，对于报警记录的持久化管理、人工确认流程以及与养护任务的工作流衔接，仍缺少系统化的软件实现说明。"
    )
    replace_paragraph_start(
        doc,
        "综合来看",
        "综合来看，现有研究虽然在监测方案、传感器选型和分析方法方面积累了较多成果，但针对桥梁监测数据管理服务器的软件架构设计仍缺乏完整覆盖，尤其是在多源数据统一接入、实时服务能力和运维业务协同三个方面仍存在明显不足。本文正是在这一研究空白下，尝试给出一套更强调标准化、实时化和业务闭环的后端实现方案。"
    )
    replace_paragraph_start(
        doc,
        "针对上述指出的现有研究中存在的通用性不足",
        "针对上述指出的现有研究中存在的通用性不足、实时服务能力弱、业务协同性差等问题，本文从三个方面进行回应：第一，采用 ASP.NET Core 标准分层架构与 RESTful API 设计，提高系统的通用性和可迁移性；第二，引入 SignalR 实时通信框架，实现监测数据的主动推送，弥补传统轮询方式的实时性短板；第三，构建涵盖报警识别、养护任务派发、维修记录回填的完整业务闭环，强化运维协同能力。全文共分为七章，各章分别围绕问题提出、技术回应、需求落地、概要设计、详细实现、测试验证和总结展望展开。"
    )

    replace_paragraph_start(
        doc,
        "后端技术框架的选型直接影响系统的开发效率",
        "后端技术框架的选型直接影响系统的开发效率、代码的可维护性以及架构的清晰度。结合绪论中提出的三类问题可以看出，本系统的技术选型不仅要支撑常规接口开发，还必须同时回应通用性与可迁移性、实时服务能力以及业务协同性这三个目标：ASP.NET Core 负责提供跨平台、标准化和分层化的服务基础，SignalR 负责支撑监测数据的实时广播，而以控制器、服务和数据访问层组织起来的后端结构，则用于承载报警、任务和维修记录之间的业务协同。"
    )
    replace_paragraph_start(
        doc,
        "在项目开发前分析本课题时",
        "在项目开发前分析本课题时，可以发现桥梁振动数据管理服务器的业务链条较长。后端既要处理桥梁与传感器档案、监测数据和用户权限等基础信息，也要处理实时数据推送、报警判断与养护任务联动等流程。因此，技术选型不能只看接口开发是否方便，还要看是否便于组织对象关系、实时数据链路和运维闭环流程。"
    )
    replace_paragraph_start(
        doc,
        "基于以上考虑，系统后端最终采用",
        "基于以上考虑，系统后端最终采用 ASP.NET Core Web API 作为基础开发框架，采用 Entity Framework Core 与 SQL Server 作为数据访问与存储方案。其中，ASP.NET Core Web API 便于进行工程整合与分层组织，Entity Framework Core 便于完成常规持久化开发，SQL Server 适合保存系统中的结构化业务数据；配合 SignalR 后，可形成“标准化接口 + 实时推送 + 闭环业务处理”的完整后端技术体系。"
    )
    replace_paragraph_start(
        doc,
        "数据实时通信是桥梁监测系统区别于一般管理系统的关键特性之一。",
        "数据实时通信是桥梁监测系统区别于一般管理系统的关键特性之一，也是本文用以回应“实时服务能力弱”问题的核心技术抓手。当传感器采集到新的监测数据时，系统不仅要完成落库，还需要及时将有效结果推送到前端监测页面，使监测人员能够即时掌握桥梁运行状态，并在异常发生时尽快进入处置流程。"
    )
    replace_paragraph_start(
        doc,
        "ASP.NET Core SignalR是微软提供的实时Web通信库",
        "ASP.NET Core SignalR 是微软提供的实时 Web 通信库，它抽象了 WebSocket、Server-Sent Events 和长轮询等多种传输机制，为开发者提供了一致的远程过程调用编程模型。相较于直接使用原生 WebSocket，SignalR 的优势在于无需开发者手动处理连接协商、心跳维持、断线重连和协议降级等底层细节，这些复杂逻辑均由框架封装，能够更稳定地支撑桥梁监测场景下的实时广播需求。"
    )

    replace_paragraph_start(
        doc,
        "本系统主要面向桥梁振动监测数据的集中化管理场景。",
        "本系统主要面向桥梁振动监测数据的集中化管理场景。从业务参与关系来看，系统的外部参与者主要包括系统管理员、数据监测工程师和一般操作人员三类主体。系统管理员负责系统运行参数配置、用户权限分配以及桥梁与传感器档案维护；数据监测工程师负责查看实时监测数据和历史趋势、处理系统生成的报警信息并分配养护任务；一般操作人员则参与维修记录录入和基础支撑操作。"
    )
    replace_paragraph_start(
        doc,
        "从核心业务内容来看",
        "从核心业务内容来看，桥梁、传感器、传感器数据、报警记录、养护任务和维修记录构成了本系统最重要的业务实体。其中，桥梁实体用于承载监测对象的基本信息和结构参数；传感器实体用于表述监测设备的基本属性及其与桥梁的关联关系；传感器数据实体负责存储各时间点的监测数值；报警记录实体用于沉淀异常事件的判断结果和处理状态；养护任务和维修记录实体则负责连接异常识别与日常养护管理。"
    )
    replace_paragraph_start(
        doc,
        "进一步来看",
        "进一步来看，桥梁振动数据管理系统的关键不仅在于监测数据能否被正确存储，更在于数据能否在不同业务环节之间稳定流转。传感器数据从接入、解析、实时推送，到触发报警判断、生成报警记录、分配养护任务，再到维修执行与结果回填，构成了一条完整的“监测—判断—处置—反馈”业务链条。因此，本系统并非若干独立页面功能的简单拼接，而是以业务闭环管理作为需求分析主线。"
    )
    replace_paragraph_start(
        doc,
        "在明确总体业务场景和参与者角色的基础上",
        "在明确总体业务场景和参与者角色的基础上，可以进一步梳理各类角色在实际业务中需要与系统发生的交互。系统管理员的核心活动围绕系统配置和基础档案维护展开，与之对应的功能需求主要集中在用户与权限管理、桥梁与传感器管理两个方面。数据监测工程师的核心活动围绕数据查看、分析和异常处置展开，与之对应的功能需求主要集中在监测数据管理、历史数据分析、报警管理和实时数据推送四个方面。与此同时，养护任务与维修记录需求并不是独立模块，而是业务闭环在执行层面的延伸。"
    )

    replace_paragraph_start(
        doc,
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标",
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但结合全文主线来看，系统仍有三方面不足。第一，通用性与可迁移性虽然通过 ASP.NET Core 标准化架构得到提升，但当前实现仍主要面向毕业设计环境，尚未经历多项目、多现场的长期迁移验证。第二，实时服务能力已经通过 SignalR 推送链路得到初步验证，但在高并发、复杂网络波动和真实现场设备条件下的稳定性仍需进一步测试。第三，业务协同性虽然已经实现了报警、任务和维修记录之间的闭环衔接，但报警策略与运维流程的自动化、智能化程度仍有提升空间。"
    )
    replace_paragraph_start(
        doc,
        "后续工作可从以下方向深化：",
        "后续工作可从以下方向深化：一是进一步验证和增强系统的可迁移性，在接入真实桥梁监测场景的同时保持现有标准化后端结构不变，提升工程复用能力；二是围绕实时服务能力继续优化 SignalR 推送链路、消息缓存与容错机制，提高复杂工况下的端到端稳定性；三是在现有报警—任务—维修记录闭环基础上，引入更智能的报警判定、任务编排和分析决策机制，持续提升系统的业务协同水平。"
    )

    replace_paragraph_start(
        doc,
        "系统后端基于ASP.NET Core 6.0框架",
        "系统后端基于 ASP.NET Core 6.0 框架，采用控制器—服务—数据访问的分层组织方式。入口文件 Program.cs 中完成控制器注册、Entity Framework Core 上下文配置、JWT 认证、跨域策略、SignalR 服务以及模拟器 WebSocket 中间件等核心能力的装配，为后续功能模块提供统一运行基础。",
        required=False,
    )


def renumber_captions_and_references(doc: Document) -> None:
    caption_map = {
        "图1 用户与权限管理用例图": "图3-1 用户与权限管理用例图",
        "图2 桥梁信息管理用例图": "图3-2 桥梁信息管理用例图",
        "图3 传感器与类型管理用例图": "图3-3 传感器与类型管理用例图",
        "图4 监测数据接入与存储用例图": "图3-4 监测数据接入与存储用例图",
        "图5 传感器数据模拟器驱动的数据接入流程图": "图3-5 传感器数据模拟器驱动的数据接入流程图",
        "图6 养护任务与维修记录用例图": "图3-6 养护任务与维修记录用例图",
        "图7 工作台、统计与系统支撑用例图": "图3-7 工作台、统计与系统支撑用例图",
        "图8 系统总体架构图": "图4-1 系统总体架构图",
        "图9 系统分层模块图": "图4-2 系统分层模块图",
        "图10 模拟监测数据接入与处理流程图": "图4-3 模拟监测数据接入与处理流程图",
        "图11 历史数据分析与导出流程图": "图4-4 历史数据分析与导出流程图",
        "图12 系统核心实体关系图": "图4-5 系统核心实体关系图",
    }
    replace_all_text(doc, list(caption_map.items()))


def restructure_database_sections(doc: Document) -> None:
    blocks = copy_block_range(doc, "4.4.2 用户与权限相关表设计", "系统详细设计与实现")
    remove_block_range(doc, "4.4.2 用户与权限相关表设计", "系统详细设计与实现")

    chapter5 = find_paragraph(doc, "系统详细设计与实现")
    chapter5.text = "第五章 系统详细设计与实现"
    chapter5.style = "Heading 1"

    # Tighten chapter 4 database design.
    replace_paragraph_start(
        doc,
        "数据库设计围绕系统的实际业务对象展开",
        "数据库设计围绕系统的实际业务对象展开，既要支撑用户认证、桥梁与传感器档案管理，又要支撑模拟监测数据接入、报警判断、养护处置、桥梁分析和系统日志记录。按照概要设计的写作边界，本节重点说明核心实体、关系组织和建模思路，字段级表结构细节统一放在第5章数据库表详细设计中展开。"
    )
    replace_paragraph_start(
        doc,
        "在设计思路上",
        "在设计思路上，用户权限数据、桥梁设备数据、监测数据和运维数据分别按对象职责建模；各实体之间通过主键、外键和必要索引建立关联；其中 SensorData 采用宽表结构统一保存多类型监测值，以适应温度、湿度、风速、振动、位移、应变和交通等异构数据的统一接入。概要设计关注实体如何协同支撑业务链路，详细字段和约束则在后续详细设计章节中进一步说明。"
    )

    fig45 = find_paragraph(doc, "图4-5 系统核心实体关系图")
    add_body_paragraph(fig45, "从实体组织看，用户、角色与权限共同构成认证授权子域，桥梁、传感器类型、传感器与监测数据构成监测数据子域，报警记录、养护任务和维修记录构成运维处置子域。三类子域通过桥梁与传感器这两个关键实体连接起来，形成从数据接入到异常处置再到结果回填的完整业务主链。")
    add_body_paragraph(fig45, "为了避免在概要设计中展开过多字段级细节，后续 4.4.2 至 4.4.5 中涉及的具体表结构定义统一调整至第 5 章作为“5.11 数据库表详细设计”进行说明。")

    add_heading(chapter5, "4.5 系统静态结构设计", 2)
    add_body_paragraph(chapter5, "从静态结构看，系统中的核心协作对象可概括为三类：第一类是面向外部提供接口的控制器与通信端点，如 BridgeController、AlarmController、HistoryDataController 和 SensorDataHub；第二类是承担领域规则与流程编排的服务类，如 BridgeService、AlarmService、SensorMonitoringService、HistoryDataService 和 RealTimeDataService；第三类是负责持久化表达的实体与上下文，如 Bridge、Sensor、SensorData、AlarmRecord、MaintenanceTask 以及 BridgeDbContext。")
    add_body_paragraph(chapter5, "这类静态结构设计能够直观体现控制层、业务层与数据层的职责边界，也与系统在 ASP.NET Core 中采用的依赖注入和分层组织方式保持一致。")
    add_caption(chapter5, "图4-6 系统核心类图")

    add_heading(chapter5, "4.6 报警闭环流程设计", 2)
    add_body_paragraph(chapter5, "为了进一步体现本课题对“业务协同性弱”问题的回应，有必要从更高视角描述报警后的闭环处理流程。系统在识别到监测数据超限后，先由报警模块生成并广播报警记录，再由监测工程师完成确认与分派，随后转入养护任务执行和维修记录回填环节，最终形成可追溯的处置结果。")
    add_body_paragraph(chapter5, "该流程将实时监测、异常识别、任务编排和现场执行串联起来，是系统实现业务闭环管理的关键支撑。")
    add_caption(chapter5, "图4-7 报警处置与养护闭环流程图")

    add_heading(chapter5, "4.7 本章小结", 2)
    add_body_paragraph(chapter5, "本章围绕系统总体架构、分层模块、接口通信、数据库概要设计和静态结构设计展开说明，重点突出了标准化接口、实时推送链路以及报警处置闭环在系统架构中的位置。与后续章节的关系上，第4章负责解释“为什么这样设计”，第5章则进一步说明“这些设计如何落到具体实现与字段结构上”。")

    # Insert chapter 5 subsection before current 5.10, then rename old 5.10 -> 5.12.
    simulator_heading = find_paragraph_start(doc, "5.10 传感器数据模拟器联调实现")
    add_heading(simulator_heading, "5.11 数据库表详细设计", 2)
    add_body_paragraph(simulator_heading, "在概要设计阶段，数据库部分主要说明了核心实体及其关系组织方式。为了保证详细设计层面的完整性，本节进一步给出系统主要业务表的字段、主外键和作用说明，使数据模型能够与前文的业务模块实现形成一一对应。")
    add_body_paragraph(simulator_heading, "本节内容承接原第四章数据库设计中的字段级结构定义，按照认证授权、桥梁设备、监测分析以及报警运维四类对象重新组织，以体现“概要设计讲关系与结构，详细设计讲字段与约束”的写作边界。")
    insert_blocks_before(simulator_heading, blocks)
    simulator_heading.text = "5.12 传感器数据模拟器联调实现"

    # Renumber copied subsections and table captions.
    between = collect_paragraphs_between(doc, "5.11 数据库表详细设计", "5.12 传感器数据模拟器联调实现")
    replacements = {
        "4.4.2 用户与权限相关表设计": "5.11.1 用户与权限相关表设计",
        "4.4.3 桥梁与传感器相关表设计": "5.11.2 桥梁与传感器相关表设计",
        "4.4.4 桥梁与传感器相关表设计": "5.11.3 监测数据与分析相关表设计",
        "4.4.5 报警、维护与系统支撑相关表设计": "5.11.4 报警、维护与系统支撑相关表设计",
    }
    table_no = 1
    last_suffix = ""
    for p in between:
        text = p.text.strip()
        if text in replacements:
            p.text = replacements[text]
            p.style = "Heading 3"
        elif text.startswith("续表4-"):
            suffix = text.split(" ", 1)[1] if " " in text else text
            p.text = f"续表5-{max(table_no - 1, 1)} {suffix}"
        elif text.startswith("表4-"):
            suffix = text.split(" ", 1)[1] if " " in text else text
            if suffix == last_suffix:
                p.text = f"续表5-{max(table_no - 1, 1)} {suffix}"
            else:
                p.text = f"表5-{table_no} {suffix}"
                last_suffix = suffix
                table_no += 1


def insert_and_refresh_figures(doc: Document) -> None:
    figures = [
        ("图3-1 用户与权限管理用例图", "fig3_2.png"),
        ("图3-2 桥梁信息管理用例图", "fig3_3.png"),
        ("图3-3 传感器与类型管理用例图", "fig3_4.png"),
        ("图3-4 监测数据接入与存储用例图", "fig3_5.png"),
        ("图3-5 传感器数据模拟器驱动的数据接入流程图", "fig3_11.png"),
        ("图3-6 养护任务与维修记录用例图", "fig3_9.png"),
        ("图3-7 工作台、统计与系统支撑用例图", "fig3_10.png"),
        ("图4-1 系统总体架构图", "fig4_1.png"),
        ("图4-2 系统分层模块图", "fig4_2.png"),
        ("图4-3 模拟监测数据接入与处理流程图", "fig4_3.png"),
        ("图4-4 历史数据分析与导出流程图", "fig4_4.png"),
        ("图4-5 系统核心实体关系图", "fig4_5.png"),
        ("图4-6 系统核心类图", "fig4_6.png"),
        ("图4-7 报警处置与养护闭环流程图", "fig3_12.png"),
        ("图5-1 登录认证时序图", "fig5_1.png"),
        ("图5-2 模拟器发送数据时序图", "fig5_2.png"),
        ("图5-3 报警转养护任务时序图", "fig5_3.png"),
    ]
    for caption, filename in figures:
        insert_figure_for_caption(doc, caption, filename, 5.8)


def finalize_heading_and_table_fixes(doc: Document) -> None:
    replace_paragraph_start(
        doc,
        "5.3桥梁与传感器管理实现",
        "5.3 桥梁与传感器管理实现",
        required=False,
    )

    bridge_analysis = find_paragraph_start(doc, "5.9 桥梁分析、联动统计与系统日志实现")
    add_heading(bridge_analysis, "5.9 前端页面组织与交互实现", 2)
    add_body_paragraph(bridge_analysis, "前端页面围绕桥梁监测数据管理的核心业务展开组织，主要包括 Dashboard、RealtimeMonitor、HistoryAnalysis、AlarmManagement、BridgeOverview、MaintenanceTaskManagement、MaintenanceRecordManagement、MyWorkspace 和 SystemLogManagement 等视图。各页面按业务职责划分清晰，既能通过统一导航形成完整工作流，又能通过共享用户状态和通用组件保持一致的交互体验。")
    add_body_paragraph(bridge_analysis, "在实现层面，前端基于 Vue 3、Element Plus 和 ECharts 组织页面结构、表单交互与数据图表展示，并通过 Axios 和 SignalR 分别对接后端的 RESTful API 与实时推送链路。这种组织方式使历史分析、实时监测和报警处置既相互独立，又能围绕同一桥梁对象形成联动。")
    bridge_analysis.text = "5.10 桥梁分析、联动统计与系统日志实现"

    table_caption_map = {
        "表5-1 用户表（User）结构设计": "表5-1 用户表（User）结构设计",
        "续表5-1 用户表（User）结构设计": "续表5-1 用户表（User）结构设计",
        "表5-2 角色表（Role）结构设计": "表5-2 角色表（Role）结构设计",
        "表5-3 权限表（Permission）结构设计": "表5-3 权限表（Permission）结构设计",
        "表5-4 用户角色关联表（UserRole）结构设计": "表5-4 用户角色关联表（UserRole）结构设计",
        "表5-5 角色权限关联表（RolePermission）结构设计": "表5-5 角色权限关联表（RolePermission）结构设计",
        "表5-6 桥梁表（Bridge）结构设计": "表5-6 桥梁表（Bridge）结构设计",
        "表5-7 桥梁表（Bridge）结构设计": "续表5-6 桥梁表（Bridge）结构设计",
        "表5-8 传感器类型表（SensorType）结构设计": "表5-7 传感器类型表（SensorType）结构设计",
        "表5-9 传感器表（Sensor）结构设计": "表5-8 传感器表（Sensor）结构设计",
        "表5-10 传感器数据表（SensorData）结构设计": "表5-9 传感器数据表（SensorData）结构设计",
        "表5-11 分析类型表（AnalysisType）结构设计": "表5-10 分析类型表（AnalysisType）结构设计",
        "表5-12 桥梁分析数据表（BridgeAnalysisData）结构设计": "表5-11 桥梁分析数据表（BridgeAnalysisData）结构设计",
        "表5-13 报警记录表（AlarmRecord）结构设计": "表5-12 报警记录表（AlarmRecord）结构设计",
        "表5-14 养护任务表（MaintenanceTask）结构设计": "表5-13 养护任务表（MaintenanceTask）结构设计",
        "表5-15 维修记录表（MaintenanceRecord）结构设计": "表5-14 维修记录表（MaintenanceRecord）结构设计",
        "续表5-14 维修记录表（MaintenanceRecord）结构设计": "续表5-14 维修记录表（MaintenanceRecord）结构设计",
        "表5-16 系统日志表（SystemLog）结构设计": "表5-15 系统日志表（SystemLog）结构设计",
    }
    for p in doc.paragraphs:
        text = p.text.strip()
        if text in table_caption_map:
            p.text = table_caption_map[text]


def apply_ai_history_analysis_updates(doc: Document) -> None:
    replace_paragraph_start(
        doc,
        "针对桥梁监测系统在通用性与可迁移性、实时服务能力以及运维业务协同性方面存在的不足",
        "针对桥梁监测系统在通用性与可迁移性、实时服务能力以及运维业务协同性方面存在的不足，本文围绕桥梁振动监测数据的全生命周期管理，设计并实现了一套基于 ASP.NET Core Web API 与 Vue 3 技术栈的数据管理服务器系统。系统采用前后端分离架构：后端以 ASP.NET Core Web API 搭建业务服务层，通过 Entity Framework Core 实施对象关系映射与数据持久化，并引入 SignalR 实现基于 WebSocket 的实时数据推送；前端基于 Vue 3 框架，结合 Element Plus 与 ECharts 构建可视化管理界面，覆盖桥梁档案管理、实时监测、历史分析、AI 历史分析、报警处置和运维支撑等核心场景。",
    )
    replace_paragraph_start(
        doc,
        "测试结果显示，系统能够稳定完成用户认证、桥梁与传感器信息管理、监测数据查询与统计、报警记录处理以及基于SignalR的实时数据推送等核心业务流程。",
        "测试结果显示，系统能够稳定完成用户认证、桥梁与传感器信息管理、监测数据查询与统计、AI 历史分析、报警记录处理以及基于 SignalR 的实时数据推送等核心业务流程。总体而言，该工作在提升桥梁监测数据管理的规范性、分析辅助能力和业务闭环完整性上达到了预期目标，为桥梁结构健康监测领域的数据管理服务器软件实现提供了一个有参考价值的工程实践方案。",
    )
    replace_paragraph_start(
        doc,
        "To address the shortcomings of limited portability, weak real-time service capability, and insufficient operational collaboration in existing bridge monitoring systems",
        "To address the shortcomings of limited portability, weak real-time service capability, and insufficient operational collaboration in existing bridge monitoring systems, this study focuses on the lifecycle management of bridge vibration monitoring data and designs a data management server based on the ASP.NET Core Web API and Vue 3 technology stack. The system adopts a front-end and back-end separated architecture. The back end uses ASP.NET Core Web API, Entity Framework Core, and SignalR to provide standardized data services, persistent storage, and real-time push capability, while the front end uses Vue 3 together with Element Plus and ECharts to support dashboard display, real-time monitoring, historical analysis, AI-assisted historical analysis, alarm handling, and maintenance coordination.",
    )
    replace_paragraph_start(
        doc,
        "Test results demonstrate that the system reliably supports key workflows",
        "Test results demonstrate that the system reliably supports key workflows, including user authentication, bridge and sensor data management, monitoring data query and statistics, AI-assisted historical analysis, alarm record processing, and SignalR-based real-time data push. Overall, the implemented system meets the expected goals of improving the standardization, analytical assistance capability, and business-loop integrity of bridge monitoring data management. The work offers a practical engineering reference for data management server implementation in the field of bridge structural health monitoring.",
    )
    replace_paragraph_start(
        doc,
        "在明确总体业务场景和参与者角色的基础上",
        "在明确总体业务场景和参与者角色的基础上，可以进一步梳理各类角色在实际业务中需要与系统发生的交互。系统管理员的核心活动围绕系统配置和基础档案维护展开，与之对应的功能需求主要集中在用户与权限管理、桥梁与传感器管理两个方面。数据监测工程师的核心活动围绕数据查看、分析和异常处置展开，与之对应的功能需求主要集中在监测数据管理、历史数据分析、AI 历史分析、报警管理和实时数据推送五个方面。与此同时，养护任务与维修记录需求并不是独立模块，而是业务闭环在执行层面的延伸。",
    )

    history_ai_anchor = find_paragraph(doc, "3.2.5 养护任务与维修记录需求")
    add_heading(history_ai_anchor, "3.2.5 历史数据分析与 AI 分析需求", 3)
    add_body_paragraph(
        history_ai_anchor,
        "当前项目中的历史分析功能由两部分构成：一部分是 HistoryDataController 与 HistoryDataService 提供的分页查询、时间聚合、统计分析、多传感器对比以及 CSV、Excel 导出；另一部分是新增的 HistoryAiController 与 HistoryAiAnalysisService 提供的 AI 历史分析能力。前者面向结构化查询与可视化回溯，后者面向对历史监测数据的解释、归纳和风险辅助判断，两者共同组成历史分析页面的完整业务能力。",
    )
    add_body_paragraph(
        history_ai_anchor,
        "根据当前项目实现，AI 历史分析请求包含桥梁编号、传感器编号集合、起止时间以及分析范围四类核心参数，其中分析范围支持“所选传感器”“同类传感器”和“整桥传感器”三种模式。系统需要先从 SensorData 中提取对应时段的数据摘要，再调用外部大模型服务生成结构化分析结果，并支持按会话编号恢复分析上下文、继续追问以及导出 Markdown 报告。因此，本模块的需求不仅是补充一个智能问答入口，更是把历史数据回溯、分析结果沉淀和运维决策辅助整合进同一条分析链路。",
    )
    find_paragraph(doc, "3.2.5 养护任务与维修记录需求").text = "3.2.6 养护任务与维修记录需求"
    find_paragraph(doc, "3.2.6 工作台、统计分析与系统日志需求").text = "3.2.7 工作台、统计分析与系统日志需求"

    fig42 = find_paragraph(doc, "图4-2 系统分层模块图")
    add_body_paragraph(
        fig42,
        "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI 分析结果展示以及任务与日志页面的统一交互；接口与通信层负责 RESTful API、SignalR 和 WebSocket 三类通信入口；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和 AI 历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。",
    )
    add_body_paragraph(
        fig42,
        "其中，AI 历史分析并未脱离现有系统另行实现，而是作为历史分析模块的纵向扩展接入既有分层架构。控制层通过 HistoryAiController 暴露分析、追问、会话恢复和报告导出接口，服务层通过 HistoryAiAnalysisService 完成历史数据摘要构建、外部模型调用、结果解析、会话缓存与分析记录落库，使该能力能够与原有分析、报警和桥梁评估模块协同工作。",
    )

    fig43 = find_paragraph(doc, "图4-3 模拟监测数据接入与处理流程图")
    add_body_paragraph(
        fig43,
        "除实时接入链路外，系统还包含面向历史分析场景的 AI 通信链路。前端历史分析页面通过 HTTP 调用 `api/history-ai/analyze`、`api/history-ai/follow-up`、`api/history-ai/session/{sessionId}` 和 `api/history-ai/export/{sessionId}` 等接口，后端在完成权限校验后，利用 Program.cs 中注册的命名 HttpClient 向外部大模型服务发起请求，并通过 MemoryCache 保存分析会话。这样的设计保证了 AI 分析能力能够复用现有认证、日志和分析记录体系，而不是形成游离于系统之外的独立功能。",
    )

    replace_paragraph_start(
        doc,
        "历史数据模块由 HistoryDataController 和 HistoryDataService 负责。",
        "历史数据分析与导出功能由结构化分析链路和 AI 分析链路共同组成。结构化分析部分由 HistoryDataController 和 HistoryDataService 负责，控制器暴露 `paged`、`aggregation/{sensorId}`、`statistics/{sensorId}`、`comparison`、`export/csv` 和 `export/excel` 等接口，服务层根据筛选条件执行分页查询、指标聚合、多传感器对比以及文件导出。前端 HistoryAnalysis 页面利用这些接口进行条件筛选、统计卡片展示和趋势图对比，满足对历史数据回溯与对外导出的基础需求。",
    )
    section57 = find_paragraph(doc, "5.7 报警管理与处置实现")
    add_body_paragraph(
        section57,
        "在此基础上，项目新增了 HistoryAiController 与 HistoryAiAnalysisService 组成的 AI 历史分析模块。用户在历史分析页面选择桥梁、传感器、时间范围和分析范围后，后端会先校验传感器归属关系，再从 SensorData 中提取对应时段的数据点，按传感器构建统计摘要、阈值窗口和异常片段信息，随后通过配置在 `AiAnalysis` 节中的外部模型参数发起分析请求。服务端对返回内容进行 JSON 解析后，生成包含摘要、风险等级、总体结论、异常发现、趋势分析、养护建议、巡检建议和评分结果的结构化报告。",
    )
    add_body_paragraph(
        section57,
        "为保证分析结果可追溯，系统会把分析类型与分析结果写入 AnalysisType 和 BridgeAnalysisData 相关记录，并将本次分析的会话状态缓存到 MemoryCache 中。会话缓存键采用 `history-ai-session:{sessionId}` 形式，支持在限定时效内继续追问、恢复分析上下文和导出 Markdown 报告。由此，历史分析模块不再只停留在图表展示和统计计算层面，而是进一步形成了“数据筛选、智能解读、结果沉淀、报告导出”的完整分析流程。",
    )

    replace_paragraph_start(
        doc,
        "监测数据与分析模块承担数据落库、历史追溯和桥梁健康评估的任务。",
        "监测数据与分析模块承担数据落库、历史追溯、AI 辅助分析和桥梁健康评估的任务。其中 SensorData 表采用宽表设计，AnalysisType 与 BridgeAnalysisData 表用于分析结果的分类与保存。",
    )
    replace_paragraph_start(
        doc,
        "（10）分析类型表（AnalysisType）。分析类型表用于定义桥梁分析记录的分类方式",
        "（10）分析类型表（AnalysisType）。分析类型表用于定义桥梁分析记录的分类方式，例如日报、周报、月报、季报、年报以及当前项目中新增的“AI历史分析”。该表用于为不同来源、不同周期的桥梁分析结果提供统一分类依据，使常规分析与 AI 分析能够在同一套记录体系中被组织和查询。",
    )
    replace_paragraph_start(
        doc,
        "（11）桥梁分析数据表（BridgeAnalysisData）。桥梁分析数据表用于保存某座桥梁在某个时间区间内的分析结果",
        "（11）桥梁分析数据表（BridgeAnalysisData）。桥梁分析数据表用于保存某座桥梁在某个时间区间内的分析结果，是桥梁分析模块的核心持久化对象。除综合健康指数以及频率、应变、位移、加速度、风速和交通等评分指标外，当前项目中的 AI 历史分析结果也会以结构化明细写入该表的详情字段，用于后续查询、追溯和报告生成。",
    )

    replace_paragraph_start(
        doc,
        "历史数据分析功能的测试用例覆盖条件检索、统计聚合和数据导出三个环节。",
        "历史数据分析功能的测试用例覆盖条件检索、统计聚合、AI 分析会话和数据导出四个环节。测试用例6-12（时间范围查询）：指定明确的起始时间和结束时间，系统实际返回了该时间段内全部数据点，时间范围外的数据未被包含。测试用例6-13（统计聚合计算）：在已知数据序列的条件下，验证返回的最大值、最小值和平均值与手动计算结果是否一致，经对比验证统计计算结果正确。测试用例6-14（AI 历史分析生成）：选择指定桥梁、传感器和时间范围后调用 `api/history-ai/analyze`，验证结果显示系统能够返回会话编号、实际参与分析的传感器集合以及结构化分析报告。测试用例6-15（AI 会话追问与导出）：基于已有 `sessionId` 发起追问并调用导出接口，系统实际返回了连续对话结果和 Markdown 报告文件，说明会话缓存、上下文恢复与报告导出链路均可正常工作。测试用例6-16（数据导出）：调用历史数据 CSV 导出接口，系统正确返回与查询条件匹配的导出文件。所有测试用例均通过。",
    )

    replace_paragraph_start(
        doc,
        "本文以桥梁振动监测数据的全生命周期管理为研究对象",
        "本文以桥梁振动监测数据的全生命周期管理为研究对象，设计并实现了一套基于ASP.NET Core Web API和Vue 3技术栈的桥梁振动数据管理服务器系统。全文围绕系统的需求分析、架构设计、数据库设计、核心功能实现和测试验证展开，形成了与当前项目实现一致的完整技术链路。论文首先从业务场景出发，明确了用户与权限管理、桥梁与传感器管理、监测数据管理、历史数据分析、AI 历史分析、报警管理和实时数据推送等功能需求，同时补充了性能响应、安全合规和可维护性等非功能性要求。随后，在总体架构与数据库设计部分，对前后端分离架构、模拟器驱动的数据接入方式、AI 分析扩展链路以及核心数据表的设计依据进行了梳理，为后续实现奠定了结构基础。在详细设计与实现部分，系统完成了基于JWT的认证与授权、桥梁和传感器档案管理、模拟数据接入与宽表存储、基于SignalR的实时推送、历史数据分析与导出、AI 历史分析、报警处置闭环以及养护任务和维修记录管理等核心模块实现。测试部分进一步验证了主要功能流程、前后端联动链路以及系统响应性能，表明当前实现能够较稳定地支撑桥梁监测数据管理业务，并在历史数据智能解读方面提供辅助支持。",
    )
    replace_paragraph_start(
        doc,
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标",
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但结合全文主线来看，系统仍有三方面不足。第一，通用性与可迁移性虽然通过 ASP.NET Core 标准化架构得到提升，但当前实现仍主要面向毕业设计环境，尚未经历多项目、多现场的长期迁移验证。第二，实时服务能力已经通过 SignalR 推送链路得到初步验证，但在高并发、复杂网络波动和真实现场设备条件下的稳定性仍需进一步测试。第三，业务协同性虽然已经实现了报警、任务和维修记录之间的闭环衔接，并补充了 AI 历史分析能力，但当前 AI 分析仍依赖外部模型服务、提示构造质量和有限时长的会话缓存，其稳定性、可解释性与工程落地能力还有进一步提升空间。",
    )
    replace_paragraph_start(
        doc,
        "后续工作可从以下方向深化：",
        "后续工作可从以下方向深化：一是进一步验证和增强系统的可迁移性，在接入真实桥梁监测场景的同时保持现有标准化后端结构不变，提升工程复用能力；二是围绕实时服务能力继续优化 SignalR 推送链路、消息缓存与容错机制，提高复杂工况下的端到端稳定性；三是在现有 AI 历史分析基础上，继续优化数据摘要策略、提示词构造、模型参数和结果校核机制，提升分析结论的稳定性与可解释性；四是继续完善报警、任务、维修记录和分析报告之间的联动关系，使智能分析能力能够更深入地服务于桥梁养护决策。",
    )


def write_changelog() -> None:
    CHANGELOG_PATH.write_text(
        """# 刘泉宏-初稿修改说明

## 本次修改概览

- 保留原始文件 `刘泉宏-初稿.docx` 不变，新增输出 `刘泉宏-初稿_修订版.docx`
- 强化了“问题提出 -> 技术回应 -> 需求落地 -> 概要设计 -> 详细设计 -> 测试验证 -> 总结展望”的主线
- 将原第 4 章数据库字段级表结构整体迁移至第 5 章 `5.11 数据库表详细设计`
- 新增并规范了 ER 图、核心类图、报警处置闭环流程图
- 统一全文术语为 `ASP.NET Core`、`SignalR`、`Vue 3`

## 主要结构调整

1. 将 `系统详细设计与实现` 规范为 `第五章 系统详细设计与实现`
2. 第 4 章数据库部分仅保留关系与设计思路
3. 新增 `4.5 系统静态结构设计`
4. 新增 `4.6 报警闭环流程设计`
5. 新增 `4.7 本章小结`
6. 新增 `5.11 数据库表详细设计`
7. 原 `5.10 传感器数据模拟器联调实现` 顺延为 `5.12`

## 图表调整

- 将原 `图1` 至 `图12` 统一改为按章编号
- 重插第 3、4、5 章主要图表，统一为规范版黑白插图
- 新增：
  - `图4-6 系统核心类图`
  - `图4-7 报警处置与养护闭环流程图`

## 文字与术语调整

- 修正 `ASP NET Core`、`ASP dot NET Core`、`ASP. NET Core`
- 统一 `Vue3` 为 `Vue 3`
- 重写摘要、关键词、绪论中的研究现状与章节安排说明
- 强化第 2 章技术选型对三类问题的回应
- 强化第 3 章“监测—判断—处置—反馈”业务闭环需求
- 重写第 7 章总结、不足与展望，使其回扣主问题
""",
        encoding="utf-8",
    )


def main() -> None:
    doc = Document(str(SOURCE_DOCX))

    rewrite_front_matter(doc)
    replace_all_text(
        doc,
        [
            ("ASP dot NET Core", "ASP.NET Core"),
            ("ASP NET Core", "ASP.NET Core"),
            ("ASP. NET Core", "ASP.NET Core"),
            ("Vue3", "Vue 3"),
        ],
    )
    renumber_captions_and_references(doc)
    restructure_database_sections(doc)
    finalize_heading_and_table_fixes(doc)
    insert_and_refresh_figures(doc)
    apply_ai_history_analysis_updates(doc)
    apply_full_revision_cleanup(doc)

    doc.save(str(OUTPUT_DOCX))
    write_changelog()
    print(f"saved:{OUTPUT_DOCX}")
    print(f"saved:{CHANGELOG_PATH}")


if __name__ == "__main__":
    main()
