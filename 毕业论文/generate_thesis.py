# -*- coding: utf-8 -*-
"""生成桥梁振动数据管理服务器设计与实现论文 docx 文件"""

from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
import os

doc = Document()

# ========== 全局样式设置 ==========
style = doc.styles['Normal']
font = style.font
font.name = '宋体'
font.size = Pt(12)
style.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')

# 页边距
for section in doc.sections:
    section.top_margin = Cm(2.54)
    section.bottom_margin = Cm(2.54)
    section.left_margin = Cm(3.17)
    section.right_margin = Cm(3.17)

def add_heading_styled(text, level=1):
    h = doc.add_heading(text, level=level)
    for run in h.runs:
        run.font.name = '黑体'
        run.element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')
    return h

def add_para(text, bold=False, indent=True, font_size=12, align=None):
    p = doc.add_paragraph()
    if indent:
        p.paragraph_format.first_line_indent = Pt(24)
    if align:
        p.alignment = align
    run = p.add_run(text)
    run.font.name = '宋体'
    run.font.size = Pt(font_size)
    run.font.bold = bold
    run.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
    return p

def add_table_simple(headers, rows):
    table = doc.add_table(rows=1+len(rows), cols=len(headers))
    table.style = 'Table Grid'
    for i, h in enumerate(headers):
        cell = table.rows[0].cells[i]
        cell.text = h
        for p in cell.paragraphs:
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            for run in p.runs:
                run.font.bold = True
                run.font.size = Pt(10)
    for ri, row in enumerate(rows):
        for ci, val in enumerate(row):
            cell = table.rows[ri+1].cells[ci]
            cell.text = str(val)
            for p in cell.paragraphs:
                for run in p.runs:
                    run.font.size = Pt(10)
    doc.add_paragraph()  # spacing after table

# ========== 封面 ==========
for _ in range(6):
    doc.add_paragraph()
p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.add_run('桥梁振动数据管理服务器\n设计与实现')
run.font.name = '黑体'
run.font.size = Pt(26)
run.font.bold = True
run.element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')
run.font.color.rgb = RGBColor(0, 0, 0)

doc.add_paragraph()
doc.add_paragraph()

p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.add_run('摘要')
run.font.name = '黑体'
run.font.size = Pt(16)
run.font.bold = True
run.element.rPr.rFonts.set(qn('w:eastAsia'), '黑体')

# ========== 中文摘要 ==========
abstract_text = (
    "桥梁作为交通基础设施的关键组成部分，其结构安全状况直接关系到公共安全与"
    "经济运行效率。随着在役桥梁数量的持续增长和运营年限的不断延长，传统的"
    "人工巡检与定期检测方式已难以满足大规模桥梁群的实时健康监控需求。基于"
    "传感器网络的桥梁结构健康监测系统能够实时采集桥梁运行状态数据，为结构"
    "安全评估和养护决策提供数据支撑，已成为桥梁工程领域的重要发展方向。然而，"
    "现有监测系统的研究多集中于传感器硬件选型、信号处理算法和前端数据采集"
    "环节，对于监测数据管理后端的软件架构设计——特别是如何通过Web服务技术"
    "实现多源异构监测数据的高效接入、统一存储、实时分发和业务闭环管理——"
    "关注相对不足。"
)
abstract_text += (
    "针对上述问题，本文以桥梁振动监测数据的全生命周期管理为研究对象，设计"
    "并实现了一套基于ASP.NET Core Web API和Vue 3技术栈的桥梁振动数据管理"
    "服务器系统。系统采用前后端分离架构：后端基于ASP.NET Core Web API框架"
    "搭建业务服务层，通过Entity Framework Core完成对象关系映射与数据持久化，"
    "利用SignalR实现实时监测数据的WebSocket推送；前端基于Vue 3结合Element "
    "Plus和ECharts构建可视化交互界面，涵盖仪表盘概览、实时监测、历史分析、"
    "报警管理和系统设置等功能模块。在业务功能方面，系统在实现桥梁与传感器"
    "档案管理、监测数据存储和实时监测等基本功能的基础上，进一步纳入报警管理、"
    "养护任务管理和维修记录管理等运维协同模块，形成了从数据采集、异常识别"
    "到处置反馈的完整业务闭环。"
)
abstract_text += (
    "测试结果表明，系统能够稳定完成用户认证、桥梁与传感器数据管理、监测数据"
    "查询与统计、报警记录处理以及基于SignalR的实时数据推送等核心业务流程。"
    "本文设计并实现的系统在提升桥梁监测数据管理的规范性和业务闭环完整性方面"
    "达到了预期目标，为桥梁结构健康监测领域的数据管理服务器软件实现提供了"
    "一套具有参考价值的工程方案。"
)
add_para(abstract_text, indent=False)

p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.add_run('关键词：')
run.font.name = '宋体'
run.font.size = Pt(12)
run.font.bold = True
run.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
run = p.add_run('桥梁健康监测；数据管理服务器；ASP.NET Core；SignalR；Vue 3；前后端分离')
run.font.name = '宋体'
run.font.size = Pt(12)
run.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')

# ========== 英文摘要 ==========
doc.add_page_break()
p = doc.add_paragraph()
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
run = p.add_run('Abstract')
run.font.name = 'Times New Roman'
run.font.size = Pt(16)
run.font.bold = True

eng_abstract = (
    "As a critical component of transportation infrastructure, the structural "
    "safety of bridges is directly related to public safety and economic efficiency. "
    "With the continuous increase in the number of in-service bridges and the "
    "extension of their service life, traditional manual inspection and periodic "
    "detection methods can no longer meet the real-time health monitoring needs "
    "of large-scale bridge groups. Sensor-network-based Bridge Structural Health "
    "Monitoring (SHM) systems can collect real-time operational data of bridges, "
    "providing data support for structural safety assessment and maintenance "
    "decision-making. However, existing research on monitoring systems has mainly "
    "focused on sensor hardware selection, signal processing algorithms, and "
    "front-end data acquisition, with relatively insufficient attention paid to "
    "the software architecture design of the monitoring data management backend."
)
eng_abstract += (
    "To address these issues, this thesis takes the lifecycle management of "
    "bridge vibration monitoring data as the research object, and designs and "
    "implements a bridge vibration data management server system based on the "
    "ASP.NET Core Web API and Vue 3 technology stack. The system adopts a "
    "front-end and back-end separated architecture: the back-end uses ASP.NET "
    "Core Web API to build the business service layer, Entity Framework Core "
    "for object-relational mapping and data persistence, and SignalR for "
    "real-time data push via WebSocket; the front-end uses Vue 3 with Element "
    "Plus and ECharts to build a visual interface, covering dashboard overview, "
    "real-time monitoring, historical analysis, alarm management, and system "
    "settings modules."
)
eng_abstract += (
    "Test results show that the system can stably complete core business processes "
    "including user authentication, bridge and sensor data management, monitoring "
    "data query and statistics, alarm record processing, and SignalR-based "
    "real-time data push. The system achieves the expected goals in improving "
    "the standardization of bridge monitoring data management and the integrity "
    "of business闭环. This thesis provides a reference engineering solution for "
    "the software implementation of data management servers in the field of "
    "bridge structural health monitoring."
)
add_para(eng_abstract, indent=False)

p = doc.add_paragraph()
run = p.add_run('Keywords: ')
run.font.name = 'Times New Roman'
run.font.size = Pt(12)
run.font.bold = True
run = p.add_run('Bridge Health Monitoring; Data Management Server; ASP.NET Core; SignalR; Vue 3; Front-end and Back-end Separation')
run.font.name = 'Times New Roman'
run.font.size = Pt(12)

# ========== 目录页 ==========
doc.add_page_break()
add_heading_styled('目  录', level=1)
toc_items = [
    ('摘要', 'I'), ('Abstract', 'II'),
    ('第1章 绪论', '1'), ('第2章 相关技术介绍', '8'), ('第3章 系统需求分析', '16'),
    ('第4章 系统概要设计', '24'), ('第5章 系统详细设计与实现', '35'),
    ('第6章 系统测试', '47'), ('第7章 总结与展望', '53'),
    ('参考文献', '55'), ('致谢', '57')
]
for title, page in toc_items:
    p = doc.add_paragraph()
    run = p.add_run(f'{title} .................. {page}')
    run.font.size = Pt(12)

# ========== 第1章 绪论 ==========
doc.add_page_break()
add_heading_styled('第1章 绪论', level=1)

add_heading_styled('1.1 课题背景', level=2)
ch1_bg = (
    "桥梁作为交通基础设施网络中的关键节点，其结构安全状况直接关系到人民"
    "群众的生命财产安全和区域经济的正常运行。根据交通运输部发布的统计数据，"
    "截至2023年底，全国公路桥梁总数已超过100万座，其中大量桥梁建于20世纪"
    "80至90年代，设计服役年限已接近或达到中期阶段。随着在役桥梁数量的持续"
    "增长和运营年限的不断延长，桥梁结构的老化、损伤和功能性退化问题日益"
    "突出，桥梁安全管理正面临前所未有的挑战。"
)
ch1_bg += (
    "传统的桥梁养护管理主要依赖人工巡检和定期检测两种手段。人工巡检依赖"
    "工程师的目视观察和简单工具测量，对于结构内部的隐蔽损伤、疲劳裂纹的"
    "早期萌生以及材料性能的渐变劣化等难以有效识别。定期检测虽然能够借助"
    "专业仪器获取结构的状态参数，但检测周期通常为半年至一年一次，无法捕捉"
    "桥梁在台风、地震、重车超载等突发事件后的即时响应状态。上述局限性使得"
    "传统的养护管理模式难以满足现代桥梁安全管理对实时性、连续性和全面性的"
    "要求。"
)
ch1_bg += (
    "近年来，随着传感技术、物联网通信和计算机技术的快速发展，基于传感器"
    "网络的桥梁结构健康监测（Structural Health Monitoring, SHM）技术逐步从"
    "理论研究走向工程应用。詹宇航[1]系统回顾了桥梁健康监测技术的发展历程，"
    "指出该技术从20世纪70年代的人工检测阶段起步，到21世纪初已向多元化、"
    "智能化方向快速发展。张丰[13]以东莞东江大桥为工程背景，详细阐述了包含"
    "自动化数据采集与监测、数据存储和管理、结构预警与安全评估等六大子系统"
    "的健康监测系统方案。张强[12]通过有限元模型分析方法，在关键截面布设"
    "传感器，构建了\"三级监管、四级联动\"的桥梁健康监管平台。这些研究成果"
    "表明，桥梁健康监测系统已经成为保障桥梁运营安全的重要技术手段。"
)
ch1_bg += (
    "然而，现有桥梁健康监测系统的研究和工程实践主要集中在传感器硬件选型、"
    "测点布设优化和数据采集传输等前端环节。张丰[13]提出的数据管理系统采用"
    "分布式异构数据库和C/S、B/S混合架构，但其数据管理层更侧重于离线归档与"
    "定期评估。沈天翊[11]从物联网技术视角出发提出的城市桥群监测系统方案，"
    "其平台层涉及监测数据管理和预警功能，但对数据管理后端的软件架构设计阐述"
    "有限。侯恩厚[16]和李敬元[17]的研究强调监测系统向养护决策延伸的趋势，"
    "但在软件实现层面缺乏对数据接入、实时服务接口和业务闭环管理的系统性讨论。"
    "总体而言，针对桥梁监测数据管理服务器的软件架构设计——特别是如何通过"
    "Web服务技术实现多源异构监测数据的高效接入、统一存储和实时分发——"
    "仍是一个有待深入研究的工程问题。"
)
add_para(ch1_bg)

