from __future__ import annotations

import re
from pathlib import Path

from docx import Document
from docx.text.paragraph import Paragraph


DOCX_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文.docx"
FALLBACK_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文_定稿修订.docx"


def delete_paragraph(paragraph: Paragraph) -> None:
    element = paragraph._element
    parent = element.getparent()
    if parent is not None:
        parent.remove(element)
    paragraph._p = paragraph._element = None


def renumber_citations(text: str) -> str:
    def repl(match: re.Match[str]) -> str:
        num = int(match.group(1))
        return f"[{num - 1}]" if num >= 15 else match.group(0)

    return re.sub(r"\[(\d+)\]", repl, text)


def main() -> None:
    doc = Document(DOCX_PATH)
    paragraphs = list(doc.paragraphs)

    replacements: dict[int, str] = {
        14: "As a critical component of transportation infrastructure, the structural safety of bridges is directly related to public safety and economic efficiency. With the continuous increase in the number of in-service bridges and the extension of their service life, traditional manual inspection and periodic detection methods can no longer meet the real-time health monitoring needs of large-scale bridge groups. Sensor-network-based Bridge Structural Health Monitoring (SHM) systems can collect real-time operational data of bridges, providing data support for structural safety assessment and maintenance decision-making. However, existing research on monitoring systems has mainly focused on sensor hardware selection, signal processing algorithms, and front-end data acquisition, with relatively insufficient attention paid to the software architecture design of the monitoring data management backend. To address these issues, this thesis takes the lifecycle management of bridge vibration monitoring data as the research object, and designs and implements a bridge vibration data management server system based on the ASP.NET Core Web API and Vue 3 technology stack. The system adopts a front-end and back-end separated architecture: the back-end uses ASP.NET Core Web API to build the business service layer, Entity Framework Core for object-relational mapping and data persistence, and SignalR for real-time data push via WebSocket; the front-end uses Vue 3 with Element Plus and ECharts to build a visual interface, covering dashboard overview, real-time monitoring, historical analysis, alarm management, and system settings modules. Test results show that the system can stably complete core business processes including user authentication, bridge and sensor data management, monitoring data query and statistics, alarm record processing, and SignalR-based real-time data push. The system achieves the expected goals in improving the standardization of bridge monitoring data management and the integrity of closed-loop management. This thesis provides a reference engineering solution for the software implementation of data management servers in the field of bridge structural health monitoring.",
        15: "Keywords: Bridge Health Monitoring; Data Management Server; ASP.NET Core; SignalR; Vue 3; Front-end and Back-end Separation; Closed-loop Management",
        32: "桥梁作为交通基础设施网络中的关键节点，其结构安全状况直接关系到人民群众的生命财产安全和区域经济的正常运行。根据交通运输部发布的统计数据，截至2023年底，全国公路桥梁总数已超过100万座，其中大量桥梁建于20世纪80至90年代，设计服役年限已接近或达到中期阶段。随着在役桥梁数量的持续增长和运营年限的不断延长，桥梁结构的老化、损伤和功能性退化问题日益突出，桥梁安全管理正面临前所未有的挑战。传统的桥梁养护管理主要依赖人工巡检和定期检测两种手段。人工巡检依赖工程师的目视观察和简单工具测量，对于结构内部的隐蔽损伤、疲劳裂纹的早期萌生以及材料性能的渐变劣化等难以有效识别。定期检测虽然能够借助专业仪器获取结构的状态参数，但检测周期通常为半年至一年一次，无法捕捉桥梁在台风、地震、重车超载等突发事件后的即时响应状态。上述局限性使得传统的养护管理模式难以满足现代桥梁安全管理对实时性、连续性和全面性的要求。近年来，随着传感技术、物联网通信和计算机技术的快速发展，基于传感器网络的桥梁结构健康监测（Structural Health Monitoring, SHM）技术逐步从理论研究走向工程应用。已有综述研究[1]系统回顾了桥梁健康监测技术的发展历程，指出该技术从20世纪70年代的人工检测阶段起步，到21世纪初已向多元化、智能化方向快速发展。以东莞东江大桥为背景的研究[13]详细阐述了包含自动化数据采集与监测、数据存储和管理、结构预警与安全评估等六大子系统的健康监测系统方案。另有研究[12]通过有限元模型分析方法，在关键截面布设传感器，构建了“三级监管、四级联动”的桥梁健康监管平台。这些研究成果表明，桥梁健康监测系统已经成为保障桥梁运营安全的重要技术手段。然而，现有桥梁健康监测系统的研究和工程实践主要集中在传感器硬件选型、测点布设优化和数据采集传输等前端环节。以东莞东江大桥为背景的研究[13]提出的数据管理系统采用分布式异构数据库和C/S与B/S混合架构，但其数据管理层更侧重于离线归档与定期评估。面向城市桥群的物联网监测系统研究[11]虽然涉及监测数据管理和预警功能，但对数据管理后端的软件架构设计阐述有限。相关研究[16][17]强调监测系统向养护决策延伸的趋势，但在软件实现层面缺乏对数据接入、实时服务接口和业务闭环管理的系统性讨论。总体而言，针对桥梁监测数据管理服务器的软件架构设计，特别是如何通过Web服务技术实现多源异构监测数据的高效接入、统一存储和实时分发，仍是一个有待深入研究的工程问题。",
        37: "在桥梁健康监测系统架构方面，国内外学者已开展了大量研究。在国际上，欧美和日本等国家自20世纪80年代起就开始在大型桥梁上部署永久性监测系统。例如，英国的Foyle大桥、丹麦的Great Belt大桥和日本的明石海峡大桥等，均建立了较为完善的监测系统，用于长期跟踪桥梁的结构状态变化。这些系统在传感器布设、数据采集硬件的可靠性以及结构评估算法方面积累了丰富经验。然而，这些系统的软件平台多为定制开发，通用性和可迁移性不足，且其数据管理架构大多基于传统的桌面应用或早期的Web技术，在面向现代Web服务的数据接口标准化和实时推送能力方面存在一定的技术代差。在国内，以东莞东江大桥为对象的研究[13]提出了一套包含自动化数据采集与监测、人工巡检养护管理、数据存储和管理、结构预警与安全评估、用户界面及视频监控六大子系统的健康监测系统方案。该系统采用分布式异构数据库和C/S与B/S混合架构，其B/S端采用ASP.NET技术开发，数据管理层以离线归档和定期评估为主要功能定位。基于物联网技术的城市桥群监测系统研究[11]将感知层、网络层和平台层进行分层解耦，平台层负责物联网设备管理、大数据分析和监测预警管理。基于有限元模型的桥梁健康监测研究[12]以淳安县某连续梁桥为实例，通过Midas Civil建立有限元模型并据此优化传感器布设方案，构建了“三级监管、四级联动”的桥梁健康监管平台。在监测数据采集与预处理方面，相关研究[2]系统探讨了高精度传感器选型与布设优化、多源异构数据同步采集、环境噪声抑制与模态分解等核心技术。另有研究[10]从硬件与软件结合的角度研制了多参数桥梁监测仪，可同时采集桥梁的速度信号、位移信号和挠度信号。针对桥梁动应变监测数据处理的研究[18]对比分析了小波包变换和多项式拟合两种动应变提取方法，为海量连续监测数据的高效处理提供了技术路径。基于数字测量技术的研究[15]提出了图像匹配—时间基线视差法用于桥梁三维变形监测。在预警阈值设定方面，以九江长江大桥为背景的研究[3]系统研究了监测预警系统超限阈值的设定方法，提出了综合采用有限元仿真计算值、规范容许值和监测数据历史统计值等多种依据的阈值设定方案。面向桥梁远程监测与预警的研究[9]提出运用计算机技术构建能够准确识别桥梁损伤状态并进行科学预警的系统方案。在Web系统架构与实时通信技术方面，已有研究[4]深入对比了RESTful Web服务和基于RPC的Web服务在配电设备状态监测中的技术特性。相关实践[6][7]分别在地质资料共享系统和港口数字化管理平台中验证了ASP.NET Core与Vue技术组合在企业级Web应用开发中的成熟度。针对ASP.NET SignalR技术的研究[5]对实时Web功能实现中的核心机制进行了专门分析。基于ECharts的可视化实践研究[8]表明，该框架在大规模监测数据展示方面具有良好的适用性。从现有研究来看，监测系统方案设计和传感器选型方面的积累已较为扎实，但多数工作仍偏重硬件架构或具体桥例验证，对数据管理服务器的软件架构关注偏少；已有的Web系统实践多面向通用管理场景，尚未充分考虑桥梁监测数据在实时性、多源异构接入和业务协同上的特殊需求；报警管理也普遍停留在阈值触发层面，围绕报警记录持久化、确认处置以及与养护任务工作流衔接的实现仍不够完整。本课题正是在上述研究基础上提出的。",
        44: "后端技术框架的选择直接关系到系统的开发效率、代码分层方式和后续维护成本。对于桥梁振动数据管理服务器而言，后端需要处理桥梁与传感器档案信息、多类型监测数据的存储与检索、报警判断逻辑和用户权限管理等多样化业务需求。因此，技术选型不能仅关注接口开发是否方便，还需考虑是否便于组织业务对象关系、处理实时数据流和维护分层架构的清晰性。基于以上考虑，系统后端采用ASP.NET Core Web API作为基础开发框架，采用Entity Framework Core作为数据访问组件，采用SQL Server作为关系型数据库存储方案。这套技术组合在多个行业的管理系统中已得到验证：已有研究[4]在配电设备状态监测系统中验证了基于RESTful Web服务的后端架构设计；相关实践[6]在地质资料共享系统中采用ASP.NET Core Web API与Vue的组合实现了前后端分离架构；另有研究[7]在港口数字化管理平台中进一步将.NET Core微服务架构与Vue 3相结合，并通过改进EF Core查询策略和引入Redis缓存实现了性能优化。上述研究表明，该技术栈在构建企业级Web应用方面具有较高的成熟度和可扩展性。",
        47: "针对桥梁监测数据管理场景，ASP.NET Core的以下特性具有特别的意义。首先，中间件管道机制允许开发者以模块化方式组织请求处理流程，例如将JWT认证中间件、CORS跨域中间件和WebSocket中间件按照特定的顺序串联，实现清晰的可插拔式请求处理链。其次，内置的依赖注入容器支持服务生命周期管理，便于将桥梁管理服务、传感器管理服务、报警服务等业务模块按照单例、作用域或瞬态模式进行注册和管理。再次，控制器（Controller）基类与路由属性的声明式组合，使RESTful接口的URL模板与HTTP方法能够直接映射到对应的处理逻辑，符合面向资源架构的设计理念[4]。",
        55: "Vue 3是当前主流的渐进式JavaScript前端框架之一。与Vue 2相比，Vue 3引入了组合式API（Composition API），允许开发者按功能逻辑组织代码，而非按照选项式API的生命周期钩子来拆分。这一变化对于包含复杂数据交互的前端应用尤为有利。同一功能涉及的数据定义、方法声明和生命周期逻辑可以被聚合在一个功能块中，而非分散在不同的选项之间。在本系统中，Vue 3的响应式数据绑定机制被用于实现监测数据的动态展示。当SignalR推送新的传感器数据时，前端响应式状态会自动更新，并驱动关联的图表组件和数据面板同步刷新，无需手动操作DOM元素。组合式API的setup语法糖还使SignalR连接管理、数据订阅和组件卸载时的资源释放等逻辑可以集中编写，从而提高代码的可读性和可维护性。",
        57: "Element Plus是面向Vue 3的桌面端组件库，提供了表单、表格、对话框、菜单、分页和时间选择器等丰富的UI组件。在桥梁监测管理系统中，大量的管理功能，如桥梁信息录入表单、传感器参数配置表格、历史数据查询的时间范围选择器和报警记录的分页展示，都可以通过Element Plus的基础组件快速搭建。使用成熟的组件库不仅减少了重复构建交互组件的工作量，也有助于保持系统各页面之间的交互风格一致性。ECharts是开源的可视化图表库，提供折线图、柱状图、散点图、仪表盘和热力图等多种图表类型。在本系统中，ECharts被用于实现监测数据趋势曲线图、多传感器数据对比图以及设备状态仪表盘等可视化场景。基于ECharts的可视化实践研究[8]表明，该框架在大规模数据展示方面具有良好的表现。",
        59: "实时通信是桥梁监测系统区别于一般管理系统的关键特性之一。当传感器采集到新的监测数据时，系统需要能够将数据实时推送到前端监测页面，使监测人员能够即时掌握桥梁的运行状态。传统的HTTP请求-响应模式在实现此类场景时存在固有的局限性：客户端需要不断轮询服务器以获取新数据，不仅增加了网络开销，也难以保证推送的实时性。ASP.NET Core SignalR是微软提供的实时Web通信库，它抽象了WebSocket、Server-Sent Events（SSE）和长轮询等多种传输机制，为开发者提供了一致的远程过程调用编程模型。针对SignalR技术的相关研究[5]系统阐述了其核心工作机制：SignalR连接首先以HTTP请求发起，如果浏览器和服务器均支持WebSocket协议，则自动升级至WebSocket长连接；否则按优先级依次降级为SSE或长轮询。这种自动协商机制使SignalR能够在不同网络环境和浏览器版本中保持可用的实时通信能力。SignalR提供了Hub和持久连接两种抽象层API，其中Hub组件是更常用的高级抽象。通过定义继承自Hub基类的端点类，服务器端可以声明可供客户端调用的方法，同时也可以调用客户端定义的回调方法。这种双向调用模型使得服务器能够主动向客户端推送数据，而无需客户端先发起请求。在本系统中，SignalR被用于实现传感器数据到达时的实时曲线刷新、报警事件触发时的即时通知推送以及系统运行状态变化的动态更新。",
        61: "数据存储方案的选择直接决定了系统的数据读写性能和扩展能力。综合以上因素，系统拟采用SQL Server作为关系型数据库，并通过EF Core完成对象关系映射。SQL Server在事务支持、索引优化和复杂查询方面较为成熟，能够满足桥梁监测数据在结构化存储和复杂查询方面的需求。在监测数据表的设计上，系统拟采用宽表策略，通过多个通用数值字段存储不同维度的传感器参数值，以适应桥梁监测中多类型、多参数量测数据的统一存储需求。这种设计在满足基本存储需求的同时，也兼顾了查询性能，因为所有监测值被集中在同一行记录中，避免了频繁的表关联操作。",
        69: "进一步来看，本系统的业务边界可以概括为“模拟数据接入、监测展示、报警处置、运维闭环、历史分析”。论文中凡涉及监测数据来源的描述，均以模拟器驱动的业务流程为准；凡涉及管理、分析和处置的描述，均以当前项目中的控制器、服务层、前端页面和实体模型为准。",
        88: "根据当前项目的实现方式，监测数据接入链路并不是一个抽象的“采集端”接口，而是由传感器数据模拟器通过 WebSocket `/ws` 将 JSON 监测载荷发送至后端。中间件在收到消息后对数组、对象或 `data` 集合形式的载荷进行反序列化，再调用 SensorMonitoringService 按传感器编码匹配系统中的传感器档案，并将温度、湿度、风速、压力、振动、位移、应变、交通等不同类型的模拟数据转换为 SensorData 宽表结构。",
        118: "在性能方面，系统既要保证桥梁、传感器、报警和历史分析等常规接口的稳定响应，也要保证模拟器持续发送数据时实时监测页面仍能获得较低延迟的推送体验。结合项目当前实现和测试结果，常规查询接口的响应时间应控制在500毫秒以内，实时数据从后端接收到前端页面刷新的端到端延迟应控制在200毫秒以内。项目中使用分页查询、基于传感器和时间字段的索引、批量入库以及 SignalR 广播等方式支撑这一目标。",
        124: "在需求分析明确之后，需要将各项业务能力进一步落实为系统架构、模块划分、接口通信和静态结构设计。本章以当前代码结构和运行链路为依据，对桥梁振动数据管理服务器的总体架构、模块组织、核心通信关系和数据库实体关系进行说明，并结合数据库核心表的用途、结构及业务支撑关系展开分析，突出与项目实现直接相关的实体关系和模块协作方式。",
        130: "从代码组织看，系统可划分为前端展示层、接口与通信层、业务服务层和数据持久层四个层次。前端展示层对应 Vue 页面、图表组件和 API 调用模块，负责监测展示、查询交互和运维操作入口；接口与通信层对应各类 Controller、SignalR Hub 以及模拟器 WebSocket 中间件，负责承接 HTTP 请求、实时订阅和模拟数据接入；业务服务层对应桥梁、传感器、历史数据、报警、维护、统计、日志和实时监测等服务，负责封装业务规则、流程编排和阈值判断；数据持久层则由实体模型、DbContext 和 SQL Server 构成，负责对象映射、关系维护和数据落库。这样的分层使管理接口、实时推送和模拟器接入可以共享统一的领域模型与业务规则，同时又保持各层职责清晰。",
        135: "这种双通道设计使系统既能覆盖管理类业务的请求—响应模式，又能覆盖监测类业务的持续数据流模式。模拟器直接接入后端 WebSocket 中间件，前端通过 SignalR 订阅服务端广播，而非主动轮询每一条新数据。",
        160: "该表支撑了 UserController 和 UserService 中的角色分配、角色更新和角色查询功能，也使系统能够支持同一账号拥有多重业务身份。",
        209: "系统后端入口位于 Program.cs。应用启动时，项目完成控制器注册、数据库上下文注册、依赖注入服务配置、JWT 认证、跨域策略、SignalR 服务、WebSocket 服务以及 SimulatorWebSocketMiddleware 中间件挂载。与此同时，前端基于 Vue 3、Element Plus 和 ECharts 组织页面与组件，并通过 Axios 和 SignalR 客户端分别访问后端 REST 接口和实时推送端点。上述启动与装配过程决定了后续各模块能够在统一运行时环境中协同工作。",
        237: "在本系统的联调验证中，传感器数据模拟器承担的是联调与验证角色，而不是一个被单独建模为真实硬件采集系统的核心业务模块。它负责生成温度、湿度、风速、振动、位移、应变和交通等多类型模拟监测数据，并通过 WebSocket 发送到后端。后端在接收到这些数据后，依次触发数据转换、采样入库、报警判断、实时推送和历史查询验证，从而为整套系统提供可重复、可观察的数据驱动环境。",
        257: "集成测试以模拟真实用户操作场景为目标，从前端页面出发，通过操作交互界面间接调用后端API，验证前后端之间的数据传递和业务流程能否正常衔接。测试场景涵盖完整的监测、报警、处置流程：用户登录系统后进入仪表盘查看各桥梁概览，随后进入实时监测页面订阅数据流；在触发报警后查看报警列表，完成报警确认并创建养护任务；最后在历史分析页面回溯报警时段的数据，并确认系统状态恢复正常。集成测试过程中，前端页面与后端API之间的数据交互正常，业务数据在各模块之间正确流转，各页面之间的导航和数据联动行为符合预期。",
        265: "本文以桥梁振动监测数据的全生命周期管理为研究对象，设计并实现了一套基于ASP.NET Core Web API和Vue 3技术栈的桥梁振动数据管理服务器系统。全文围绕系统的需求分析、架构设计、数据库设计、核心功能实现和测试验证展开，形成了与当前项目实现一致的完整技术链路。论文首先从业务场景出发，明确了用户与权限管理、桥梁与传感器管理、监测数据管理、历史数据分析、报警管理和实时数据推送等功能需求，同时补充了性能响应、安全合规和可维护性等非功能性要求。随后，在总体架构与数据库设计部分，对前后端分离架构、模拟器驱动的数据接入方式以及核心数据表的设计依据进行了梳理，为后续实现奠定了结构基础。在详细设计与实现部分，系统完成了基于JWT的认证与授权、桥梁和传感器档案管理、模拟数据接入与宽表存储、基于SignalR的实时推送、历史数据分析与导出、报警处置闭环以及养护任务和维修记录管理等核心模块实现。测试部分进一步验证了主要功能流程、前后端联动链路以及系统响应性能，表明当前实现能够较稳定地支撑桥梁监测数据管理业务。",
        267: "尽管本文设计并实现的系统在桥梁振动数据管理方面达到了预期的功能目标，但受研究时间和工程条件等因素的限制，系统仍然存在进一步完善的空间。首先，当前系统主要依赖传感器数据模拟器完成端到端联调验证，尚未在真实桥梁监测现场进行长期部署与运行评估，因此在现场噪声、网络波动和设备故障等复杂工况下的表现还有待进一步验证。其次，现有报警判断逻辑相对简单，主要基于固定阈值进行超限判断，报警级别划分也采用较为直接的规则方式。桥梁结构健康监测的实际应用通常需要结合多参数联合分析、历史趋势变化和结构力学模型等因素进行综合判定，单阈值判断方式仍可能产生误报或漏报。再次，系统的数据分析能力目前仍以基础统计聚合为主，数据挖掘和智能分析能力相对有限。在实际工程中，桥梁监测数据的深入分析往往需要借助频域分析、模态参数识别和机器学习等方法进行结构状态评估和损伤识别。",
        269: "针对上述不足，后续研究和改进工作可沿着几个方向继续推进。其一，在条件允许时将系统对接真实桥梁监测现场的数据来源，并在保持现有后端链路总体结构不变的前提下验证真实运行环境中的稳定性与准确性。其二，在现有阈值判断的基础上，引入结合历史统计结果和结构力学模型的多参数联合分析机制，逐步优化报警算法，降低误报率和漏报率。其三，围绕历史监测数据进一步增强分析与决策支持能力，引入时频域分析、模态参数识别和异常检测等方法，提升系统在桥梁状态评估方面的应用价值。其四，继续完善日志记录、性能监控、容器化部署和运行维护等工程化能力，为系统的长期稳定运行提供更充分的支撑。",
        271: "本章对全文工作、系统不足和后续改进方向进行了归纳。整体上，系统已经达到了预期目标，后续仍可在真实数据接入和智能分析方面继续完善。",
    }

    for idx, new_text in replacements.items():
        paragraphs[idx].text = new_text

    for idx in [294, 293, 287, 238, 28]:
        delete_paragraph(paragraphs[idx])

    paragraphs = list(doc.paragraphs)
    ref_start = next(i for i, p in enumerate(paragraphs) if p.text == "参考文献")
    for i, p in enumerate(paragraphs):
        if i <= ref_start:
            p.text = renumber_citations(p.text)
        elif p.text.startswith("["):
            p.text = re.sub(
                r"^\[(\d+)\]",
                lambda m: f"[{int(m.group(1)) - 1}]" if int(m.group(1)) >= 15 else m.group(0),
                p.text,
            )

    try:
        doc.save(DOCX_PATH)
        print(f"saved:{DOCX_PATH}")
    except PermissionError:
        doc.save(FALLBACK_PATH)
        print(f"saved:{FALLBACK_PATH}")


if __name__ == "__main__":
    main()
