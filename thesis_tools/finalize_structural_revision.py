from __future__ import annotations

from io import BytesIO
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.shared import Emu, Pt
from docx.text.paragraph import Paragraph


ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "thesis_tools" / "thesis_revision_round3.docx"
ORIG = ROOT / "orig_thesis.docx"
OUTPUT = ROOT / "thesis_tools" / "thesis_revision_final2.docx"


def set_body(paragraph: Paragraph, text: str) -> None:
    paragraph.text = text
    paragraph.style = "Normal"
    paragraph.paragraph_format.first_line_indent = Pt(24)
    paragraph.paragraph_format.space_after = Pt(0)


def set_heading(paragraph: Paragraph, text: str, level: int = 2) -> None:
    paragraph.text = text
    paragraph.style = f"Heading {level}"


def clear_paragraph(paragraph: Paragraph) -> None:
    paragraph.text = ""
    paragraph.style = "Normal"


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


def insert_body_before(paragraph: Paragraph, text: str) -> Paragraph:
    new_para = insert_paragraph_before(paragraph, text, "Normal")
    new_para.paragraph_format.first_line_indent = Pt(24)
    new_para.paragraph_format.space_after = Pt(0)
    return new_para


def find_paragraph(doc: Document, exact_text: str) -> Paragraph:
    for para in doc.paragraphs:
        if para.text.strip() == exact_text:
            return para
    raise ValueError(f"paragraph not found: {exact_text}")


def paragraph_index(doc: Document, target: Paragraph) -> int:
    for idx, para in enumerate(doc.paragraphs):
        if para._p is target._p:
            return idx
    raise ValueError("paragraph not in document")


def has_drawing(paragraph: Paragraph) -> bool:
    return bool(paragraph._p.xpath(".//w:drawing"))


def image_blob_from_paragraph(doc: Document, index: int) -> bytes:
    blips = doc.paragraphs[index]._p.xpath(".//a:blip")
    if not blips:
        raise ValueError(f"paragraph {index} does not contain an image")
    rid = blips[0].get("{http://schemas.openxmlformats.org/officeDocument/2006/relationships}embed")
    return doc.part.related_parts[rid].blob


def insert_image_paragraph(target: Paragraph, blob: bytes, width: int, height: int) -> Paragraph:
    image_p = insert_paragraph_before(target, "", "Normal")
    image_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = image_p.add_run()
    run.add_picture(BytesIO(blob), width=Emu(width), height=Emu(height))
    return image_p


def ensure_caption_image(
    doc: Document,
    caption_text: str,
    blob: bytes,
    width: int,
    height: int,
) -> None:
    caption_p = find_paragraph(doc, caption_text)
    prev = caption_p._p.getprevious()
    prev_has_drawing = prev is not None and ("w:drawing" in prev.xml)
    if not prev_has_drawing:
        insert_image_paragraph(caption_p, blob, width, height)
    caption_p.alignment = WD_ALIGN_PARAGRAPH.CENTER