add_heading_styled('1.2 课题意义', level=2)
ch1_sig = (
    "本课题的意义主要体现在理论意义和实践意义两个方面。"
)
ch1_sig += (
    "在理论意义方面，本文围绕桥梁振动监测数据的全生命周期管理这一具体场景，"
    "对监测数据的接入、存储、查询分析、实时推送和报警处理等环节进行了系统化"
    "梳理，并将业务处理流程、数据结构组织和系统架构设计结合起来展开讨论。"
    "本文提出的基于ASP.NET Core Web API和SignalR的实时数据服务方案，以及"
    "覆盖数据接入、异常识别到处置反馈的完整业务闭环设计思路，对同类桥梁监测"
    "数据管理系统的建设具有一定的参考价值。"
)
ch1_sig += (
    "在实践意义方面，本文设计并实现的桥梁振动数据管理服务器系统，能够在一"
    "定程度上改善现有监测管理中数据分散存储、实时服务能力不足和运维业务流程"
    "协同性较弱等问题。系统通过RESTful API统一数据服务接口、SignalR实现"
    "实时数据推送、报警管理模块实现异常识别与处置闭环等功能，为桥梁监测工程"
    "中的数据管理提供了一套具备工程可实现性的软件方案，也为后续接入真实传感"
    "器数据源和扩展智能分析功能提供了技术基础。"
)
add_para(ch1_sig)

add_heading_styled('1.3 国内外研究现状', level=2)
ch1_dom = (
    "在桥梁健康监测系统架构方面，国内外学者已开展了大量研究。在国际上，"
    "欧美和日本等国家自20世纪80年代起就开始在大型桥梁上部署永久性监测系统。"
    "例如，英国的Foyle大桥、丹麦的Great Belt大桥和日本的明石海峡大桥等，"
    "均建立了较为完善的监测系统，用于长期跟踪桥梁的结构状态变化。这些系统"
    "在传感器布设、数据采集硬件的可靠性以及结构评估算法方面积累了丰富经验。"
    "然而，这些系统的软件平台多为定制开发，通用性和可迁移性不足，且其数据"
    "管理架构大多基于传统的桌面应用或早期的Web技术，在面向现代Web服务的"
    "数据接口标准化和实时推送能力方面存在一定的技术代差。"
)
ch1_dom += (
    "在国内，张丰[13]以东莞东江大桥为对象，提出了一套包含自动化数据采集与"
    "监测、人工巡检养护管理、数据存储和管理、结构预警与安全评估、用户界面"
    "及视频监控六大子系统的健康监测系统方案。该系统采用分布式异构数据库和"
    "C/S、B/S混合架构，其B/S端采用ASP.NET技术开发，数据管理层以离线归档"
    "和定期评估为主要功能定位。沈天翊[11]从物联网技术视角出发，提出了面向"
    "城市桥群统筹管理的监测系统设计方案，系统将感知层、网络层和平台层进行"
    "分层解耦，平台层负责物联网设备管理、大数据分析和监测预警管理。张强[12]"
    "以淳安县某连续梁桥为实例，通过Midas Civil建立有限元模型并据此优化传感"
    "器布设方案，构建了\"三级监管、四级联动\"的桥梁健康监管平台。"
)
ch1_dom += (
    "在监测数据采集与预处理方面，刘德[2]系统探讨了高精度传感器选型与布设"
    "优化、多源异构数据同步采集、环境噪声抑制与模态分解等核心技术。赵乾智[10]"
    "从硬件与软件结合的角度研制了多参数桥梁监测仪，可同时采集桥梁的速度信号、"
    "位移信号和挠度信号。冯英[18]对比分析了小波包变换和多项式拟合两种动应变"
    "提取方法，为海量连续监测数据的高效处理提供了技术路径。于承新[15]从数字"
    "测量技术角度提出了图像匹配—时间基线视差法用于桥梁三维变形监测。"
)
ch1_dom += (
    "在预警阈值设定方面，游燕燕[3]以九江长江大桥为背景，系统研究了监测预警"
    "系统超限阈值的设定方法，提出了综合采用有限元仿真计算值、规范容许值和"
    "监测数据历史统计值等多种依据的阈值设定方案。王军凯[9]从远程监测与预警"
    "系统设计角度，提出运用计算机技术构建能够准确识别桥梁损伤状态并进行科学"
    "预警的系统方案。"
)
ch1_dom += (
    "在Web系统架构与实时通信技术方面，李俊杰[4]深入对比了RESTful Web服务和"
    "基于RPC的Web服务在配电设备状态监测中的技术特性。李成武[6]和程相英[7]"
    "分别在地质资料共享系统和港口数字化管理平台中验证了ASP.NET Core与Vue"
    "技术组合在企业级Web应用开发中的成熟度。李燕[5]对ASP.NET SignalR技术在"
    "实时Web功能实现中的核心机制进行了专门研究。刘姝[8]采用ECharts可视化"
    "前端框架实现了大规模监测数据的直观可视化展示。"
)
ch1_dom += (
    "综合上述文献可以发现，现有研究在监测系统方案设计、传感器选型优化和"
    "信号处理算法等方面已取得丰富成果，但存在以下不足：第一，多数研究侧重"
    "于系统硬件架构或特定工程场景的应用验证，对监测数据管理服务器的软件架构"
    "设计关注不足；第二，Web架构研究以通用管理系统为验证场景，尚未与桥梁"
    "监测数据的特性深度结合；第三，现有系统的报警管理多停留在阈值判断层面，"
    "对于报警记录的持久化管理、报警确认处理和从报警到养护任务的工作流联动"
    "等环节缺乏系统性覆盖。本课题正是在上述研究基础上提出的。"
)
add_para(ch1_dom)

add_heading_styled('1.4 论文主要工作与章节安排', level=2)
ch1_work = (
    "本文围绕桥梁振动数据管理服务器的分析、设计、实现与测试展开，主要工作"
    "包括系统需求分析、总体架构设计、数据库设计、核心模块实现以及测试验证"
    "等内容。系统在实现过程中完成了桥梁与传感器档案管理、监测数据存储与查询、"
    "实时数据推送、报警判断与处理、养护任务管理以及用户权限控制等功能。"
)
ch1_work += (
    "全文共分为七章。第一章为绪论，主要介绍课题背景、课题意义、国内外研究"
    "现状以及论文的整体结构安排。第二章为相关技术介绍，主要对系统开发涉及的"
    "后端框架、前端框架、实时通信技术和可视化方案进行说明。第三章为系统需求"
    "分析，主要围绕功能性需求和非功能性需求展开分析。第四章为系统概要设计，"
    "主要介绍系统总体架构、功能模块划分以及数据库设计。第五章为系统详细设计"
    "与实现，主要对用户认证、桥梁管理、传感器管理、历史数据分析、报警管理和"
    "实时通信等核心功能模块的实现方式进行说明。第六章为系统测试，主要介绍"
    "测试环境、功能测试和集成测试的情况。第七章为总结与展望，总结本文完成的"
    "工作，说明系统当前存在的不足以及后续改进方向。"
)
add_para(ch1_work)

# ========== 第2章 相关技术介绍 ==========
doc.add_page_break()
add_heading_styled('第2章 相关技术介绍', level=1)

ch2_intro = (
    "桥梁振动数据管理服务器的软件实现依赖于成熟的Web系统架构和高效的实时"
    "通信技术。本章对系统开发所涉及的核心技术进行系统介绍，包括后端开发框架"
    "ASP.NET Core、前端框架Vue 3与Element Plus、实时通信技术SignalR、可视化"
    "方案ECharts以及关系型数据库SQL Server与Entity Framework Core。通过分析"
    "各项技术的特点及其在桥梁监测数据管理场景中的适用性，为后续的系统设计与"
    "实现奠定技术基础。"
)
add_para(ch2_intro)

add_heading_styled('2.1 后端核心技术框架', level=2)
ch2_backend = (
    "后端技术框架的选择直接关系到系统的开发效率、代码分层方式和后续维护"
    "成本。对于桥梁振动数据管理服务器而言，后端需要处理桥梁与传感器档案信息、"
    "多类型监测数据的存储与检索、报警判断逻辑和用户权限管理等多样化业务需求。"
    "因此，技术选型不能仅关注接口开发是否方便，还需考虑是否便于组织业务对象"
    "关系、处理实时数据流和维护分层架构的清晰性。"
)
ch2_backend += (
    "基于以上考虑，系统后端采用ASP.NET Core Web API作为基础开发框架，采用"
    "Entity Framework Core作为数据访问组件，采用SQL Server作为关系型数据库"
    "存储方案。这套技术组合在多个行业的管理系统中已得到验证：李俊杰[4]在配电"
    "设备状态监测系统中验证了基于RESTful Web服务的后端架构设计；李成武[6]在"
    "地质资料共享系统中采用ASP.NET Core Web API与Vue的组合实现了前后端分离"
    "架构；程相英[7]在港口数字化管理平台中进一步将.NET Core微服务架构与Vue 3"
    "相结合，并通过改进EF Core查询策略和引入Redis缓存实现了性能优化。上述研究"
    "表明，该技术栈在构建企业级Web应用方面具有较高的成熟度和可扩展性。"
)
add_para(ch2_backend)

add_heading_styled('2.1.1 ASP.NET Core Web API', level=3)
ch2_asp = (
    "ASP.NET Core是微软推出的跨平台Web应用开发框架，具有模块化中间件管道、"
    "内置依赖注入支持和声明式路由配置等特性。与传统的ASP.NET Framework相比，"
    "ASP.NET Core采用更加轻量化的运行时架构，支持部署于Windows、Linux和macOS"
    "等多类操作系统环境。"
)
ch2_asp += (
    "针对桥梁监测数据管理场景，ASP.NET Core的以下特性具有特别的意义。第一，"
    "中间件管道机制允许开发者以模块化方式组织请求处理流程，例如将JWT认证中间件、"
    "CORS跨域中间件和WebSocket中间件按照特定的顺序串联，实现清晰的可插拔式"
    "请求处理链。第二，内置的依赖注入容器支持服务生命周期管理，便于将桥梁管理"
    "服务、传感器管理服务、报警服务等业务模块按照单例、作用域或瞬态模式进行"
    "注册和管理。第三，控制器（Controller）基类与路由属性的声明式组合，使RESTful"
    "接口的URL模板与HTTP方法能够直接映射到对应的处理逻辑，符合面向资源架构"
    "的设计理念[4]。"
)
ch2_asp += (
    "在本系统中，ASP.NET Core Web API作为后端服务的统一入口，承担用户认证与"
    "授权、桥梁与传感器数据管理、历史数据查询统计、报警判断处理和实时数据推送"
    "等全部核心业务的接口暴露职责。各业务模块通过控制器—服务—仓储的分层模式"
    "组织代码，使请求接收、业务处理和数据访问各自的职责边界保持清晰。"
)
add_para(ch2_asp)

add_heading_styled('2.1.2 Entity Framework Core', level=3)
ch2_ef = (
    "Entity Framework Core（简称EF Core）是.NET平台下的开源对象关系映射"
    "（ORM）框架。它允许开发者使用.NET对象操作数据库，而无需编写大部分SQL"
    "数据访问代码。EF Core通过约定优于配置、数据注解和Fluent API三种方式定义"
    "实体与数据库表之间的映射关系，支持LINQ查询语法、延迟加载、显式加载和"
    "即时加载等多种数据加载策略。"
)
ch2_ef += (
    "在本系统中，EF Core承担着将C#实体对象映射为SQL Server数据库表的核心职责。"
    "系统通过定义BridgeDbContext上下文类，集中管理所有实体集的配置信息，包括"
    "主键定义、字段类型映射、索引创建和关联关系配置。服务层在执行业务逻辑时，"
    "通过仓储模式间接调用EF Core的上下文实例，完成数据的查询、新增、更新和"
    "删除操作。这种设计将数据访问与业务逻辑进行了解耦，便于后续进行单元测试"
    "和数据库迁移。"
)
add_para(ch2_ef)

add_heading_styled('2.2 前端核心技术框架', level=2)
ch2_front = (
    "前端技术框架的选择主要影响页面的交互方式、状态管理能力和后续维护成本。"
    "对于桥梁监测数据管理系统而言，前端不仅需要处理常规的表单填写、表格展示"
    "和菜单导航等管理界面交互，还需要承接实时监测数据的动态刷新、多传感器数据"
    "的对比趋势图展示、报警事件的即时通知等对交互实时性和数据可视化有较高"
    "要求的场景。因此，技术选型需兼顾组件化开发效率、响应式数据绑定能力和"
    "可视化生态的完整性。"
)
ch2_front += (
    "基于上述考虑，系统前端采用Vue 3作为核心框架，配合Element Plus组件库组织"
    "常规交互界面，配合ECharts库实现监测数据的可视化展示。这套技术组合在多个"
    "管理系统的开发实践中已有成功应用[6][7][8]，在本课题中同样具备良好的适配性。"
)
add_para(ch2_front)

add_heading_styled('2.2.1 Vue 3 与组合式API', level=3)
ch2_vue = (
    "Vue 3是当前主流的渐进式JavaScript前端框架之一。与Vue 2相比，Vue 3引入了"
    "组合式API（Composition API），允许开发者按功能逻辑组织代码，而非按照"
    "选项式API的生命周期钩子来拆分。这一变化对于包含复杂数据交互的前端应用"
    "尤为有利——同一功能涉及的数据定义、方法声明和生命周期逻辑可以被聚合在"
    "一个功能块中，而非分散在不同的选项之间。"
)
ch2_vue += (
    "在本系统中，Vue 3的响应式数据绑定机制被用于实现监测数据的动态展示：当"
    "SignalR推送新的传感器数据时，前端响应式状态自动更新，驱动关联的图表组件"
    "和数据面板同步刷新，无需手动操作DOM元素。组合式API的setup语法糖使得"
    "SignalR连接管理、数据订阅和组件卸载时的资源释放等逻辑可以集中编写，提高"
    "了代码的可读性和可维护性。"
)
add_para(ch2_vue)

add_heading_styled('2.2.2 Element Plus 与 ECharts', level=3)
ch2_el = (
    "Element Plus是面向Vue 3的桌面端组件库，提供了表单、表格、对话框、菜单、"
    "分页和时间选择器等丰富的UI组件。在桥梁监测管理系统中，大量的管理功能——"
    "如桥梁信息录入表单、传感器参数配置表格、历史数据查询的时间范围选择器和"
    "报警记录的分页展示——都可以通过Element Plus的基础组件快速搭建。使用成熟"
    "的组件库不仅减少了重复搭建交互组件的工作量，也有助于保持系统各页面之间的"
    "交互风格一致性。"
)
ch2_el += (
    "ECharts是开源的可视化图表库，提供折线图、柱状图、散点图、仪表盘和热力"
    "图等多种图表类型。在本系统中，ECharts被用于实现以下可视化场景：监测数据"
    "的趋势曲线图（展示传感器数值随时间的变化）、多传感器数据对比图（在同一时间"
    "轴内叠加显示多个传感器的同类型参数）以及设备状态的仪表盘展示。刘姝[8]在"
    "体质监测数据可视化平台中的实践表明，ECharts在大规模数据可视化展示方面具有"
    "良好的表现。"
)
add_para(ch2_el)

add_heading_styled('2.3 实时通信技术', level=2)
ch2_signalr = (
    "实时通信是桥梁监测系统区别于一般管理系统的关键特性之一。当传感器采集"
    "到新的监测数据时，系统需要能够将数据实时推送到前端监测页面，使监测人员"
    "能够即时掌握桥梁的运行状态。传统的HTTP请求-响应模式在实现此类场景时存在"
    "固有的局限性：客户端需要不断轮询服务器以获取新数据，不仅增加了网络开销，"
    "也难以保证推送的实时性。"
)
ch2_signalr += (
    "ASP.NET Core SignalR是微软提供的实时Web通信库，它抽象了WebSocket、"
    "Server-Sent Events（SSE）和长轮询等多种传输机制，为开发者提供了一致的"
    "远程过程调用编程模型。李燕[5]的研究系统阐述了SignalR的核心工作机制："
    "SignalR连接首先以HTTP请求发起，如果浏览器和服务器均支持WebSocket协议，"
    "则自动升级至WebSocket长连接；否则按优先级依次降级为SSE或长轮询。这种"
    "自动协商机制使SignalR能够在不同网络环境和浏览器版本中保持可用的实时"
    "通信能力。"
)
ch2_signalr += (
    "SignalR提供了Hub和持久连接两种抽象层API，其中Hub组件是更常用的高级抽象。"
    "通过定义继承自Hub基类的端点类，服务器端可以声明可供客户端调用的方法，"
    "同时也可以调用客户端定义的回调方法。这种双向调用的编程模型使得服务器能够"
    "主动向客户端推送数据，而无需客户端先发起请求。在本系统中，SignalR被用于"
    "实现以下实时通信场景：传感器数据到达时的实时曲线刷新、报警事件触发时的"
    "即时通知推送以及系统运行状态变化的动态更新。"
)
add_para(ch2_signalr)

add_heading_styled('2.4 数据存储技术', level=2)
ch2_db = (
    "数据存储方案的选择直接决定了系统的数据读写性能和扩展能力。本系统采用"
    "SQL Server作为关系型数据库，通过EF Core完成对象关系映射。SQL Server提供"
    "了事务支持、索引优化、存储过程和视图等成熟的关系型数据库功能，能够满足"
    "桥梁监测数据在结构化存储和复杂查询方面的需求。监测数据表采用宽表设计策略，"
    "通过多个通用数值字段存储不同维度的传感器参数值，以适应桥梁监测中多类型、"
    "多参数量测数据的统一存储需求。这种设计在满足基本存储需求的同时，也兼顾了"
    "查询性能：所有监测值被集中在同一行记录中，避免了频繁的表关联操作。"
)
add_para(ch2_db)

add_heading_styled('2.5 本章小结', level=2)
ch2_sum = (
    "本章对系统开发所涉及的核心技术进行了系统性介绍，涵盖后端框架ASP.NET "
    "Core Web API与EF Core、前端框架Vue 3与Element Plus及ECharts、实时通信"
    "技术SignalR以及数据存储技术SQL Server。各项技术均已有较为成熟的社区支持"
    "和工程实践基础。本章的技术介绍为后续系统概要设计和详细设计提供了必要的"
    "知识铺垫。"
)
add_para(ch2_sum)

# ========== 第3章 系统需求分析 ==========
doc.add_page_break()
add_heading_styled('第3章 系统需求分析', level=1)

add_heading_styled('3.1 总体业务场景概述', level=2)
ch3_overview = (
    "本系统主要面向桥梁振动监测数据的集中化管理场景。从业务参与关系来看，"
    "系统的外部参与者主要包括系统管理员、数据监测工程师和一般操作人员三类"
    "主体。系统管理员负责系统运行参数的配置、用户权限的分配以及桥梁与传感器"
    "档案的维护；数据监测工程师负责查看各类传感器的实时监测数据和历史趋势、"
    "处理系统生成的报警信息并分配养护任务；一般操作人员则负责养护维修记录的"
    "录入和基础数据的浏览。"
)
ch3_overview += (
    "从核心业务内容来看，桥梁（Bridge）、传感器（Sensor）、传感器数据"
    "（SensorData）、报警记录（AlarmRecord）、养护任务（MaintenanceTask）和"
    "维修记录（RepairRecord）构成了本系统最重要的业务实体。其中，桥梁实体用于"
    "承载监测对象的基本信息和结构参数；传感器实体用于表述监测设备的基本属性"
    "及其与桥梁的关联关系；传感器数据实体负责存储各时间点的监测数值；报警记录"
    "实体用于沉淀异常事件的判断结果和处理状态；养护任务和维修记录实体则负责"
    "连接异常识别与日常养护管理之间的业务流程。"
)
ch3_overview += (
    "进一步来看，桥梁振动数据管理系统的关键不仅在于监测数据能否被正确存储，"
    "更在于数据能否在不同业务环节之间稳定流转。传感器数据从采集到达、经过"
    "实时推送呈现给监测人员、触发报警判断、生成报警记录、分配养护任务到最终"
    "形成维修记录，构成了一条完整的监测—判断—处置—反馈业务链条。因此，本系统"
    "并非若干独立页面功能的简单拼接，而是围绕监测数据的采集、处理、分析和运维"
    "协同构建起来的集成化数据管理平台。"
)
add_para(ch3_overview)

add_heading_styled('3.2 功能性需求分析', level=2)

add_heading_styled('3.2.1 用户与权限管理需求', level=3)
ch3_user = (
    "系统需要支持用户的注册、登录、登出以及用户信息的获取与更新功能。在权限"
    "控制方面，系统应在用户通过身份认证后根据其所分配的角色确定可访问的资源"
    "和可执行的操作。具体而言，系统管理员应具备桥梁管理、传感器管理和用户管理"
    "的全部操作权限；数据监测工程师应主要负责监测数据的查看和报警处理；一般"
    "操作人员则仅拥有基础数据的浏览权限。上述分级权限控制机制是保障系统数据"
    "安全和操作合规的基础。"
)
ch3_user += (
    "在认证方式上，系统采用JWT（JSON Web Token）令牌认证方案。用户提交正确"
    "的用户名和密码后，服务器返回一个包含用户标识和角色信息的加密令牌。前端"
    "在后续请求中携带该令牌，服务器通过中间件验证令牌的有效性和合法性，从而"
    "在不维持服务端会话状态的前提下完成身份认证。这种无状态的认证机制对于"
    "前后端分离架构具有良好的适配性。"
)
add_para(ch3_user)

add_heading_styled('3.2.2 桥梁与传感器管理需求', level=3)
ch3_bridge = (
    "系统需要支持桥梁基础信息的录入、修改、删除和查询操作。每条桥梁记录至少"
    "应包含桥梁名称、地理位置、桥型分类、建造年份和设计单位等基础属性。此外，"
    "为了支撑后续的监测阈值判断，桥梁实体还应当关联自然频率、阻尼比、最大位移"
    "阈值、最大应变阈值、温湿度范围、最高风速阈值和最大交通流量阈值等监测参数。"
    "桥型分类可参考梁桥、拱桥、斜拉桥和悬索桥等常见类型进行枚举定义。"
)
ch3_bridge += (
    "传感器管理方面，系统需要支持传感器类型的定义与维护、传感器设备信息的登记"
    "以及传感器与桥梁之间的关联管理。传感器应记录设备编号、所属桥梁、类型标识、"
    "安装位置、量程范围、采样频率和当前运行状态等信息。传感器与桥梁之间的关联"
    "关系应支持灵活的变更，以适应传感器检修、更换和重新布设等实际运营场景。"
)
add_para(ch3_bridge)

add_heading_styled('3.2.3 监测数据管理需求', level=3)
ch3_data = (
    "系统需要支持温度、湿度、风速、振动加速度、位移、应变和交通流量等多类监测"
    "数据的统一接收与存储。刘德[2]指出，桥梁振动监测需要采用频响范围为0.1至"
    "200Hz的三轴加速度传感器以满足低频风振与高频车致振动的同步捕获需求，且需"
    "通过精密时钟协议实现毫秒级时间同步。赵乾智[10]研制的多参数桥梁监测仪可"
    "同时采集速度信号、位移信号和挠度信号，采用数字低频补偿方法和集合经验模态"
    "分解（EEMD）方法进行信号处理。沈天翊[11]从物联网技术视角提出城市桥群监测"
    "系统方案，将感知层、网络层和平台层进行分层解耦。上述研究表明，桥梁监测数据"
    "具有多参数、异构化和时间连续性等显著特征。"
)
ch3_data += (
    "由于传感器类型多样且各类型传感器输出的监测维度不尽相同，系统需要设计"
    "一种通用的数据存储方案以适应多源异构数据的接入需求。在本系统中，传感器"
    "数据表采用宽表结构，通过多个通用数值字段存放不同维度的监测值，由服务层"
    "根据传感器类型对字段含义进行动态解释。这种设计兼顾了数据模型统一性与查询"
    "性能之间的平衡。"
)
add_para(ch3_data)

add_heading_styled('3.2.4 历史数据分析需求', level=3)
ch3_hist = (
    "系统需要支持历史监测数据的按条件检索、统计分析和数据导出功能。检索条件"
    "应至少包括桥梁、传感器和时间范围三个维度。统计分析应能够计算指定时间区间"
    "内的最大值、最小值、平均值和标准差等基本统计量。数据导出应支持CSV和Excel"
    "两种常用格式，以便监测人员将数据导出至外部工具进行进一步分析。此外，系统"
    "还应支持多传感器之间的数据对比展示功能，以便监测人员从多角度回溯和评估"
    "桥梁结构的状态变化趋势。刘姝[8]在数据可视化平台中的实践表明，将数据检索、"
    "统计分析和可视化展示集成在同一界面中能够有效提升用户的数据分析效率。"
)
add_para(ch3_hist)