def main() -> None:
    doc = Document(str(SOURCE))

    # Chapter 3
    set_body(
        doc.paragraphs[99],
        "进一步来看，桥梁振动数据管理系统的关键不仅在于监测数据能否被正确存储，更在于数据能否在不同业务环节之间稳定流转。传感器数据从接入、解析、实时推送，到触发报警判断、生成报警记录、分配养护任务，再到维修执行与结果回填，构成了一条完整的“监测、判断、处置、反馈”业务链条。因此，本系统并非若干独立页面功能的简单拼接，而是以业务闭环管理作为需求分析主线。",
    )
    clear_paragraph(doc.paragraphs[110])
    clear_paragraph(doc.paragraphs[115])
    clear_paragraph(doc.paragraphs[122])
    set_heading(doc.paragraphs[124], "3.2.6 养护任务与维修记录需求", 3)
    set_body(
        doc.paragraphs[125],
        "系统应支持养护任务和维修记录的全过程管理。数据监测工程师能够根据报警研判结果发起处置需求或确认报警流转，桥梁养护管理员负责创建、分派、跟踪和关闭养护任务，普通操作员负责按照分配任务执行现场处理并填报维修记录。系统需要支持任务状态跟踪、执行过程留痕和结果回填，使报警处置后的执行工作形成连续的业务闭环。养护任务与维修记录的主要业务用例如图3-6所示。",
    )
    clear_paragraph(doc.paragraphs[126])
    clear_paragraph(doc.paragraphs[131])
    set_body(
        doc.paragraphs[137],
        "系统的性能需求主要体现在接口响应时间和实时推送延迟两个方面。对于桥梁列表、传感器列表、报警列表等常规查询接口，系统应满足95%请求响应时间低于500毫秒，且常见列表接口平均响应时间控制在200毫秒以内。对于实时监测业务，系统应将模拟数据到达服务端并推送至前端页面的端到端平均延迟控制在300毫秒以内。面对多客户端并发订阅场景，系统还应保持连续稳定的数据推送能力，不出现明显丢包或长时间阻塞，以满足实时监测页面持续刷新和报警提醒的业务需求。",
    )
    set_body(
        doc.paragraphs[139],
        "系统涉及桥梁结构参数、传感器配置信息和监测数据等多类业务数据，因此必须保证访问控制的有效性。系统应具备可靠的身份认证、角色划分和操作授权能力，防止未授权用户访问受保护的数据与功能；同时还应对用户密码、个人信息和关键业务记录提供基本保护措施，降低敏感数据泄露和误操作带来的风险。",
    )
    set_heading(doc.paragraphs[140], "3.3.3 可维护性与可扩展性需求", 3)
    set_body(
        doc.paragraphs[141],
        "系统应具备较好的可维护性与可扩展性。随着后续监测参数类型增加、桥梁数量扩展或分析能力继续增强，系统需要能够在不破坏现有核心业务链路的前提下平滑扩展功能模块、数据模型和接口能力，从而支撑持续迭代和后续工程化应用。",
    )

    # Chapter 4
    set_body(
        doc.paragraphs[145],
        "系统采用前后端分离架构，整体上由传感器数据模拟器、前端管理平台、后端 Web API、实时推送通道和 SQL Server 数据库构成。与一般管理系统不同，本项目除了常规同步业务请求外，还包含模拟器到后端的监测数据接入链路，以及后端到前端的实时广播链路。数据在架构中的总体流向为：传感器数据模拟器向后端发送模拟监测数据；后端完成数据解析、业务处理、入库和报警判断；实时结果推送到前端；用户再通过前端页面执行查询、确认、分析和运维处置操作。系统总体架构如图4-1所示。",
    )
    set_body(
        doc.paragraphs[151],
        "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI分析结果展示以及任务与日志页面的统一交互；接口与通信层负责同步业务请求与异步数据推送；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和AI历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。",
    )
    set_body(
        doc.paragraphs[152],
        "其中，AI历史分析并未脱离现有系统另行实现，而是作为历史分析模块的纵向扩展嵌入既有分层结构之中。该能力由接口接入、分析处理和结果保存三部分协同完成，用于在常规统计分析的基础上补充趋势解释、风险提示和维护建议，从而提升历史分析结果的可理解性和业务辅助价值。",
    )
    clear_paragraph(doc.paragraphs[154])
    clear_paragraph(doc.paragraphs[155])
    clear_paragraph(doc.paragraphs[156])
    set_heading(doc.paragraphs[157], "4.3 接口与通信设计", 2)
    set_body(
        doc.paragraphs[158],
        "系统存在两类核心通信方式。第一类是面向前端管理平台的同步业务通信，用于完成登录认证、桥梁与传感器档案维护、历史数据查询、AI分析请求、报警管理、任务记录维护和日志查看等操作。第二类是面向实时监测场景的异步通信链路，其中模拟器负责持续发送模拟监测数据，系统在完成处理后再将实时数据和报警结果主动推送到前端监测页面。",
    )
    set_body(
        doc.paragraphs[159],
        "这种双通道设计使系统既能覆盖管理类业务的请求响应模式，又能覆盖监测类业务的持续数据流模式。模拟器负责数据驱动，后端负责统一接入、处理和分发，前端通过订阅方式接收实时更新，而不需要依赖高频轮询获取最新监测结果。",
    )
    clear_paragraph(doc.paragraphs[160])
    set_body(
        doc.paragraphs[161],
        "除实时数据接入链路外，系统还包含面向历史分析场景的AI能力接入链路。用户在历史分析页面发起智能分析请求后，后端统一完成权限校验、分析摘要组织、外部模型调用、结果解析和会话状态维护，再将分析结论返回前端页面展示。由此，历史分析模块既保留了结构化统计分析能力，也扩展了智能解释与报告生成能力。",
    )
    set_body(
        doc.paragraphs[166],
        "系统中的主要实体关系如下：用户与角色为多对多关系，通过用户角色关联表建立联系；角色与权限为多对多关系，通过角色权限关联表组织授权范围；桥梁与传感器为一对多关系，一座桥梁可挂接多个传感器；传感器与传感器数据为一对多关系，一个传感器对应多条历史监测记录；桥梁与报警记录、养护任务、桥梁分析数据之间也均为一对多关系；养护任务与维修记录之间为一对多关系。上述关系共同支撑了从用户登录、桥梁管理到监测、报警和维护闭环的完整业务流程。",
    )
    set_body(
        doc.paragraphs[168],
        "从实体组织看，用户、角色与权限共同构成认证授权子域，桥梁、传感器类型、传感器与监测数据构成监测数据子域，报警记录、养护任务和维修记录构成运维处置子域。三类子域通过桥梁与传感器这两个关键实体连接起来，形成从数据接入到异常处置再到结果回填的完整业务主链。",
    )
    set_body(
        doc.paragraphs[173],
        "从静态结构角度看，系统中的核心协作对象可概括为四类：第一类是面向外部提供业务接入和结果返回的接口接入组件；第二类是承载领域规则、分析处理和流程编排的业务服务组件；第三类是用于保存桥梁、设备、监测、报警、任务和分析结果的实体对象；第四类是负责数据库访问、结果持久化和日志留痕的数据持久化组件。各类对象之间通过清晰的依赖方向组织起来，共同支撑系统的分层运行结构。",
    )
    set_body(
        doc.paragraphs[174],
        "这种静态结构设计能够直观体现表示层、业务层与数据层之间的职责边界，也为后续在详细设计阶段展开认证授权、监测接入、实时推送、AI分析和任务闭环等实现细节提供清晰的结构基础。系统核心类图如图4-6所示。",
    )
    set_heading(doc.paragraphs[176], "4.6 业务闭环流程设计", 2)
    set_body(
        doc.paragraphs[177],
        "为了进一步体现本课题对“业务协同性弱”问题的回应，需要从更高视角描述报警后的闭环处理流程。系统在识别到监测数据超限后，先生成并广播报警记录，再由数据监测工程师完成确认与研判，随后转入桥梁养护管理员的任务分派、普通操作员的执行与记录回填环节，最终形成可追溯的处置结果。",
    )
    set_body(
        doc.paragraphs[178],
        "该流程将实时监测、异常识别、任务编排和现场执行串联起来，是系统实现业务闭环管理的关键支撑，其整体逻辑如图4-7所示。",
    )
    clear_paragraph(doc.paragraphs[179])

    # Chapter 5
    clear_paragraph(doc.paragraphs[186])
    set_body(
        doc.paragraphs[189],
        "系统后端基于 ASP.NET Core 6.0 框架构建，采用控制器、服务与数据访问相结合的分层实现方式。上述启动与装配过程集中放置在 Program.cs 中，主要完成控制器注册、数据库上下文配置、JWT 认证与授权策略、跨域访问策略、SignalR实时通信服务、模拟器接入中间件、AI分析所需 HttpClient、会话缓存以及相关配置项的统一注册，为后续各模块在同一运行时环境下协同工作提供基础支撑。",
    )
    clear_paragraph(doc.paragraphs[203])
    clear_paragraph(doc.paragraphs[204])
    clear_paragraph(doc.paragraphs[205])
    set_heading(doc.paragraphs[206], "5.6 历史数据分析、AI分析与导出实现", 2)
    set_body(
        doc.paragraphs[207],
        "历史数据分析与导出功能由结构化分析链路和AI分析链路共同组成。结构化分析部分通过历史数据查询接口完成分页检索、时间聚合、统计计算、多传感器对比以及 CSV、Excel 等格式的结果导出，为用户提供基础的数据回溯与趋势判断能力。该部分主要围绕传感器、桥梁和时间范围组织查询条件，并将分析结果返回给前端图表和表格组件进行展示。",
    )
    set_body(
        doc.paragraphs[208],
        "在此基础上，项目新增了面向历史监测场景的AI分析能力。系统当前通过 SiliconFlow API 接入 DeepSeek-V4-Flash 模型，由后端统一组织监测摘要、统计结果、阈值窗口和异常片段等上下文信息，并向外部模型发起分析请求。之所以选择该方案，主要是因为其中文理解能力较好、接入方式轻量、响应速度较快、无需本地部署推理环境，较符合毕业设计阶段对实现成本和联调效率的要求。用户在历史分析页面选择桥梁、传感器、时间范围和分析范围后，系统即可生成趋势说明、风险提示和维护建议等结构化分析结果。",
    )
    set_body(
        doc.paragraphs[209],
        "在实现方式上，后端通过 HTTP 请求调用外部模型服务，使用 Bearer 认证完成身份校验，并结合超时控制、失败返回处理和会话缓存机制保证调用过程的稳定性。系统仅向模型发送分析所需的监测摘要信息，不直接暴露数据库连接、内部表结构和其他敏感配置，从而控制数据安全边界。分析结果除在前端页面展示外，还支持继续追问、恢复会话以及导出为 Markdown 报告，同时与 AnalysisType、BridgeAnalysisData 等分析记录共同形成可追溯的结果沉淀链路。",
    )
    set_heading(doc.paragraphs[210], "5.7 报警管理、养护任务与维修记录实现", 2)
    set_body(
        doc.paragraphs[211],
        "报警管理、养护任务与维修记录模块共同承担异常处置闭环的实现工作。报警模块负责生成、查询、确认、解决和删除报警记录，并支持基于报警创建后续处置任务；养护任务模块负责任务创建、分派、状态跟踪和完成管理；维修记录模块负责登记执行内容、处理结果和现场留痕。三者协同后，系统能够形成从异常识别到任务执行再到结果回填的连续业务链路，其交互过程如图5-3所示。",
    )
    clear_paragraph(doc.paragraphs[212])
    set_body(
        doc.paragraphs[219],
        "桥梁分析模块负责分析类型管理、分析记录维护和按桥梁查询等业务；联动统计模块用于汇总报警与任务之间的协同情况，为管理端提供统计视图；系统日志模块负责记录关键操作行为，并按角色范围提供审计查看能力。这些模块共同构成了系统在分析沉淀、管理支撑和运行追踪方面的补充实现。",
    )

    # Chapter 6
    set_body(
        doc.paragraphs[297],
        "历史数据分析功能的测试用例覆盖条件检索、统计聚合、AI分析会话和数据导出四个环节。测试用例6-12（时间范围查询）中，指定明确的起始时间和结束时间后，系统实际返回了对应时间段内的全部数据点，范围外数据未被包含。测试用例6-13（统计聚合计算）中，验证结果显示最大值、最小值和平均值与手工计算结果一致。测试用例6-14（AI历史分析生成）中，调用 AI 分析接口后，系统能够返回围绕所选桥梁、传感器与时间范围生成的趋势说明、风险提示和维护建议，并支持基于同一会话继续追问与导出分析结果。测试结果表明，历史分析与AI分析链路能够满足设计预期。",
    )
    clear_paragraph(doc.paragraphs[300])
    set_heading(doc.paragraphs[301], "6.3 非功能性测试", 2)
    set_body(
        doc.paragraphs[302],
        "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。测试用例6-18（接口响应时间测试）中，对桥梁列表、传感器列表和报警列表三个常用查询接口进行了多次请求，测试环境下测得三者的平均响应时间分别约为 87 毫秒、94 毫秒和 112 毫秒，满足第3.3.1节提出的常规查询性能指标。测试用例6-19（并发数据推送测试）中，模拟器以较高频率并发发送多条监测数据，验证结果显示从模拟器发送到前端页面完成刷新之间的端到端平均延迟约为 186 毫秒，同样满足第3.3.1节提出的实时推送延迟指标。综合来看，系统在当前测试环境下能够较稳定地支撑常规查询与实时监测业务。",
    )
    clear_paragraph(doc.paragraphs[301 - 1])  # 300 already cleared above, keep intent explicit
    clear_paragraph(doc.paragraphs[304])

    # Chapter 7
    set_body(
        doc.paragraphs[306],
        "本文以桥梁振动监测数据的全生命周期管理为研究对象，设计并实现了一套基于 ASP.NET Core Web API 和 Vue 3 技术栈的桥梁振动数据管理服务器系统。论文从研究背景和现有问题出发，围绕通用性与可迁移性、实时服务能力和业务协同性三个方面展开回应：在系统实现层面，通过标准化分层架构与统一接口组织提升了后端的工程复用能力；通过模拟器接入、实时推送与报警联动验证了监测数据从接入到展示的实时链路；通过报警、任务和维修记录的衔接构建了监测、判断、处置、反馈相互贯通的业务闭环；通过新增历史数据AI分析能力，为传统统计分析补充了趋势解释和维护建议输出。整体上，系统完成了与当前项目实现一致的需求分析、架构设计、功能落地和测试验证工作。",
    )
    set_body(
        doc.paragraphs[308],
        "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但结合全文主线来看，系统仍存在若干不足。首先，系统当前的验证环境仍以毕业设计实验条件和模拟数据驱动为主，虽然在架构上具备一定的通用性与可迁移性，但尚未经过多桥梁、多现场、长周期运行环境下的持续验证。其次，实时服务能力虽然已经通过实时推送链路获得初步验证，但在更高并发、更复杂网络波动和更长时间持续运行场景下的稳定性仍需进一步测试。再次，AI分析能力目前主要定位于历史监测数据的辅助解释，模型结论仍依赖输入摘要质量和提示组织方式，在结果稳定性、专业细化程度以及复杂工况下的适用性方面还有提升空间。",
    )
    set_heading(doc.paragraphs[309], "7.3 后续展望", 2)
    set_body(
        doc.paragraphs[310],
        "后续工作可从四个方向继续深化：一是逐步接入更接近真实工程场景的数据来源，在保持现有系统结构稳定的前提下验证其跨场景复用能力；二是围绕实时监测业务继续优化消息推送、缓存调度和异常恢复机制，提高复杂工况下的实时服务稳定性；三是在现有AI历史分析基础上继续优化数据摘要策略、提示词设计、模型参数和结果校核机制，增强分析结论的专业性与可解释性；四是进一步加强系统的工程化能力，例如完善部署方案、补充分层测试和运行监控手段，使系统更接近可持续交付的工程应用形态。",
    )
    set_heading(doc.paragraphs[311], "7.4 本章小结", 2)
    clear_paragraph(doc.paragraphs[313])

    # Insert missing 5.8 section before 5.9
    p59 = find_paragraph(doc, "5.9 前端页面组织与交互实现")
    insert_body_before(
        p59,
        "我的工作台模块从个人视角聚合当前用户的资料、我的任务和我的记录等信息，使数据监测工程师、桥梁养护管理员和普通操作员能够快速进入与本人职责相关的工作内容。该模块将报警处置后的执行工作与个人待办管理结合起来，增强了系统在实际使用过程中的协同性和可追踪性。",
    )
    insert_paragraph_before(p59, "5.8 我的工作台实现", "Heading 2")

    # Insert 7.4 body before references
    refs = find_paragraph(doc, "参考文献")
    insert_body_before(
        refs,
        "总体来看，本文完成的系统已经较好地实现了桥梁振动监测数据管理、实时推送、异常处置和AI辅助分析等核心目标，并在毕业设计范围内验证了较完整的业务闭环。后续仍可在真实数据接入、智能分析深度和工程化部署方面继续完善。",
    )

    # Restore missing chapter 3 use case figures from the original document.
    orig = Document(str(ORIG))
    figure_specs = {
        "图3-1 用户与权限管理用例图": (100, 5303520, 1951355),
        "图3-2 桥梁信息管理用例图": (103, 5303520, 1951355),
        "图3-3 传感器与类型管理用例图": (107, 5303520, 1951355),
        "图3-4 监测数据接入与存储用例图": (113, 5303520, 1951355),
        "图3-6 养护任务与维修记录用例图": (119, 5303520, 1951355),
        "图3-7 工作台、统计与系统支撑用例图": (125, 5303520, 1951355),
    }
    for caption, (orig_idx, width, height) in figure_specs.items():
        ensure_caption_image(doc, caption, image_blob_from_paragraph(orig, orig_idx), width, height)

    # Normalize chapter 3 caption alignment.
    for caption in figure_specs:
        find_paragraph(doc, caption).alignment = WD_ALIGN_PARAGRAPH.CENTER

    # Structural touch-ups after image insertion and paragraph shifts.
    if not any(p.text.strip() == "4.2 系统分层与模块设计" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI分析结果展示以及任务与日志页面的统一交互；接口与通信层负责同步业务请求与异步数据推送；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和AI历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。",
        )
        insert_paragraph_before(p, "4.2 系统分层与模块设计", "Heading 2")

    if not any(p.text.strip() == "5.6 历史数据分析、AI分析与导出实现" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "历史数据分析与导出功能由结构化分析链路和AI分析链路共同组成。结构化分析部分通过历史数据查询接口完成分页检索、时间聚合、统计计算、多传感器对比以及 CSV、Excel 等格式的结果导出，为用户提供基础的数据回溯与趋势判断能力。该部分主要围绕传感器、桥梁和时间范围组织查询条件，并将分析结果返回给前端图表和表格组件进行展示。",
        )
        insert_paragraph_before(p, "5.6 历史数据分析、AI分析与导出实现", "Heading 2")

    if not any(p.text.strip() == "6.2.2 桥梁与传感器管理功能测试" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "桥梁与传感器管理功能的测试用例覆盖新增、查询、修改和删除四种基本操作。测试用例6-5（新增桥梁）：提交包含桥梁名称、地理位置、桥型、建造年份和阈值参数的完整桥梁信息，预期结果为返回201状态码和新增桥梁的标识。实际测试中，系统正确创建了桥梁记录并返回了自增Id。测试用例6-6（重复名称校验）：提交与已有桥梁同名的信息，预期结果为返回400状态码和名称重复提示。实际测试中，系统正确拒绝了重复名称的创建请求。测试用例6-7（删除关联传感器的桥梁）：对仍关联活跃传感器的桥梁执行删除操作，预期结果为返回409状态码和存在关联传感器的错误提示。实际测试中，系统正确阻止了删除操作并给出了提示信息。测试用例6-8（传感器关联变更）：修改传感器所属的桥梁Id，预期结果为更新成功且历史数据保持不变。实际测试中，传感器记录成功更新，历史数据查询结果正确。所有测试用例均通过。",
        )
        insert_paragraph_before(p, "6.2.2 桥梁与传感器管理功能测试", "Heading 3")

    if not any(p.text.strip() == "6.2.4 历史数据分析功能测试" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "历史数据分析功能的测试用例覆盖条件检索、统计聚合、AI分析会话和数据导出四个环节。测试用例6-12（时间范围查询）中，指定明确的起始时间和结束时间后，系统实际返回了对应时间段内的全部数据点，范围外数据未被包含。测试用例6-13（统计聚合计算）中，验证结果显示最大值、最小值和平均值与手工计算结果一致。测试用例6-14（AI历史分析生成）中，调用 AI 分析接口后，系统能够返回围绕所选桥梁、传感器与时间范围生成的趋势说明、风险提示和维护建议，并支持基于同一会话继续追问与导出分析结果。测试结果表明，历史分析与AI分析链路能够满足设计预期。",
        )
        insert_paragraph_before(p, "6.2.4 历史数据分析功能测试", "Heading 3")

    if not any(p.text.strip() == "7.1 全文总结" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "本文以桥梁振动监测数据的全生命周期管理为研究对象，设计并实现了一套基于 ASP.NET Core Web API 和 Vue 3 技术栈的桥梁振动数据管理服务器系统。论文从研究背景和现有问题出发，围绕通用性与可迁移性、实时服务能力和业务协同性三个方面展开回应：在系统实现层面，通过标准化分层架构与统一接口组织提升了后端的工程复用能力；通过模拟器接入、实时推送与报警联动验证了监测数据从接入到展示的实时链路；通过报警、任务和维修记录的衔接构建了监测、判断、处置、反馈相互贯通的业务闭环；通过新增历史数据AI分析能力，为传统统计分析补充了趋势解释和维护建议输出。整体上，系统完成了与当前项目实现一致的需求分析、架构设计、功能落地和测试验证工作。",
        )
        insert_paragraph_before(p, "7.1 全文总结", "Heading 2")

    # Restore the missing second paragraph under 3.2.5.
    p326 = find_paragraph(doc, "3.2.6 养护任务与维修记录需求")
    if not any("AI辅助分析能力" in p.text for p in doc.paragraphs):
        insert_body_before(
            p326,
            "在此基础上，系统还应提供基于历史监测数据的AI辅助分析能力。用户能够选择桥梁、传感器、时间范围和分析范围发起分析请求，系统需要基于选定数据生成趋势说明、风险提示和维护建议，并支持围绕同一分析主题继续追问、恢复会话和导出分析结果。由此，结构化分析与AI分析共同构成历史分析模块的完整能力体系，相关分析链路可结合图3-5与后续处置流程一并理解。",
        )

    # Fix ordering of 5.8 heading/body.
    workbench_body = "我的工作台模块从个人视角聚合当前用户的资料、我的任务和我的记录等信息，使数据监测工程师、桥梁养护管理员和普通操作员能够快速进入与本人职责相关的工作内容。该模块将报警处置后的执行工作与个人待办管理结合起来，增强了系统在实际使用过程中的协同性和可追踪性。"
    p58_heading = find_paragraph(doc, "5.8 我的工作台实现")
    p58_body = find_paragraph(doc, workbench_body)
    if paragraph_index(doc, p58_body) < paragraph_index(doc, p58_heading):
        set_heading(p58_body, "5.8 我的工作台实现", 2)
        set_body(p58_heading, workbench_body)

    # Add missing captions around chapter 4 figures.
    if not any(p.text.strip() == "图4-5 系统核心实体关系图" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "从实体组织看，用户、角色与权限共同构成认证授权子域，桥梁、传感器类型、传感器与监测数据构成监测数据子域，报警记录、养护任务和维修记录构成运维处置子域。三类子域通过桥梁与传感器这两个关键实体连接起来，形成从数据接入到异常处置再到结果回填的完整业务主链。",
        )
        cap = insert_paragraph_before(p, "图4-5 系统核心实体关系图", "Normal")
        cap.alignment = WD_ALIGN_PARAGRAPH.CENTER

    if not any(p.text.strip() == "图4-6 系统核心类图" for p in doc.paragraphs):
        p = find_paragraph(doc, "4.6 业务闭环流程设计")
        cap = insert_paragraph_before(p, "图4-6 系统核心类图", "Normal")
        cap.alignment = WD_ALIGN_PARAGRAPH.CENTER

    # Add the missing introductory paragraph under 4.5 if needed.
    p45 = find_paragraph(doc, "4.5 系统静态结构设计")
    next_p = doc.paragraphs[paragraph_index(doc, p45) + 1]
    if next_p.text.strip().startswith("这种静态结构设计"):
        insert_body_before(
            next_p,
            "从静态结构角度看，系统中的核心协作对象可概括为四类：第一类是面向外部提供业务接入和结果返回的接口接入组件；第二类是承载领域规则、分析处理和流程编排的业务服务组件；第三类是用于保存桥梁、设备、监测、报警、任务和分析结果的实体对象；第四类是负责数据库访问、结果持久化和日志留痕的数据持久化组件。各类对象之间通过清晰的依赖方向组织起来，共同支撑系统的分层运行结构。",
        )

    # Clean residual duplicate or stale paragraphs that should be empty.
    for idx in [110, 115, 122, 126, 131, 154, 155, 156, 160, 179, 186, 203, 204, 205, 212, 300, 304, 313]:
        clear_paragraph(doc.paragraphs[idx])

    # Final pass after cleanup so inserted headings are not cleared accidentally.
    if not any(p.text.strip() == "4.2 系统分层与模块设计" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "在分层设计上，前端展示层负责仪表盘、实时监测、历史分析、AI分析结果展示以及任务与日志页面的统一交互；接口与通信层负责同步业务请求与异步数据推送；业务服务层负责用户、桥梁、传感器、历史数据、报警处置和AI历史分析等核心逻辑；数据持久层负责实体映射、分析记录保存和数据库访问。各层之间通过清晰的职责边界实现解耦，既满足常规管理业务，也为新增分析能力预留了可扩展接口。",
        )
        insert_paragraph_before(p, "4.2 系统分层与模块设计", "Heading 2")

    if not any("AI辅助分析能力" in p.text for p in doc.paragraphs):
        p = find_paragraph(doc, "3.2.6 养护任务与维修记录需求")
        insert_body_before(
            p,
            "在此基础上，系统还应提供基于历史监测数据的AI辅助分析能力。用户能够选择桥梁、传感器、时间范围和分析范围发起分析请求，系统需要基于选定数据生成趋势说明、风险提示和维护建议，并支持围绕同一分析主题继续追问、恢复会话和导出分析结果。由此，结构化分析与AI分析共同构成历史分析模块的完整能力体系，相关分析链路可结合图3-5与后续处置流程一并理解。",
        )

    if not any(p.text.strip() == "5.4 模拟监测数据接入实现" for p in doc.paragraphs):
        p = find_paragraph(doc, "图5-2 模拟器发送数据时序图")
        insert_body_before(
            p,
            "模拟监测数据接入是本项目区别于普通后台管理系统的关键实现点。传感器数据模拟器持续生成多类型监测数据并发送到后端，后端在接收后完成数据解析、设备匹配、结构转换、报警判断、采样入库和实时广播等处理，从而把模拟数据稳定转化为系统内部可用的监测记录与实时状态信息，其整体交互过程如图5-2所示。",
        )
        insert_paragraph_before(p, "5.4 模拟监测数据接入实现", "Heading 2")

    if not any(p.text.strip() == "6.2.1 用户认证功能测试" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "用户认证功能的测试用例涵盖注册、登录、登出和越权访问四个场景。测试用例6-1（正常登录验证）：输入正确的用户名和密码，预期结果为返回200状态码和有效的JWT令牌。实际测试中，系统正确返回了令牌，解析令牌中的声明信息与预期一致。测试用例6-2（错误密码登录）：输入正确的用户名和错误密码，预期结果为返回401状态码和认证失败提示信息。实际测试中，系统返回了401状态码并给出了明确的错误原因。测试用例6-3（越权访问测试）：使用普通用户令牌访问仅管理员可用的桥梁管理接口，预期结果为返回403状态码。实际测试中，系统正确拒绝了越权请求。测试用例6-4（令牌过期测试）：使用已过期的JWT令牌访问受保护接口，预期结果为返回401状态码。实际测试中，JwtBearer中间件识别了令牌的过期状态并返回了认证失败的响应。所有测试用例均通过。",
        )
        insert_paragraph_before(p, "6.2.1 用户认证功能测试", "Heading 3")

    if not any(p.text.strip() == "6.2.3 实时监测与数据推送功能测试" for p in doc.paragraphs):
        p = find_paragraph(
            doc,
            "实时监测功能的测试验证了从传感器数据模拟器生成数据到前端页面展示的完整链路。测试用例6-9（数据推送延迟测试）：模拟器以 1 秒间隔生成监测数据，并通过 WebSocket 接入链路发送到服务器，记录后端接收时间与前端页面刷新时间之间的差异。经多次测试，端到端延迟平均在 200 毫秒以内，满足实时监测的响应需求。测试用例6-10（分组广播正确性测试）：同时打开两座不同桥梁的监测页面，向桥梁A推送数据时，仅桥梁A的页面刷新显示新数据，桥梁B的页面不受影响。测试结果表明 SignalR Group 分组广播机制工作正常。测试用例6-11（断线重连测试）：在实时监测过程中手动断开网络连接后重新连接，预期结果为前端页面自动恢复数据更新。实际测试中，网络恢复后页面在数秒内重新建立 WebSocket 连接并恢复了数据推送。所有测试用例均通过。",
        )
        insert_paragraph_before(p, "6.2.3 实时监测与数据推送功能测试", "Heading 3")

    doc.save(str(OUTPUT))
    print(OUTPUT)


if __name__ == "__main__":
    main()