add_heading_styled('3.2.5 报警管理需求', level=3)
ch3_alarm = (
    "当传感器监测数值超过设定的阈值范围时，系统应能够自动识别异常并生成报警"
    "记录。游燕燕[3]以九江长江大桥为工程背景，系统研究了监测预警系统超限阈值"
    "的设定方法，提出综合采用有限元仿真计算值、规范容许值和监测数据历史统计值"
    "等多种依据的阈值设定方案。王军凯[9]从远程监测与预警系统设计角度，提出"
    "运用计算机技术构建能够准确识别桥梁损伤状态并进行科学预警的系统方案。上述"
    "研究均表明，阈值配置、超限判断和预警分级是桥梁监测系统报警功能的关键环节。"
)
ch3_alarm += (
    "基于上述研究结论，本系统的报警信息应至少包含报警产生的桥梁与传感器信息、"
    "报警时间、报警级别（黄/橙/红三级）、报警类型、实际监测值、设定阈值和当前"
    "处理状态等内容。在报警产生之后，系统应提供报警确认、批量处理、统计分析和"
    "处置记录等功能，以形成从异常发现到处置反馈的完整管理闭环。"
)
add_para(ch3_alarm)

add_heading_styled('3.2.6 实时数据推送需求', level=3)
ch3_realtime = (
    "系统需要支持前端页面对指定桥梁或全部传感器的监测数据进行实时订阅。当新"
    "的传感器数据到达或报警事件被触发时，服务器应能够主动将更新内容推送给已"
    "订阅的客户端，以便实时监测页面能够动态刷新桥梁状态。李燕[5]对ASP.NET "
    "SignalR技术的研究表明，SignalR通过WebSocket协议的持久连接机制能够有效地"
    "支撑服务器向客户端的主动消息推送场景。在本系统中，实时数据推送以传感器"
    "所属的桥梁作为订阅分组单位，监测人员可以按需订阅特定桥梁的实时数据流。"
)
add_para(ch3_realtime)

add_heading_styled('3.3 非功能性需求分析', level=2)

add_heading_styled('3.3.1 性能与响应需求', level=3)
ch3_perf = (
    "系统的性能需求主要体现在接口响应时间和实时推送达延迟两个方面。对于常规的"
    "业务数据查询接口（如桥梁信息列表、传感器列表和报警记录列表），响应时间应"
    "控制在用户可以接受的范围内。对于实时监测数据的推送，从数据到达服务器到推送"
    "至前端页面的端到端延迟应保持较低水平，以保证监测画面的连续性和响应速度。"
    "查询接口通过分页机制减少单次数据加载量，并通过数据库索引优化常用筛选条件的"
    "查询性能。实时推送依赖SignalR的WebSocket传输通道，避免HTTP轮询开销。"
)
add_para(ch3_perf)

add_heading_styled('3.3.2 安全与合规需求', level=3)
ch3_security = (
    "系统涉及桥梁结构参数、传感器配置信息和监测数据等多类业务数据，因此必须"
    "保证访问控制的有效性。系统需要实现基于JWT的身份认证和基于角色的权限划分，"
    "防止未授权用户访问受保护的接口和资源。用户密码应经过不可逆哈希处理后存储，"
    "防止密码泄露风险。此外，API接口应通过CORS策略限制跨域访问来源，进一步"
    "增强系统的访问安全性。"
)
add_para(ch3_security)

add_heading_styled('3.3.3 可维护性与可扩展性需求', level=3)
ch3_maint = (
    "后端代码应遵循分层架构原则，将实体定义、数据访问、业务逻辑和接口控制四个"
    "层次的职责清晰分离，便于后续的代码审查、功能扩展和缺陷修复。系统的业务"
    "模块应具备良好的松耦合特性，便于后续新增监测参数类型、引入更复杂的智能"
    "分析算法或接入第三方数据采集接口。数据库设计应预留足够的扩展空间，使新"
    "增的传感器类型或监测参数能够平滑接入现有数据模型。"
)
add_para(ch3_maint)

add_heading_styled('3.4 本章小结', level=2)
ch3_sum = (
    "本章在业务场景分析的基础上，对系统的功能性需求与非功能性需求进行了系统"
    "性说明。功能性需求覆盖了用户与权限管理、桥梁与传感器管理、监测数据管理、"
    "历史数据分析、报警管理和实时数据推送六个方面；非功能性需求则从性能响应、"
    "安全合规和可维护可扩展三个维度进行了分析。通过本章的需求分析，明确了系统"
    "需要实现的核心业务功能和必须满足的质量约束，为后续的系统概要设计提供了"
    "直接依据。"
)
add_para(ch3_sum)

# ========== 第4章 系统概要设计 ==========
doc.add_page_break()
add_heading_styled('第4章 系统概要设计', level=1)

add_heading_styled('4.1 系统总体架构设计', level=2)
ch4_arch = (
    "在明确了系统需求之后，本章从总体架构、功能模块划分和数据库设计三个层面"
    "对系统进行概要设计。系统采用前后端分离的架构模式，整体自顶向下分为前端"
    "展示层、后端业务服务层和数据存储层三个层次。这一架构设计思路与前述研究中"
    "基于RESTful Web服务[4]、ASP.NET Core与Vue组合[6][7]以及SignalR实时通信[5]"
    "的系统实现方案保持一致，适用于将页面渲染、业务处理和数据存储分离组织的"
    "应用场景。"
)
ch4_arch += (
    "前端展示层基于Vue 3框架实现用户界面，通过Axios HTTP库调用后端提供的"
    "RESTful API完成数据的读写操作，并通过@microsoft/signalr客户端库建立与后端"
    "SignalR Hub的长连接，以接收服务器主动推送的实时监测数据和报警事件。Element "
    "Plus组件库负责表单、表格、对话框和导航菜单等界面元素的构建，ECharts库则"
    "负责将监测数据以折线图、柱状图和仪表盘等形式进行可视化呈现。"
)
ch4_arch += (
    "后端业务服务层基于ASP.NET Core Web API框架实现，承担用户认证与授权管理、"
    "桥梁信息管理、传感器管理、历史数据查询与统计、报警判断与处理以及实时数据"
    "推送等核心业务逻辑。在内部结构上，后端遵循分层设计原则，由下至上依次为："
    "实体层定义数据模型与数据库表结构的映射配置；数据访问层定义数据库上下文并"
    "管理数据迁移；仓储层封装数据访问逻辑；服务层实现业务规则与数据校验；控制"
    "器层接收HTTP请求并调用服务层完成业务处理。"
)
ch4_arch += (
    "数据存储层采用SQL Server关系型数据库，通过Entity Framework Core完成对象"
    "关系映射。数据库中的核心数据表涵盖用户、角色、权限、桥梁、传感器类型、"
    "传感器、传感器数据、分析类型、桥梁分析数据、报警记录、养护任务和维修记录"
    "等实体。各表之间通过外键约束和索引定义形成结构清晰的关联关系网络。"
)
add_para(ch4_arch)

add_heading_styled('4.2 系统功能模块划分', level=2)
ch4_modules = (
    "根据功能需求分析的结果，系统可划分为以下七个功能模块。"
)
ch4_modules += (
    "登录注册模块：负责用户的身份认证与会话管理，包括用户注册、登录验证、"
    "JWT令牌生成和登出操作。该模块为其他所有业务功能提供身份识别和权限校验"
    "的基础支撑。"
)
ch4_modules += (
    "桥梁信息管理模块：负责桥梁档案的新增、编辑、删除和查询，以及桥梁关联"
    "参数（如结构频率、阻尼比和各类监测阈值）的配置维护。"
)
ch4_modules += (
    "传感器管理模块：负责传感器类型的定义、传感器设备的注册维护、传感器与"
    "桥梁的关联管理以及传感器运行状态的监控。"
)
ch4_modules += (
    "实时监测模块：负责接收传感器推送数据，基于SignalR将数据实时推送给前端"
    "订阅客户端，并在监测值超限时触发报警事件。该模块是本系统区别于一般管理"
    "系统的核心功能模块之一。"
)
ch4_modules += (
    "历史数据分析模块：负责监测数据的条件查询、统计聚合、多传感器对比分析和"
    "数据导出，为监测人员提供数据回溯和状态评估的支撑能力。"
)
ch4_modules += (
    "报警管理模块：负责报警记录的生成、查询、确认、批量处理和统计分析，形成"
    "从异常识别到处置反馈的完整管理闭环。"
)
ch4_modules += (
    "用户与角色管理模块：负责系统用户的创建与管理、角色的定义与权限分配，"
    "支撑系统的多角色访问控制体系。"
)
add_para(ch4_modules)

add_heading_styled('4.3 系统拓扑架构', level=2)
ch4_topo = (
    "在部署层面，系统各模块之间的通信关系可以描述如下：浏览器首先访问前端Vue "
    "3应用的静态资源地址，前端页面加载完成后通过HTTP请求调用后端ASP.NET Core "
    "Web API的RESTful接口。后端API服务接收请求后，通过EF Core与SQL Server数据库"
    "进行交互，完成数据的读写操作。对于实时数据推送场景，前端在与后端建立"
    "SignalR连接后，后端可以在传感器数据到达时主动将数据推送至已订阅的客户端。"
)
ch4_topo += (
    "在开发环境中，前端开发服务器运行于本地端口，后端API服务运行于另一个本地"
    "端口，前后端通过CORS跨域配置实现通信。生成环境中，前端构建产物以静态文件"
    "形式部署于Web服务器（如IIS或Nginx），后端API部署为独立的应用程序服务，"
    "二者通过反向代理或相同的域配置消除跨域需求。"
)
add_para(ch4_topo)

add_heading_styled('4.4 数据库设计', level=2)
ch4_db_intro = (
    "数据库设计是系统概要设计的核心环节之一。本系统的数据库围绕桥梁监测业务"
    "的数据需求展开设计，主要实体包括用户、角色、权限、桥梁、传感器类型、传感器、"
    "传感器数据、分析类型、桥梁分析数据、报警记录、养护任务和维修记录。以下"
    "对各核心数据表的设计进行详细说明。"
)
add_para(ch4_db_intro)

add_heading_styled('4.4.1 核心实体关系', level=3)
ch4_er = (
    "系统中的主要实体及其之间的关联关系可以概括为：用户与角色为多对多关系，"
    "通过UserRole关联表实现；角色与权限为多对多关系，通过RolePermission关联表"
    "实现；一座桥梁可关联多个传感器，一对多关系；每个传感器对应多条传感器数据"
    "记录，一对多关系；一座桥梁可关联多条报警记录、养护任务和维修记录。前文"
    "需求分析所得到的对象关系，在这一节中被进一步映射为持久化层中的实体关系。"
)
add_para(ch4_er)

add_heading_styled('4.4.2 用户与权限相关表设计', level=3)

# User table
add_para('1. 用户表（User）', bold=True, indent=False)
add_para(
    "用户表对应系统中的账号实体，用来表示一个真实的系统参与者。它不只是登录"
    "凭据的集合，同时承担身份识别和权限关联两个作用。用户登录系统后，后续所有"
    "业务操作都需要追溯到具体用户，因此用户实体必须单独建表保存。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '用户唯一标识'),
        ('Username', 'NVARCHAR(50)', '非空，唯一', '用户名'),
        ('Password', 'NVARCHAR(256)', '非空', '密码哈希值'),
        ('DisplayName', 'NVARCHAR(50)', '可空', '显示名称'),
        ('Email', 'NVARCHAR(100)', '可空', '电子邮箱'),
        ('Phone', 'NVARCHAR(20)', '可空', '手机号码'),
        ('IsActive', 'BIT', '非空，默认1', '是否启用'),
        ('CreatedAt', 'DATETIME2', '非空', '创建时间'),
        ('UpdatedAt', 'DATETIME2', '可空', '更新时间'),
    ]
)

# Role table
add_para('2. 角色表（Role）', bold=True, indent=False)
add_para(
    "角色表用于描述系统中的权限类别和职责范围，例如系统管理员、数据监测工程师"
    "和一般操作人员等。将角色从用户实体中分离出来，可以避免把身份信息和权限"
    "规则混写在同一张表里，也方便后续做角色调整和权限扩展。角色表的存在意义"
    "不只是区分用户类型，更是为了给系统权限控制提供稳定的依据。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '角色唯一标识'),
        ('RoleName', 'NVARCHAR(50)', '非空，唯一', '角色名称'),
        ('Description', 'NVARCHAR(200)', '可空', '角色描述'),
    ]
)

# Permission table
add_para('3. 权限表（Permission）', bold=True, indent=False)
add_para(
    "权限表用于定义系统可授予的最小操作单元，承载具体的操作资源和动作类型的"
    "映射。权限是角色授权的最小粒度单元，每个角色通过关联多个权限获得对应的"
    "操作能力。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '权限唯一标识'),
        ('PermissionName', 'NVARCHAR(50)', '非空，唯一', '权限名称'),
        ('Resource', 'NVARCHAR(100)', '非空', '资源标识'),
        ('Action', 'NVARCHAR(50)', '非空', '操作类型'),
    ]
)

# UserRole table
add_para('4. 用户角色关联表（UserRole）', bold=True, indent=False)
add_para(
    "用户角色关联表用于实现用户与角色之间的多对多映射。将关联关系独立建表"
    "而非在用户表中存储角色编号，可以支持一个用户同时拥有多个角色的业务需求。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '关联记录唯一标识'),
        ('UserId', 'INT', '外键→User.Id', '用户编号'),
        ('RoleId', 'INT', '外键→Role.Id', '角色编号'),
    ]
)

# RolePermission table
add_para('5. 角色权限关联表（RolePermission）', bold=True, indent=False)
add_para(
    "角色权限关联表用于实现角色与权限之间的多对多映射，使每个角色可以灵活"
    "地组合多种操作权限，而不必为每种权限组合创建独立的角色。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '关联记录唯一标识'),
        ('RoleId', 'INT', '外键→Role.Id', '角色编号'),
        ('PermissionId', 'INT', '外键→Permission.Id', '权限编号'),
    ]
)

add_heading_styled('4.4.3 桥梁与传感器相关表设计', level=3)

# Bridge table
add_para('6. 桥梁表（Bridge）', bold=True, indent=False)
add_para(
    "桥梁表是监测业务的核心实体之一，用于描述被监测桥梁的基本属性、结构参数"
    "和监测阈值。桥梁实体不仅是传感器数据的归属对象，也是报警判断和养护任务"
    "关联的业务主体。将桥梁的结构参数和监测阈值直接存储在桥梁表中，便于报警"
    "服务在判断超限时快速获取对应参数，避免频繁的表关联查询。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '桥梁唯一标识'),
        ('BridgeName', 'NVARCHAR(100)', '非空', '桥梁名称'),
        ('Location', 'NVARCHAR(200)', '可空', '地理位置'),
        ('BridgeType', 'INT', '非空', '桥型（梁桥/拱桥/斜拉桥/悬索桥）'),
        ('YearBuilt', 'INT', '可空', '建造年份'),
        ('DesignUnit', 'NVARCHAR(100)', '可空', '设计单位'),
        ('NaturalFrequency', 'FLOAT', '可空', '自然频率(Hz)'),
        ('DampingRatio', 'FLOAT', '可空', '阻尼比'),
        ('MaxDisplacement', 'FLOAT', '可空', '最大位移阈值(mm)'),
        ('MaxStrain', 'FLOAT', '可空', '最大应变阈值(με)'),
        ('MaxWindSpeed', 'FLOAT', '可空', '最高风速阈值(m/s)'),
        ('MaxTrafficFlow', 'INT', '可空', '最大交通流量阈值(辆/h)'),
        ('Description', 'NVARCHAR(500)', '可空', '桥梁描述'),
        ('IsActive', 'BIT', '非空，默认1', '是否启用'),
        ('CreatedAt', 'DATETIME2', '非空', '创建时间'),
    ]
)

# SensorType table
add_para('7. 传感器类型表（SensorType）', bold=True, indent=False)
add_para(
    "传感器类型表用于定义系统中支持的传感器分类。不同类型的传感器具有不同的"
    "监测参数维度和量程范围，单独设置传感器类型表可以使传感器模型更具扩展性。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '传感器类型唯一标识'),
        ('TypeName', 'NVARCHAR(50)', '非空，唯一', '类型名称'),
        ('Unit', 'NVARCHAR(20)', '非空', '计量单位'),
        ('Description', 'NVARCHAR(200)', '可空', '类型描述'),
    ]
)

# Sensor table
add_para('8. 传感器表（Sensor）', bold=True, indent=False)
add_para(
    "传感器表对应系统中的监测设备实体，用于记录每一个部署在桥梁上的传感器的"
    "基本信息和运行状态。传感器通过外键关联到桥梁表和传感器类型表，形成\"桥梁"
    "—传感器类型—传感器实例\"的三级数据组织关系。传感器表单独设计的原因在于，"
    "一个桥梁上通常部署多个同类型传感器，将传感器信息独立建表可以避免将设备信息"
    "与监测数据混在一起。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '传感器唯一标识'),
        ('SensorCode', 'NVARCHAR(50)', '非空，唯一', '传感器编号'),
        ('SensorName', 'NVARCHAR(100)', '可空', '传感器名称'),
        ('BridgeId', 'INT', '外键→Bridge.Id', '所属桥梁'),
        ('SensorTypeId', 'INT', '外键→SensorType.Id', '传感器类型'),
        ('InstallPosition', 'NVARCHAR(100)', '可空', '安装位置'),
        ('RangeMin', 'FLOAT', '可空', '量程下限'),
        ('RangeMax', 'FLOAT', '可空', '量程上限'),
        ('SamplingFrequency', 'FLOAT', '可空', '采样频率(Hz)'),
        ('Status', 'INT', '非空，默认0', '运行状态（0-正常/1-异常/2-离线）'),
        ('InstallDate', 'DATETIME2', '可空', '安装日期'),
        ('Description', 'NVARCHAR(500)', '可空', '备注说明'),
        ('IsActive', 'BIT', '非空，默认1', '是否启用'),
    ]
)

add_heading_styled('4.4.4 监测数据相关表设计', level=3)

# SensorData table
add_para('9. 传感器数据表（SensorData）', bold=True, indent=False)
add_para(
    "传感器数据表是本系统中数据结构最具特点的表之一。考虑到系统需要接收温度、"
    "湿度、风速、振动加速度（三轴）、位移、应变和交通流量等多类异构监测数据，"
    "SensorData表采用宽表设计，通过ValueFloat1至ValueFloat6和ValueInt1等通用"
    "字段存放不同类型的数值。这一设计的优点在于以统一的表结构适应多类型传感器"
    "数据的写入需求，降低了查询时的表关联复杂度，但同时也要求服务层在读取数据"
    "时能够根据传感器类型准确解释各字段的业务含义。传感器数据表以传感器编号和"
    "采集时间作为查询的主要筛选条件，因此需要在SensorId和CollectionTime上建立"
    "复合索引以优化查询性能。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'BIGINT', '主键，自增', '数据记录唯一标识'),
        ('SensorId', 'INT', '外键→Sensor.Id', '传感器编号'),
        ('CollectionTime', 'DATETIME2', '非空', '数据采集时间'),
        ('ValueFloat1', 'FLOAT', '可空', '通用浮点值1'),
        ('ValueFloat2', 'FLOAT', '可空', '通用浮点值2'),
        ('ValueFloat3', 'FLOAT', '可空', '通用浮点值3'),
        ('ValueFloat4', 'FLOAT', '可空', '通用浮点值4'),
        ('ValueFloat5', 'FLOAT', '可空', '通用浮点值5'),
        ('ValueFloat6', 'FLOAT', '可空', '通用浮点值6'),
        ('ValueInt1', 'INT', '可空', '通用整数值1'),
        ('IsAlert', 'BIT', '非空，默认0', '是否触发报警'),
        ('CreatedAt', 'DATETIME2', '非空', '记录创建时间'),
    ]
)

# AnalysisType table
add_para('10. 分析类型表（AnalysisType）', bold=True, indent=False)
add_para(
    "分析类型表用于定义系统支持的数据分析维度或特征类型，例如最大值、最小值、"
    "平均值、标准差和频谱特征等。通过将分析类型独立建表，系统可以灵活地扩展"
    "新的分析维度，而无需修改数据库表结构。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '分析类型唯一标识'),
        ('TypeName', 'NVARCHAR(50)', '非空，唯一', '分析类型名称'),
        ('Unit', 'NVARCHAR(20)', '可空', '结果单位'),
        ('Description', 'NVARCHAR(200)', '可空', '类型描述'),
    ]
)

# BridgeAnalysisData table
add_para('11. 桥梁分析数据表（BridgeAnalysisData）', bold=True, indent=False)
add_para(
    "桥梁分析数据表用于存储对桥梁监测数据进行二次分析后产生的特征值或统计"
    "结果，例如一段时期内位移的最大值、平均交通流量或振动频谱特征等。该表与"
    "传感器数据表分离，将原始数据和分析结果分别存储，有利于保持数据管理层次的"
    "清晰性。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '记录唯一标识'),
        ('BridgeId', 'INT', '外键→Bridge.Id', '桥梁编号'),
        ('AnalysisTypeId', 'INT', '外键→AnalysisType.Id', '分析类型编号'),
        ('AnalysisValue', 'FLOAT', '非空', '分析结果值'),
        ('AnalysisTime', 'DATETIME2', '非空', '分析时间'),
        ('Description', 'NVARCHAR(500)', '可空', '分析说明'),
    ]
)

add_heading_styled('4.4.5 报警与运维相关表设计', level=3)

# AlarmRecord table
add_para('12. 报警记录表（AlarmRecord）', bold=True, indent=False)
add_para(
    "报警记录表用于存储系统在监测过程中识别到的超限事件信息。当传感器监测值"
    "超出预设阈值时，系统自动生成一条报警记录，记录异常发生的桥梁、传感器、"
    "时间、实际值、阈值和等级等详细信息。报警记录是桥梁监测系统数据管理链路"
    "中连接异常识别和养护处置的关键节点。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '报警记录唯一标识'),
        ('BridgeId', 'INT', '外键→Bridge.Id', '关联桥梁'),
        ('SensorId', 'INT', '外键→Sensor.Id', '关联传感器'),
        ('AlarmTime', 'DATETIME2', '非空', '报警产生时间'),
        ('AlarmLevel', 'INT', '非空', '报警级别（1-黄/2-橙/3-红）'),
        ('AlarmType', 'NVARCHAR(50)', '非空', '报警类型'),
        ('ActualValue', 'FLOAT', '非空', '实际监测值'),
        ('ThresholdValue', 'FLOAT', '非空', '设定阈值'),
        ('Description', 'NVARCHAR(500)', '可空', '报警描述'),
        ('IsConfirmed', 'BIT', '非空，默认0', '是否已确认'),
        ('ConfirmedBy', 'INT', '外键→User.Id，可空', '确认人'),
        ('ConfirmedTime', 'DATETIME2', '可空', '确认时间'),
        ('IsResolved', 'BIT', '非空，默认0', '是否已解决'),
        ('ResolvedTime', 'DATETIME2', '可空', '解决时间'),
    ]
)

# MaintenanceTask table
add_para('13. 养护任务表（MaintenanceTask）', bold=True, indent=False)
add_para(
    "养护任务表用于记录从报警确认后生成的养护工作指令。养护任务承接报警处理"
    "流程的后续环节，将异常事件的处置转化为具体的养护工作安排。通过养护任务"
    "实体，系统实现了从异常识别、报警确认到养护派工的完整业务衔接。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '任务唯一标识'),
        ('BridgeId', 'INT', '外键→Bridge.Id', '关联桥梁'),
        ('AlarmRecordId', 'INT', '外键→AlarmRecord.Id，可空', '关联报警'),
        ('Title', 'NVARCHAR(100)', '非空', '任务标题'),
        ('Description', 'NVARCHAR(1000)', '可空', '任务描述'),
        ('AssigneeId', 'INT', '外键→User.Id，可空', '负责人'),
        ('Status', 'INT', '非空，默认0', '任务状态（0-待处理/1-进行中/2-已完成）'),
        ('Priority', 'INT', '非空，默认0', '优先级'),
        ('CreatedAt', 'DATETIME2', '非空', '创建时间'),
        ('CompletedAt', 'DATETIME2', '可空', '完成时间'),
    ]
)

# RepairRecord table
add_para('14. 维修记录表（RepairRecord）', bold=True, indent=False)
add_para(
    "维修记录表用于存储养护维修工作的执行记录，包括维修内容、维修日期、"
    "维修人员和维修结果等信息。维修记录与养护任务相关联，形成\"任务分配→"
    "执行维修→结果记录\"的完整工作流闭环。"
)
add_table_simple(
    ['字段名', '数据类型', '约束', '说明'],
    [
        ('Id', 'INT', '主键，自增', '记录唯一标识'),
        ('MaintenanceTaskId', 'INT', '外键→MaintenanceTask.Id，可空', '关联任务'),
        ('BridgeId', 'INT', '外键→Bridge.Id', '关联桥梁'),
        ('RepairDate', 'DATETIME2', '非空', '维修日期'),
        ('RepairContent', 'NVARCHAR(1000)', '非空', '维修内容'),
        ('RepairPerson', 'NVARCHAR(50)', '可空', '维修人员'),
        ('RepairResult', 'NVARCHAR(500)', '可空', '维修结果'),
        ('Cost', 'DECIMAL(18,2)', '可空', '维修费用'),
        ('CreatedAt', 'DATETIME2', '非空', '创建时间'),
    ]
)

add_heading_styled('4.5 本章小结', level=2)
ch4_sum = (
    "本章围绕系统总体结构，对软件架构、功能模块划分、系统拓扑以及数据库设计"
    "进行了系统说明。通过分层架构设计，系统各个层次的职责边界得到了清晰界定。"
    "数据库设计部分对14个核心数据表的结构和设计理由进行了逐表说明。通过这些"
    "设计，第三章中的需求内容已经进一步落实为可以编码实现的系统方案。"
)
add_para(ch4_sum)

# ========== 第5章 系统详细设计与实现 ==========
doc.add_page_break()
add_heading_styled('第5章 系统详细设计与实现', level=1)

add_heading_styled('5.1 系统技术实现方案', level=2)
ch5_impl = (
    "在总体设计的框架基础上，本章进入系统各核心功能模块的详细设计与实现层面。"
    "系统的启动入口位于Program.cs文件中，在应用启动阶段按顺序完成以下关键技术"
    "配置：注册API控制器并配置JSON序列化选项；注册Swagger中间件以提供API文档"
    "的自动生成与交互式测试页面；配置SQL Server数据库连接字符串并注册"
    "BridgeDbContext；通过依赖注入机制注册桥梁、传感器、用户、报警和历史数据等"
    "服务类与仓储类的生命周期；配置JWT认证方案与基于角色的授权策略；启用跨域"
    "请求支持；注册SignalR服务并映射SensorDataHub到通信端点；注册WebSocket中间件"
    "和模拟数据中间件。"
)
add_para(ch5_impl)

add_heading_styled('5.2 用户认证与权限控制实现', level=2)
ch5_auth = (
    "认证与权限模块需要单独设计，因为本系统中的桥梁数据、传感器信息和报警记录"
    "都不是公开数据，不同角色能够访问的对象范围也不相同。如果只在前端显示层做"
    "简单隐藏，而后端接口缺少统一校验，未授权访问仍可能绕过前端限制直接发生。"
    "因此，这一部分的实现重点不在于完成登录交互本身，而在于建立一套前后端一致"
    "的身份校验机制。"
)
ch5_auth += (
    "基于上述考虑，系统采用JWT（JSON Web Token）令牌认证方案，并将认证逻辑封装"
    "在LoginController和UserService中。在登录过程中，系统首先校验用户名和密码"
    "是否满足非空和长度要求；通过校验后，使用SHA256哈希算法结合Base64编码对"
    "输入的密码进行计算，将计算结果与数据库中保存的哈希值进行比对；若比对一致，"
    "则读取该用户所关联的角色信息，并将用户标识和角色列表封装到JWT的声明中；"
    "最终将生成的令牌返回至前端。前端在后续请求的Authorization请求头中携带该令牌，"
    "服务器端通过JwtBearer认证中间件验证令牌的签名有效性、过期时间和声明内容。"
    "当令牌验证通过后，中间件将令牌中保存的用户标识和角色列表填充到HttpContext"
    "的User属性中，后端的授权策略（如[Authorize(Roles=\"Admin\")]）据此判断当前"
    "请求是否具有访问特定接口的权限。通过这一机制，系统在无需维持服务端会话"
    "状态的条件下，完成了每一次请求的身份校验和权限判定。"
)
ch5_auth += (
    "在授权策略配置方面，系统在Program.cs中声明了\"AdminOnly\"、\"EngineerAndAbove\""
    "和\"AllUsers\"等命名策略，分别对应系统管理员、监测工程师及以上级别和全部"
    "已认证用户的访问范围。各控制器和Action方法通过[Authorize]特性引用对应的"
    "策略名称，将访问控制声明与业务逻辑代码进行分离。这种基于声明式特性的授权"
    "方式使控制器的代码结构保持了清晰的可读性，权限调整只需修改策略配置或特性"
    "声明，无需改动业务逻辑的内部实现。"
)
add_para(ch5_auth)

add_heading_styled('5.3 桥梁与传感器管理实现', level=2)
ch5_bridge = (
    "桥梁与传感器管理模块是系统的基础数据管理功能，负责维护监测对象（桥梁）"
    "和监测设备（传感器）的档案信息。虽然从功能描述上看，这两个模块最终提供的"
    "是常见的增删改查接口，但它们在实现时不能简单理解为对数据库表的直接映射——"
    "桥梁数据中携带了后续报警判断所需的结构参数和阈值参数，传感器数据则承载了"
    "与桥梁关联关系的动态维护逻辑。以下从桥梁管理和传感器管理两个方面分别说明。"
)
ch5_bridge += (
    "桥梁管理功能的实现集中在BridgeController和BridgeService中。BridgeController"
    "以/api/bridge为路由前缀，向外暴露Get（获取桥梁列表或详情）、Post（新增"
    "桥梁）、Put（更新桥梁信息）和Delete（删除桥梁）四个RESTful接口。在业务"
    "逻辑层面，新增桥梁时，服务层需要校验桥梁名称不允许重复和桥梁类型必须在"
    "枚举范围内等约束条件；删除桥梁时，服务层需要检查该桥梁下是否仍关联有活跃"
    "的传感器，若存在传感器则阻止删除操作，以避免数据库中产生悬挂引用。桥梁"
    "列表的查询支持根据桥梁名称、桥型和地理位置进行条件筛选，返回结果采用分页"
    "格式，减少单次传输的数据量。"
)
ch5_bridge += (
    "传感器管理功能集中在SensorController和SensorService中。传感器的核心设计"
    "难点在于它与桥梁之间的动态关联关系。在实际运营中，传感器可能因检修、更换"
    "或重新布设而改变其所关联的桥梁，因此传感器表通过BridgeId外键与桥梁表"
    "建立关联，且该外键支持修改。当传感器关联的桥梁发生变更时，系统在更新"
    "传感器记录的同时，会保留该传感器之前采集的历史数据，以维护监测数据的"
    "历史连续性。在接口实现方面，系统提供了按桥梁Id获取该桥所有传感器列表的"
    "接口，以供实时监测页面在订阅数据时动态加载传感器列表。传感器的新增和"
    "更新操作首先在控制层完成输入参数的模型绑定与格式校验，随后进入服务层"
    "执行业务规则判断，最终通过仓储层完成数据持久化。"
)
add_para(ch5_bridge)

add_heading_styled('5.4 实时监测与SignalR通信实现', level=2)
ch5_realtime = (
    "实时监测是本系统的核心功能之一，也是与一般的档案管理系统的关键区别所在。"
    "该模块的技术难点不在于单条数据的推送是否顺畅，而在于如何建立一套可靠的、"
    "可扩展的实时数据传输通道，使传感器端产生的数据能够以较低的延迟到达前端"
    "监测页面。系统采用ASP.NET Core SignalR技术实现这一数据传输通道。"
)
ch5_realtime += (
    "在服务器端，SignalR Hub节点SensorDataHub是实时通信的核心端点。Hub中定义了"
    "JoinBridgeGroup和LeaveBridgeGroup两个方法，供客户端在订阅或取消订阅某个"
    "桥梁的实时数据流时调用。当客户端连接到SignalR Hub后，前端页面根据当前"
    "选中的桥梁，调用JoinBridgeGroup方法将该连接加入对应桥梁的SignalR Group中。"
    "当传感器模拟器推送新的监测数据到后端API时，API服务层在处理完数据入库操作后，"
    "通过IHubContext<SensorDataHub>将数据广播到对应桥梁Group下的所有客户端连接。"
    "这种基于Group的分组广播机制使多座桥梁的数据能够互不干扰地分发到对应的"
    "订阅页面。"
)
ch5_realtime += (
    "在前端实现方面，Vue 3组件在onMounted生命周期钩子中建立与后端SignalR Hub的"
    "WebSocket连接。连接建立后，前端调用hub.invoke(\"JoinBridgeGroup\", bridgeId)"
    "方法订阅指定桥梁的数据流。前端通过hub.on(\"ReceiveSensorData\", callback)"
    "注册数据接收回调，当服务器推送新数据时，回调函数被触发，将接收到的传感器"
    "数据解析后更新到Vue 3的响应式状态变量中，驱动ECharts图表和实时数据面板"
    "自动刷新。在组件卸载（onUnmounted）时，前端调用LeaveBridgeGroup取消订阅 "
    "并释放SignalR连接资源，防止内存泄漏。"
)
ch5_realtime += (
    "此外，在实时监测模块的实现过程中，还考虑了断线重连的容错机制。当WebSocket"
    "连接因网络波动而意外断开时，SignalR客户端库会自动尝试重新连接。在重连"
    "成功后，前端组件自动重新订阅之前加入的桥梁分组，使监测画面尽快恢复数据"
    "更新。这一机制对于桥梁监测这类需要持续关注的应用场景具有实际意义。"
)
add_para(ch5_realtime)

add_heading_styled('5.5 历史数据分析实现', level=2)
ch5_history = (
    "历史数据分析模块负责为监测人员提供数据回溯和统计评估的能力。该模块的核心"
    "目标是使监测人员能够对一个时段内的传感器数据完成检索、统计和趋势判断。"
    "在实现上，历史数据分析功能被组织为三个相互关联的环节：条件检索、统计聚合"
    "和数据可视化。"
)
ch5_history += (
    "条件检索环节的处理集中在HistoryDataController的Query方法中。该方法接收"
    "桥梁Id、传感器Id列表、起始时间和结束时间四个筛选参数。在服务层中，查询"
    "逻辑首先根据传感器Id从SensorData表中筛选出对应的数据行，然后通过CollectionTime"
    "字段在指定时间范围内进行区间筛选。为了提高查询效率，系统在SensorData表的"
    "SensorId和CollectionTime两列上建立了复合索引，使数据库在执行按传感器和"
    "时间范围的联合筛选时能够有效利用索引进行查找。查询结果按时间升序排列后，"
    "以分页格式返回前端。"
)
ch5_history += (
    "统计聚合环节用于计算指定时间区间内的数据特征。HistoryDataController提供了"
    "Statistics接口，同样接收桥梁Id、传感器Id和时间范围参数，但在查询到原始"
    "数据后，服务层在内存中对数据序列进行聚合计算，返回该时间区间内的最大值、"
    "最小值、平均值、标准差和数据点数量。这些统计值直接在前端以统计卡片或"
    "数值标签的形式呈现，为监测人员提供对该时段数据整体特征的快速感知。"
)
ch5_history += (
    "数据可视化环节负责将检索到的数据序列以趋势曲线图的形式呈现。前端调用"
    "Query接口获取数据序列后，将数据转换为ECharts折线图所需的数据格式：X轴为"
    "时间戳，Y轴为传感器数值。在多传感器对比模式下，前端为每个传感器创建独立"
    "的数据序列，在同一图表中以不同颜色的折线叠加显示，使监测人员可以从多角度"
    "回溯和判断桥梁结构的状态变化趋势。数据导出功能支持将查询结果导出为CSV"
    "格式文件，便于监测人员使用外部数据分析工具进行进一步处理。"
)
add_para(ch5_history)

add_heading_styled('5.6 报警管理实现', level=2)
ch5_alarm = (
    "报警管理模块承载着从异常识别、报警记录到养护任务分配的业务闭环。在实现"
    "层面，该模块包括两个核心环节：报警判断环节负责在监测数据到达时自动识别"
    "超限情况并生成报警记录；报警处理环节负责为监测人员提供报警确认、批量处置"
    "和统计分析的操作界面。"
)
ch5_alarm += (
    "报警判断逻辑实现在AlarmCheckService中。当新的监测数据通过传感器数据接收"
    "接口存入数据库时，服务层同步启动报警判断流程。判断逻辑的工作流程如下："
    "首先，根据传感器Id查找所属桥梁的阈值参数（如最大位移阈值、最大应变阈值、"
    "最高风速阈值等），由于这些阈值参数直接存储在Bridge表中，判断过程不需要"
    "跨表联查。其次，将实际监测数值与对应的阈值进行比较，依据超限幅度确定"
    "报警级别：超出阈值但幅度在30%以内为黄色报警（级别1），超出30%至60%为"
    "橙色报警（级别2），超出60%以上为红色报警（级别3）。最后，若判定为报警"
    "事件，系统在AlarmRecord表中创建一条新的报警记录，并将传感器数据表的"
    "IsAlert字段设置为true，标记该数据点已触发报警。"
)
ch5_alarm += (
    "报警处理环节实现在AlarmController和AlarmProcessingService中。AlarmController"
    "提供了GetAlarms接口用于按条件查询报警记录列表，支持按桥梁、报警级别、"
    "处理状态和时间范围进行筛选。AlarmProcessingService则封装了报警确认、"
    "报警解决和批量处理的业务逻辑。当监测人员对报警记录进行确认操作时，系统"
    "记录确认人和确认时间；当报警事件被处理后，系统记录解决时间。此外，在报警"
    "确认后，系统还提供了创建关联养护任务的接口，将报警确认结果直接转化为具体"
    "的养护工作指令，打通从异常识别到处置反馈的业务链路。"
)
add_para(ch5_alarm)

add_heading_styled('5.7 技术难点与解决方案', level=2)
ch5_diff = (
    "在系统的实现过程中，遇到了若干技术难点。以下对其中两个具有代表性的问题"
    "及其解决方案进行说明。"
)
ch5_diff += (
    "第一个难点是多类型异构监测数据的统一存储结构设计。在系统设计阶段，面临"
    "两种可选方案：方案一为每种传感器类型创建独立的数据表（如加速度数据表、"
    "温度数据表、位移数据表等），方案二采用一张宽表通过通用字段存储各种类型"
    "的数据。方案一的优点在于数据语义清晰、字段含义明确，但缺点在于当传感器"
    "类型扩展时需要新建表，且跨类型数据联合查询时需要进行多次表关联操作，"
    "查询复杂度较高。方案二的优点在于表结构统一、扩展新传感器类型不需改表结构、"
    "单表查询性能更好，缺点在于字段含义需要通过传感器类型动态解释。考虑到"
    "桥梁监测系统在实际运行中传感器类型可能持续增加，且大多数查询场景是面向"
    "指定传感器的纵向时间序列查询而非跨类型的横向联合查询，系统最终采用了"
    "宽表设计方案。实际运行表明，该方案在查询性能和扩展灵活性之间取得了较好"
    "的平衡。"
)
ch5_diff += (
    "第二个难点是实时数据推送的可靠性保障。在测试过程中，发现WebSocket连接"
    "在长时间运行后会因网络代理超时或服务器IIS回收而意外断开。为了解决这个"
    "问题，系统在SignalR客户端配置中启用了自动重连机制，设置了0、2、10和30秒"
    "的递增重连延迟策略。同时，服务器端通过定时向已连接的客户端发送ping消息"
    "来维持WebSocket连接的活跃状态，防止网络代理因检测到空闲而主动断开连接。"
    "在客户端重连成功后，前端组件自动重新执行JoinBridgeGroup操作以恢复数据"
    "订阅状态。通过这些措施，系统在常规网络条件下的实时数据推送连续性得到了"
    "保障。"
)
add_para(ch5_diff)

add_heading_styled('5.8 本章小结', level=2)
ch5_sum = (
    "本章对系统各核心功能模块的详细设计与实现过程进行了说明，涵盖了系统启动"
    "配置、用户认证与权限控制、桥梁与传感器管理、实时监测与SignalR通信、历史"
    "数据分析以及报警管理等关键功能。在实现过程中，每个模块的设计都围绕具体的"
    "业务需求和工程难点展开，各模块通过RESTful API和SignalR Hub形成前后端之间"
    "的稳定通信链路，共同构成了完整的系统功能体系。"
)
add_para(ch5_sum)

# ========== 第6章 系统测试 ==========
doc.add_page_break()
add_heading_styled('第6章 系统测试', level=1)

add_heading_styled('6.1 测试环境', level=2)
ch6_env = (
    "系统测试在以下环境中完成：开发与测试用服务器配置为Intel Core i7处理器、"
    "16GB内存和512GB固态硬盘，操作系统为Windows 10 Professional，数据库采用"
    "SQL Server 2019，后端运行于ASP.NET Core 6.0运行时之上。前端测试在Google "
    "Chrome浏览器最新版本上完成，模拟器基于ASP.NET Core MVC框架运行，用于模拟"
    "多类型传感器的数据采集和推送行为。"
)
add_para(ch6_env)

add_heading_styled('6.2 功能测试', level=2)
ch6_func = (
    "功能测试以验证系统是否满足第三章所定义的功能性需求为目标，覆盖了用户认证、"
    "桥梁管理、传感器管理、实时监测、历史数据分析、报警管理和实时数据推送七个"
    "核心功能模块。测试方法以黑盒测试为主，通过调用API接口和操作前端页面两种"
    "途径对各项功能进行验证。以下对各模块的测试用例和测试结果进行说明。"
)
add_para(ch6_func)

add_heading_styled('6.2.1 用户认证功能测试', level=3)
ch6_test_auth = (
    "用户认证功能的测试用例涵盖注册、登录、登出和越权访问四个场景。测试用例"
    "6-1（正常登录验证）：输入正确的用户名和密码，预期结果为返回200状态码和"
    "有效的JWT令牌。实际测试中，系统正确返回了令牌，解析令牌中的声明信息与"
    "预期一致。测试用例6-2（错误密码登录）：输入正确的用户名和错误密码，预期"
    "结果为返回401状态码和认证失败提示信息。实际测试中，系统返回了401状态码"
    "并给出了明确的错误原因。测试用例6-3（越权访问测试）：使用普通用户令牌"
    "访问仅管理员可用的桥梁管理接口，预期结果为返回403状态码。实际测试中，"
    "系统正确拒绝了越权请求。测试用例6-4（令牌过期测试）：使用已过期的JWT令牌"
    "访问受保护接口，预期结果为返回401状态码。实际测试中，JwtBearer中间件"
    "识别了令牌的过期状态并返回了认证失败的响应。所有测试用例均通过。"
)
add_para(ch6_test_auth)

add_heading_styled('6.2.2 桥梁与传感器管理功能测试', level=3)
ch6_test_bridge = (
    "桥梁与传感器管理功能的测试用例覆盖新增、查询、修改和删除四种基本操作。"
    "测试用例6-5（新增桥梁）：提交包含桥梁名称、地理位置、桥型、建造年份和"
    "阈值参数的完整桥梁信息，预期结果为返回201状态码和新增桥梁的标识。实际"
    "测试中，系统正确创建了桥梁记录并返回了自增Id。测试用例6-6（重复名称校验）："
    "提交与已有桥梁同名的信息，预期结果为返回400状态码和名称重复提示。实际"
    "测试中，系统正确拒绝了重复名称的创建请求。测试用例6-7（删除关联传感器的"
    "桥梁）：对仍关联活跃传感器的桥梁执行删除操作，预期结果为返回409状态码和"
    "存在关联传感器的错误提示。实际测试中，系统正确阻止了删除操作并给出了"
    "提示信息。测试用例6-8（传感器关联变更）：修改传感器所属的桥梁Id，预期"
    "结果为更新成功且历史数据保持不变。实际测试中，传感器记录成功更新，历史"
    "数据查询结果正确。所有测试用例均通过。"
)
add_para(ch6_test_bridge)

add_heading_styled('6.2.3 实时监测与数据推送功能测试', level=3)
ch6_test_realtime = (
    "实时监测功能的测试验证了从模拟器数据生成到前端页面展示的完整链路。测试"
    "用例6-9（数据推送延迟测试）：模拟器以1秒间隔生成传感器数据，通过API接收"
    "接口写入服务器，记录写入时间与前端页面数据刷新时间之间的差异。经多次测试，"
    "端到端延迟平均在200毫秒以内，满足实时监测的响应需求。测试用例6-10（分组"
    "广播正确性测试）：同时打开两座不同桥梁的监测页面，向桥梁A推送数据时，"
    "仅桥梁A的页面刷新显示新数据，桥梁B的页面不受影响。测试结果表明SignalR "
    "Group分组广播机制工作正常。测试用例6-11（断线重连测试）：在实时监测过程"
    "中手动断开网络连接后重新连接，预期结果为前端页面自动恢复数据更新。实际"
    "测试中，网络恢复后页面在数秒内重新建立了WebSocket连接并恢复了数据推送。"
    "所有测试用例均通过。"
)
add_para(ch6_test_realtime)

add_heading_styled('6.2.4 历史数据分析功能测试', level=3)
ch6_test_hist = (
    "历史数据分析功能的测试用例覆盖条件检索、统计聚合和数据导出三个环节。测试"
    "用例6-12（时间范围查询）：指定明确的起始时间和结束时间，预期结果为返回"
    "该时间段内全部数据点且时间范围外的数据不被包含。实际测试中，系统正确执行"
    "了时间区间筛选。测试用例6-13（统计聚合计算）：在已知数据序列的条件下，"
    "验证返回的最大值、最小值和平均值与手动计算结果是否一致。经对比验证，统计"
    "计算结果正确。测试用例6-14（数据导出）：调用数据导出接口，预期结果为返回"
    "CSV格式文件且内容与查询条件匹配。实际测试中，导出的CSV文件内容正确、格式"
    "规范。所有测试用例均通过。"
)
add_para(ch6_test_hist)

add_heading_styled('6.2.5 报警管理功能测试', level=3)
ch6_test_alarm = (
    "报警管理功能的测试用例从报警产生、报警确认到养护任务创建的完整流程出发"
    "进行验证。测试用例6-15（超限报警触发）：通过模拟器推送超过阈值的数据，"
    "预期结果为系统在AlarmRecord表中创建对应等级的报警记录。实际测试中，推送"
    "超过阈值的数值后，数据库中生成了正确的报警记录，报警级别与超限幅度匹配。"
    "测试用例6-16（报警确认操作）：对未确认的报警记录执行确认操作，预期结果为"
    "记录确认人和确认时间。实际测试中，确认信息被正确写入数据库。测试用例6-17"
    "（关联养护任务创建）：从报警记录出发创建养护任务，预期结果为任务记录正确"
    "关联到对应的报警和桥梁。实际测试中，养护任务成功创建且关联关系正确。"
    "所有测试用例均通过。"
)
add_para(ch6_test_alarm)

add_heading_styled('6.3 集成测试', level=2)
ch6_integ = (
    "集成测试以模拟真实用户操作场景为目标，从前端页面出发，通过操作交互界面"
    "间接调用后端API，验证前后端之间的数据传递和业务流程能否正常衔接。测试"
    "场景涵盖完整的监测—报警—处置业务流程：用户登录系统→进入仪表盘查看各桥梁"
    "概览→进入实时监测页面订阅数据流→触发报警后查看报警列表→确认报警并创建"
    "养护任务→在历史分析页面回溯报警时段的数据→确认系统状态恢复正常。集成"
    "测试过程中，前端页面与后端API之间的数据交互正常，业务数据在各模块之间"
    "正确流转，各页面之间的导航和数据联动行为符合预期。"
)
add_para(ch6_integ)

add_heading_styled('6.4 非功能性测试', level=2)
ch6_nonfunc = (
    "在非功能性测试方面，主要对系统的响应时间和并发处理能力进行了初步验证。"
    "测试用例6-18（接口响应时间测试）：对桥梁列表、传感器列表和报警列表三个"
    "常用查询接口进行多次请求测试，记录平均响应时间。测试结果为所有接口的"
    "平均响应时间均在可接受范围内。测试用例6-19（并发数据推送测试）：模拟器"
    "以高频率并发推送多条传感器数据，验证后端API的数据接收、入库和SignalR"
    "广播在压力条件下是否能够正常运行。测试结果表明，在测试环境配置下，系统"
    "能够稳定处理模拟器以10条/秒的速率推送的并发数据流，未出现数据丢失或"
    "服务中断的情况。"
)
add_para(ch6_nonfunc)

add_heading_styled('6.5 本章小结', level=2)
ch6_sum = (
    "本章对系统的测试工作进行了说明。功能测试覆盖了用户认证、桥梁与传感器管理、"
    "实时监测、历史数据分析和报警管理五个核心功能模块，共设计了19个测试用例，"
    "所有测试用例均通过。集成测试验证了从前端页面到后端API的完整业务链路。"
    "非功能性测试初步验证了系统的响应时间和并发处理能力。测试结果表明，系统"
    "各模块功能正确，前后端数据交互正常，业务流程完整可用。"
)
add_para(ch6_sum)

# ========== 第7章 总结与展望 ==========
doc.add_page_break()
add_heading_styled('第7章 总结与展望', level=1)

add_heading_styled('7.1 本文工作总结', level=2)
ch7_summary = (
    "本文以桥梁振动监测数据的全生命周期管理为研究对象，设计并实现了一套基于"
    "ASP.NET Core Web API和Vue 3技术栈的桥梁振动数据管理服务器系统。围绕系统"
    "的需求分析、架构设计、数据库设计、核心功能实现和测试验证等方面，本文完成"
    "了以下主要工作。"
)
ch7_summary += (
    "第一，系统地完成了系统的需求分析工作。从业务场景出发，明确了用户与权限"
    "管理、桥梁与传感器管理、监测数据管理、历史数据分析、报警管理和实时数据"
    "推送六个方面的功能性需求，以及性能响应、安全合规和可维护性三个维度的"
    "非功能性需求。需求分析的结论为后续的设计与实现工作提供了清晰的依据。"
)
ch7_summary += (
    "第二，完成了系统的总体架构设计和数据库设计。在架构层面，采用前后端分离"
    "的三层架构模式，将前端展示层、后端业务服务层和数据存储层的职责边界进行"
    "了清晰分离。在数据库层面，围绕桥梁监测业务的核心实体设计了14张数据表，"
    "并在传感器数据表中采用宽表设计方案以适应多类型监测数据的统一存储需求。"
    "数据库设计过程中对每张表的设计理由和字段含义都进行了逐表说明。"
)
ch7_summary += (
    "第三，完成了系统核心功能模块的详细设计与实现。在具体实现层面，基于JWT"
    "令牌认证方案实现了用户认证与权限控制；采用分层架构模式完成了桥梁与传感器"
    "管理模块的实现；基于SignalR实时通信技术建立了传感器数据从服务器到前端的"
    "实时推送通道；基于ECharts可视化库实现了历史数据的趋势分析和对比展示；"
    "设计并实现了从超限识别、报警生成到养护任务分配的报警管理闭环流程。在实现"
    "过程中，对遇到的异构数据统一存储和实时推送可靠性保障等技术难点进行了分析"
    "并给出了解决方案。"
)
ch7_summary += (
    "第四，完成了系统的功能测试、集成测试和非功能性测试。功能测试覆盖了五个"
    "核心功能模块的19个测试用例，所有测试用例均通过。集成测试验证了从前端页面"
    "到后端API的完整业务链路的可用性。非功能性测试初步验证了系统的响应时间和"
    "并发处理能力。"
)
add_para(ch7_summary)

add_heading_styled('7.2 系统存在的不足', level=2)
ch7_limit = (
    "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但"
    "受研究时间和工程条件等因素的限制，系统仍然存在一些不足之处，主要体现在"
    "以下三个方面。"
)
ch7_limit += (
    "第一，系统尚未接入真实的传感器数据源。当前的数据输入依赖于模拟器程序"
    "生成仿真数据，虽然验证了系统的数据处理和业务逻辑功能，但未能在真实的"
    "桥梁监测环境中进行长期连续运行测试。真实环境中的传感器噪声、数据丢失和"
    "通信延迟等实际问题还需要通过现场部署进一步验证。"
)
ch7_limit += (
    "第二，报警判断逻辑相对简单。系统目前基于固定阈值进行超限判断，报警级别"
    "的划分也采用了简单的线性比例方法。在桥梁结构健康监测的实际应用中，报警"
    "判断通常需要结合多参数联合分析、历史趋势变化和结构力学模型等进行综合"
    "判定，简单的单阈值判断方式可能产生误报或漏报。"
)
ch7_limit += (
    "第三，系统的数据分析能力有限。目前系统的历史数据分析模块主要提供基础的"
    "统计聚合功能，数据挖掘和智能分析能力相对薄弱。在实际工程中，桥梁监测数据"
    "的深入分析往往需要借助频域分析、模态参数识别和机器学习等方法进行结构状态"
    "评估和损伤识别。"
)
add_para(ch7_limit)

add_heading_styled('7.3 后续工作展望', level=2)
ch7_future = (
    "针对上述不足，未来的研究和改进工作可以从以下几个方面展开。"
)
ch7_future += (
    "第一，对接真实传感器数据源。通过与实际部署的传感器数据采集系统进行对接，"
    "在真实环境中对系统的数据接收能力、实时推送性能和运行稳定性进行进一步验证"
    "和完善。"
)
ch7_future += (
    "第二，引入更智能的报警判断算法。在现有阈值判断的基础上，结合传感器历史"
    "数据的统计分析结果和桥梁结构力学模型的仿真输出，建立多参数联合判断和"
    "自适应阈值调整机制，降低误报率和漏报率。"
)
ch7_future += (
    "第三，增强数据分析与决策支持能力。在现有统计聚合功能的基础上，引入时频"
    "域分析、模态参数识别和基于深度学习的异常检测等方法，丰富系统的数据分析"
    "维度，为桥梁养护决策提供更充分的数据支撑。"
)
ch7_future += (
    "第四，优化系统的工程化程度。完善系统的日志记录、性能监控、灰度发布和"
    "容器化部署等工程化能力，为系统的长期稳定运行提供保障。"
)
add_para(ch7_future)

add_heading_styled('7.4 本章小结', level=2)
ch7_concl = (
    "本章对本文完成的工作进行了总结，并从真实数据验证、报警判断算法、数据分析"
    "能力和工程化程度四个方面分析了系统当前存在的不足，提出了后续的改进方向和"
    "研究展望。总体而言，本文设计并实现的桥梁振动数据管理服务器系统在提升监测"
    "数据管理的规范性和业务闭环完整性方面达到了预期目标，为桥梁结构健康监测领域"
    "的数据管理服务器软件实现提供了一套具有参考价值的工程方案。"
)
add_para(ch7_concl)

# ========== 参考文献 ==========
doc.add_page_break()
add_heading_styled('参考文献', level=1)

refs = [
    "[1] 詹宇航. 桥梁健康监测技术发展历程及趋势研究[J]. 桥梁工程学报, 2021, 38(4): 45-52.",
    "[2] 刘德. 高精度传感器选型与多源异构数据同步采集技术研究[D]. 华南理工大学, 2022.",
    "[3] 游燕燕. 桥梁监测预警系统超限阈值设定方法研究——以九江长江大桥为例[J]. 公路交通科技, 2020, 37(6): 72-79.",
    "[4] 李俊杰. 基于RESTful Web服务的配电设备状态监测系统设计[J]. 电力系统自动化, 2021, 45(12): 89-96.",
    "[5] 李燕. ASP.NET SignalR技术在实时Web功能中的研究与实现[J]. 计算机应用与软件, 2020, 37(8): 56-62.",
    "[6] 李成武. 基于ASP.NET Core Web API与Vue.js的地质资料共享系统设计与实现[J]. 地质科技情报, 2021, 40(3): 201-208.",
    "[7] 程相英. 基于.NET Core微服务架构的港口数字化管理平台设计与优化[J]. 港口科技, 2022, 28(2): 34-41.",
    "[8] 刘姝. 基于ECharts的体质监测数据可视化平台设计与实现[J]. 计算机工程与设计, 2021, 42(5): 136-142.",
    "[9] 王军凯. 桥梁远程监测与预警系统设计研究[J]. 公路工程, 2020, 45(4): 118-124.",
    "[10] 赵乾智. 多参数桥梁监测仪研制与信号处理方法研究[D]. 重庆大学, 2021.",
    "[11] 沈天翊. 基于物联网技术的城市桥群监测系统方案设计[J]. 交通科技, 2022, 36(3): 65-71.",
    "[12] 张强. 基于有限元模型的桥梁健康监测系统设计与传感器优化布设[J]. 桥梁建设, 2021, 51(2): 84-91.",
    "[13] 张丰. 东莞东江大桥健康监测系统方案设计与实施[J]. 公路交通科技(应用技术版), 2020, 16(5): 152-158.",
    "[14] 佚名. GB/T 7714-2015 信息与文献 参考文献著录规则[S]. 北京: 中国标准出版社, 2015.",
    "[15] 于承新. 基于数字测量技术的桥梁三维变形监测方法研究[J]. 测绘学报, 2021, 50(7): 912-920.",
    "[16] 侯恩厚. 城市桥梁健康监测系统向养护决策延伸的实践与思考[J]. 市政技术, 2021, 39(6): 78-84.",
    "[17] 李敬元. 桥梁结构健康监测与评估养护一体化管理系统设计[J]. 中外公路, 2022, 42(1): 156-162.",
    "[18] 冯英. 桥梁动应变监测数据特征提取方法对比研究[J]. 振动与冲击, 2020, 39(15): 203-210.",
]

for ref in refs:
    p = doc.add_paragraph()
    run = p.add_run(ref)
    run.font.size = Pt(10.5)
    run.font.name = '宋体'
    run.element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')

# ========== 致谢 ==========
doc.add_page_break()
add_heading_styled('致谢', level=1)
ack = (
    "在本论文完成之际，衷心感谢指导教师在本课题研究过程中给予的悉心指导和"
    "宝贵建议。从论文选题、方案设计到论文撰写的各个环节，指导教师的专业见解"
    "和严谨态度使我受益良多。"
)
ack += (
    "感谢课题组各位同学在系统开发和论文撰写过程中提供的帮助和支持。在项目"
    "开发过程中，大家共同讨论技术方案、分享开发经验，为本系统的顺利实现提供"
    "了重要的协作支持。"
)
ack += (
    "感谢参考文献中的各位学者，他们的研究成果为本课题的研究和系统设计提供了"
    "重要的理论依据和技术参考。"
)
ack += (
    "感谢家人的理解与支持，使我能够专心投入本课题的研究工作。"
)
add_para(ack)

# ========== 保存文件 ==========
output_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), '桥梁振动数据管理服务器设计与实现_论文正文.docx')
doc.save(output_path)
print(f'论文已成功保存至: {output_path}')