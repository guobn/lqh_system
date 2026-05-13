from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


OUT_DIR = Path("毕业论文") / "图件_黑白"
FONT_REG = Path(r"C:\Windows\Fonts\simsun.ttc")
FONT_BOLD = Path(r"C:\Windows\Fonts\simhei.ttf")

W = 2200
H = 1500
MARGIN = 90


def font(size: int, bold: bool = False):
    path = FONT_BOLD if bold and FONT_BOLD.exists() else FONT_REG
    return ImageFont.truetype(str(path), size=size) if path.exists() else ImageFont.load_default()


TITLE_F = font(32, True)
TEXT_F = font(24, False)
SMALL_F = font(20, False)


def blank(size=(W, H)):
    return Image.new("L", size, 255)


def text_wrap(draw: ImageDraw.ImageDraw, text: str, fnt, max_width: int):
    lines = []
    for raw in text.split("\n"):
        s = ""
        for ch in raw:
            test = s + ch
            if draw.textlength(test, font=fnt) <= max_width or not s:
                s = test
            else:
                lines.append(s)
                s = ch
        lines.append(s or "")
    return lines


def draw_multiline_center(draw, box, text, fnt, line_gap=8):
    lines = text_wrap(draw, text, fnt, box[2] - box[0] - 20)
    line_h = fnt.size + line_gap
    total_h = len(lines) * line_h - line_gap
    y = box[1] + (box[3] - box[1] - total_h) / 2
    for line in lines:
        w = draw.textlength(line, font=fnt)
        x = box[0] + (box[2] - box[0] - w) / 2
        draw.text((x, y), line, font=fnt, fill=0)
        y += line_h


def draw_box(draw, box, text, fnt=TEXT_F, rounded=True, width=3):
    if rounded:
        draw.rounded_rectangle(box, radius=18, outline=0, width=width, fill=255)
    else:
        draw.rectangle(box, outline=0, width=width, fill=255)
    draw_multiline_center(draw, box, text, fnt)


def draw_ellipse(draw, box, text, fnt=TEXT_F, width=3):
    draw.ellipse(box, outline=0, width=width, fill=255)
    draw_multiline_center(draw, box, text, fnt)


def draw_diamond(draw, box, text, fnt=TEXT_F, width=3):
    x1, y1, x2, y2 = box
    pts = [((x1 + x2) / 2, y1), (x2, (y1 + y2) / 2), ((x1 + x2) / 2, y2), (x1, (y1 + y2) / 2)]
    draw.polygon(pts, outline=0, width=width, fill=255)
    draw_multiline_center(draw, box, text, fnt)


def draw_para(draw, box, text, fnt=TEXT_F, width=3):
    x1, y1, x2, y2 = box
    skew = 26
    pts = [(x1 + skew, y1), (x2, y1), (x2 - skew, y2), (x1, y2)]
    draw.polygon(pts, outline=0, width=width, fill=255)
    draw_multiline_center(draw, box, text, fnt)


def draw_actor(draw, center, label):
    x, y = center
    draw.ellipse((x - 26, y, x + 26, y + 52), outline=0, width=3)
    draw.line((x, y + 52, x, y + 132), fill=0, width=3)
    draw.line((x - 44, y + 82, x + 44, y + 82), fill=0, width=3)
    draw.line((x, y + 132, x - 42, y + 188), fill=0, width=3)
    draw.line((x, y + 132, x + 42, y + 188), fill=0, width=3)
    draw.text((x - draw.textlength(label, font=TEXT_F) / 2, y + 198), label, font=TEXT_F, fill=0)


def arrow(draw, p1, p2, text=None, dashed=False):
    x1, y1 = p1
    x2, y2 = p2
    if dashed:
        steps = 18
        for i in range(steps):
            if i % 2 == 0:
                sx = x1 + (x2 - x1) * i / steps
                sy = y1 + (y2 - y1) * i / steps
                ex = x1 + (x2 - x1) * (i + 1) / steps
                ey = y1 + (y2 - y1) * (i + 1) / steps
                draw.line((sx, sy, ex, ey), fill=0, width=3)
    else:
        draw.line((x1, y1, x2, y2), fill=0, width=3)
    ang = math.atan2(y2 - y1, x2 - x1)
    a1 = ang + math.pi * 0.88
    a2 = ang - math.pi * 0.88
    l = 16
    draw.line((x2, y2, x2 + l * math.cos(a1), y2 + l * math.sin(a1)), fill=0, width=3)
    draw.line((x2, y2, x2 + l * math.cos(a2), y2 + l * math.sin(a2)), fill=0, width=3)
    if text:
        mx, my = (x1 + x2) / 2, (y1 + y2) / 2
        tw = draw.textlength(text, font=SMALL_F)
        draw.rectangle((mx - tw / 2 - 8, my - 18, mx + tw / 2 + 8, my + 18), fill=255)
        draw.text((mx - tw / 2, my - 13), text, font=SMALL_F, fill=0)


def save(img, name):
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    img.save(OUT_DIR / f"{name}.png", dpi=(220, 220))


def usecase_diagram(name, actors_left, actors_right, usecases, links, title):
    img = blank((2200, 1500))
    d = ImageDraw.Draw(img)
    sys_box = (430, 120, 1770, 1380)
    draw_box(d, sys_box, "", rounded=False)
    d.text((sys_box[0] + 20, sys_box[1] - 42), title, font=TITLE_F, fill=0)

    actor_pos = {}
    for idx, a in enumerate(actors_left):
        y = 180 + idx * 300
        actor_pos[a] = (170, y)
        draw_actor(d, actor_pos[a], a)
    for idx, a in enumerate(actors_right):
        y = 180 + idx * 300
        actor_pos[a] = (2020, y)
        draw_actor(d, actor_pos[a], a)

    cols = 3 if len(usecases) <= 9 else 4
    rows = math.ceil(len(usecases) / cols)
    uc_w, uc_h = 280, 110
    start_x = 520
    gap_x = (sys_box[2] - start_x - 60 - cols * uc_w) // max(cols - 1, 1)
    start_y = 220
    gap_y = 120
    uc_pos = {}
    for i, uc in enumerate(usecases):
        r, c = divmod(i, cols)
        x1 = start_x + c * (uc_w + gap_x)
        y1 = start_y + r * (uc_h + gap_y)
        box = (x1, y1, x1 + uc_w, y1 + uc_h)
        uc_pos[uc] = box
        draw_ellipse(d, box, uc)

    for actor, ucs in links.items():
        ax, ay = actor_pos[actor]
        ax = ax + 55 if ax < sys_box[0] else ax - 55
        for uc in ucs:
            box = uc_pos[uc]
            tx = box[0] if ax < sys_box[0] else box[2]
            ty = (box[1] + box[3]) // 2
            arrow(d, (ax, ay + 95), (tx, ty), dashed=False)
    save(img, name)


def flow_diagram(name, nodes, title):
    img = blank((2200, max(1700, 150 + len(nodes) * 130)))
    d = ImageDraw.Draw(img)
    d.text((100, 40), title, font=TITLE_F, fill=0)
    x = 1100
    y = 120
    centers = []
    for node in nodes:
        kind, text = node
        box = (760, y, 1440, y + 84)
        if kind == "start":
            draw_box(d, box, text)
        elif kind == "process":
            draw_box(d, box, text, rounded=False)
        elif kind == "judge":
            box = (820, y - 10, 1380, y + 110)
            draw_diamond(d, box, text, SMALL_F)
        elif kind == "io":
            draw_para(d, box, text)
        centers.append(((box[0] + box[2]) // 2, (box[1] + box[3]) // 2, kind, box))
        y += 130
    for i in range(len(centers) - 1):
        c1 = centers[i]
        c2 = centers[i + 1]
        arrow(d, (c1[0], c1[3][3]), (c2[0], c2[3][1]))
    save(img, name)


def architecture_diagram(name, layers, sides, title):
    img = blank((2200, 1600))
    d = ImageDraw.Draw(img)
    d.text((100, 40), title, font=TITLE_F, fill=0)
    top = 170
    boxes = []
    for i, text in enumerate(layers):
        box = (420, top + i * 270, 1780, top + i * 270 + 180)
        draw_box(d, box, text, rounded=False)
        boxes.append(box)
    for text, box in sides:
        draw_box(d, box, text)
    arrow(d, (sides[0][1][2], (sides[0][1][1] + sides[0][1][3]) // 2), (boxes[2][0], (boxes[2][1] + boxes[2][3]) // 2), "实时接入")
    arrow(d, (boxes[0][2], (boxes[0][1] + boxes[0][3]) // 2), (sides[1][1][0], (sides[1][1][1] + sides[1][1][3]) // 2), "页面访问")
    for i in range(len(boxes) - 1):
        arrow(d, ((boxes[i][0] + boxes[i][2]) // 2, boxes[i][3]), ((boxes[i + 1][0] + boxes[i + 1][2]) // 2, boxes[i + 1][1]))
    save(img, name)


def block_diagram(name, title, columns):
    img = blank((2200, 1800))
    d = ImageDraw.Draw(img)
    d.text((100, 40), title, font=TITLE_F, fill=0)
    top = 130
    layer_h = 340
    for i, (layer_title, items) in enumerate(columns):
        box = (160, top + i * 400, 2040, top + i * 400 + layer_h)
        draw_box(d, box, "", rounded=False)
        d.text((box[0] + 20, box[1] - 34), layer_title, font=TITLE_F, fill=0)
        inner_y = box[1] + 30
        item_h = 76
        for item in items:
            item_box = (240, inner_y, 1960, inner_y + item_h)
            draw_box(d, item_box, item, SMALL_F)
            inner_y += item_h + 14
        if i < len(columns) - 1:
            arrow(d, ((box[0] + box[2]) // 2, box[3]), ((box[0] + box[2]) // 2, top + (i + 1) * 400))
    save(img, name)


def grid_boxes(name, title, groups):
    img = blank((2400, 1800))
    d = ImageDraw.Draw(img)
    d.text((100, 40), title, font=TITLE_F, fill=0)
    y = 140
    box_map = {}
    for gtitle, items in groups:
        outer = (120, y, 2280, y + 360)
        draw_box(d, outer, "", rounded=False)
        d.text((outer[0] + 18, outer[1] - 34), gtitle, font=TITLE_F, fill=0)
        cols = 2
        item_w = 980
        item_h = 120
        gap_x = 80
        gap_y = 28
        for i, (key, text) in enumerate(items):
            r, c = divmod(i, cols)
            x1 = 180 + c * (item_w + gap_x)
            y1 = y + 40 + r * (item_h + gap_y)
            box = (x1, y1, x1 + item_w, y1 + item_h)
            draw_box(d, box, text, SMALL_F, rounded=False)
            box_map[key] = box
        y += 420
    save(img, name)


def er_diagram():
    groups = [
        ("权限实体", [("user", "用户\n用户编号 主键 登录名 密码摘要 姓名"), ("role", "角色\n角色编号 主键 角色名称 说明"), ("perm", "权限\n权限编号 主键 权限名称 说明"), ("userrole", "用户角色关联\n编号 主键 用户编号 外键 角色编号 外键"), ("roleperm", "角色权限关联\n编号 主键 角色编号 外键 权限编号 外键")]),
        ("监测实体", [("bridge", "桥梁\n桥梁编号 主键 桥梁名称 位置 桥型 阈值参数"), ("stype", "传感器类型\n类型编号 主键 类型名称 单位 说明"), ("sensor", "传感器\n传感器编号 主键 传感器编码 类型编号 外键 桥梁编号 外键"), ("data", "监测数据\n数据编号 主键 传感器编号 外键 记录时间 数值字段 状态")]),
        ("业务实体", [("atype", "分析类型\n类型编号 主键 类型名称 间隔天数"), ("analysis", "桥梁分析数据\n分析编号 主键 桥梁编号 外键 分析类型编号 外键"), ("alarm", "报警记录\n报警编号 主键 桥梁编号 外键 传感器编号 外键"), ("task", "养护任务\n任务编号 主键 桥梁编号 外键 标题 状态"), ("record", "维修记录\n记录编号 主键 桥梁编号 外键 任务编号 外键"), ("log", "系统日志\n日志编号 主键 用户编号 外键 操作时间 操作类型")]),
    ]
    grid_boxes("fig4_5", "系统核心实体关系图", groups)


def class_diagram():
    groups = [
        ("控制层", [("c1", "传感器数据控制器\n获取全部 按编号查询 按桥梁查询"), ("c2", "历史数据控制器\n分页查询 聚合分析 统计分析 对比分析 导出"), ("c3", "报警控制器\n查询列表 查看详情 确认 批量确认 解决 删除")]),
        ("服务层", [("s1", "传感器监测服务\n上下文 报警服务 实时推送 日志\n批量处理 匹配传感器 转换监测数据 采样判断"), ("s2", "实时数据服务\n消息上下文\n广播监测数据 广播报警信息"), ("s3", "报警服务\n上下文 实时推送服务\n阈值判断 生成报警 查询 确认 解决"), ("s4", "历史数据服务\n上下文\n分页 聚合 统计 对比 导出"), ("s5", "桥梁服务\n上下文\n查询 新增 修改 删除"), ("s6", "传感器服务\n上下文\n查询 按桥梁查询 新增 修改 删除")]),
        ("实体层", [("e1", "桥梁\n编号 名称 位置 桥型 阈值"), ("e2", "传感器\n编号 编码 类型编号 桥梁编号 位置 状态"), ("e3", "监测数据\n编号 传感器编号 记录时间 数值字段 状态"), ("e4", "报警记录\n编号 桥梁编号 传感器编号 报警时间 报警等级")]),
    ]
    grid_boxes("fig4_6", "系统核心类图", groups)


def sequence_diagram(name, title, participants, messages):
    img = blank((2400, 1700))
    d = ImageDraw.Draw(img)
    d.text((100, 40), title, font=TITLE_F, fill=0)
    top = 120
    spacing = 350
    xs = [170 + i * spacing for i in range(len(participants))]
    for x, part in zip(xs, participants):
        box = (x - 90, top, x + 90, top + 60)
        draw_box(d, box, part, SMALL_F, rounded=False)
        for y in range(top + 60, 1600, 20):
            d.line((x, y, x, min(y + 10, 1600)), fill=0, width=2)
    y = 230
    for frm, to, label, dashed in messages:
        arrow(d, (xs[frm], y), (xs[to], y), label, dashed=dashed)
        ax = xs[to if not dashed else frm]
        d.rectangle((ax - 8, y - 12, ax + 8, y + 35), outline=0, width=2)
        y += 82
    save(img, name)


def main():
    usecase_diagram(
        "fig3_1",
        ["系统管理员", "监测工程师", "维护工程师"],
        ["普通操作员", "传感器数据模拟器", "实时监测客户端"],
        ["用户认证与权限管理", "桥梁信息管理", "传感器与类型管理", "监测数据接入与存储", "实时监测与订阅推送", "历史数据分析与导出", "报警管理与处置", "维护任务管理", "维修记录管理", "个人工作台查看", "联动统计分析", "系统日志查看"],
        {
            "系统管理员": ["用户认证与权限管理", "桥梁信息管理", "传感器与类型管理", "系统日志查看"],
            "监测工程师": ["实时监测与订阅推送", "历史数据分析与导出", "报警管理与处置", "联动统计分析"],
            "维护工程师": ["维护任务管理", "维修记录管理", "报警管理与处置"],
            "普通操作员": ["个人工作台查看"],
            "传感器数据模拟器": ["监测数据接入与存储"],
            "实时监测客户端": ["实时监测与订阅推送"],
        },
        "桥梁振动数据管理平台",
    )
    usecase_diagram("fig3_2", ["系统管理员"], ["普通用户"], ["用户注册", "用户登录", "刷新令牌", "退出登录", "用户信息修改", "角色分配", "密码修改", "用户列表查询", "用户创建", "用户删除"], {"普通用户": ["用户注册", "用户登录", "刷新令牌", "退出登录", "用户信息修改", "密码修改"], "系统管理员": ["用户列表查询", "用户创建", "用户删除", "角色分配"]}, "用户与权限管理")
    usecase_diagram("fig3_3", ["系统管理员"], ["监测工程师"], ["桥梁新增", "桥梁编辑", "桥梁删除", "桥梁列表查询", "桥梁详情查看", "按桥梁查询传感器", "桥梁统计", "桥梁概览查看", "桥梁搜索"], {"系统管理员": ["桥梁新增", "桥梁编辑", "桥梁删除", "桥梁列表查询", "桥梁详情查看", "按桥梁查询传感器", "桥梁统计", "桥梁概览查看", "桥梁搜索"], "监测工程师": ["桥梁列表查询", "桥梁详情查看", "按桥梁查询传感器", "桥梁统计", "桥梁概览查看", "桥梁搜索"]}, "桥梁信息管理")
    usecase_diagram("fig3_4", ["系统管理员"], ["监测工程师"], ["传感器类型新增", "传感器类型查询", "传感器新增", "传感器编辑", "传感器删除", "传感器状态更新", "传感器树查询", "按桥梁查询传感器", "设备统计"], {"系统管理员": ["传感器类型新增", "传感器类型查询", "传感器新增", "传感器编辑", "传感器删除", "传感器状态更新"], "监测工程师": ["传感器树查询", "按桥梁查询传感器", "设备统计"]}, "传感器与类型管理")
    usecase_diagram("fig3_5", ["传感器数据模拟器"], [], ["连接建立", "监测数据发送", "数据格式解析", "传感器编码匹配", "数据类型转换", "宽表数据映射", "采样窗口控制", "监测日志写入", "数据持久化存储"], {"传感器数据模拟器": ["连接建立", "监测数据发送"]}, "监测数据接入与存储")
    usecase_diagram("fig3_6", ["实时监测客户端"], ["监测工程师"], ["建立实时连接", "加入桥梁分组", "离开桥梁分组", "接收实时监测数据", "接收报警推送", "页面数据刷新", "图表动态更新"], {"实时监测客户端": ["建立实时连接", "加入桥梁分组", "离开桥梁分组", "接收实时监测数据", "接收报警推送"], "监测工程师": ["页面数据刷新", "图表动态更新"]}, "实时监测与订阅推送")
    usecase_diagram("fig3_7", ["监测工程师"], [], ["按条件分页查询", "按传感器聚合分析", "统计数据计算", "多传感器对比分析", "导出表格文件", "导出电子表格", "趋势图展示", "对比图展示"], {"监测工程师": ["按条件分页查询", "按传感器聚合分析", "统计数据计算", "多传感器对比分析", "导出表格文件", "导出电子表格", "趋势图展示", "对比图展示"]}, "历史数据分析与导出")
    usecase_diagram("fig3_8", ["监测工程师"], ["维护工程师"], ["报警列表查询", "报警详情查看", "报警确认", "批量确认", "报警解决", "报警删除", "手工创建报警", "最新报警查看", "报警统计", "从报警创建养护任务"], {"监测工程师": ["报警列表查询", "报警详情查看", "报警确认", "批量确认", "报警解决", "报警删除", "手工创建报警", "最新报警查看", "报警统计"], "维护工程师": ["报警列表查询", "报警详情查看", "报警确认", "从报警创建养护任务"]}, "报警管理与处置")
    usecase_diagram("fig3_9", ["维护工程师"], [], ["养护任务新增", "养护任务编辑", "养护任务删除", "任务状态修改", "任务列表查询", "任务详情查看", "从报警创建任务", "维修记录新增", "维修记录编辑", "维修记录删除", "维修记录查询"], {"维护工程师": ["养护任务新增", "养护任务编辑", "养护任务删除", "任务状态修改", "任务列表查询", "任务详情查看", "从报警创建任务", "维修记录新增", "维修记录编辑", "维修记录删除", "维修记录查询"]}, "维护任务与维修记录")
    usecase_diagram("fig3_10", ["系统管理员", "监测工程师"], ["维护工程师", "普通操作员"], ["个人资料查看", "我的任务查看", "我的记录查看", "报警任务联动统计", "桥梁分析类型查询", "桥梁分析记录管理", "系统日志查看", "系统日志详情查看"], {"系统管理员": ["个人资料查看", "系统日志查看", "系统日志详情查看"], "监测工程师": ["个人资料查看", "报警任务联动统计", "桥梁分析类型查询", "桥梁分析记录管理"], "维护工程师": ["个人资料查看", "我的任务查看", "我的记录查看"], "普通操作员": ["个人资料查看", "我的任务查看"]}, "工作台与系统支撑")

    flow_diagram("fig3_11", [("start", "开始"), ("io", "模拟器启动并建立实时连接"), ("process", "生成温度 湿度 风速 振动 位移 应变 交通等模拟数据"), ("process", "序列化并发送监测数据"), ("process", "中间件接收并反序列化"), ("judge", "数据格式是否有效"), ("process", "批量处理并匹配传感器编码"), ("judge", "传感器是否存在"), ("process", "映射为宽表监测数据"), ("process", "调用报警服务进行阈值判断"), ("judge", "是否超限"), ("process", "超限则生成报警记录并直接入库"), ("judge", "未超限时是否到达采样窗口"), ("process", "写入监测数据表或缓存保留"), ("process", "构造实时数据对象并广播"), ("process", "推送到前端并写入监测日志"), ("start", "结束")], "传感器数据模拟器驱动的数据接入流程图")
    flow_diagram("fig3_12", [("start", "开始"), ("process", "监测数据入库"), ("process", "执行阈值对比"), ("judge", "是否超限"), ("process", "自动生成报警记录"), ("process", "前端报警列表更新"), ("process", "监测工程师查看并确认报警"), ("judge", "是否需要养护"), ("process", "创建养护任务"), ("process", "维护工程师接单并执行"), ("process", "填写维修记录"), ("process", "任务状态更新为已完成"), ("process", "报警解决并关闭记录"), ("start", "结束")], "报警处置业务流程图")
    flow_diagram("fig4_3", [("start", "开始"), ("io", "模拟器客户端发送实时数据"), ("process", "进入实时接入端点"), ("process", "中间件接收文本消息"), ("process", "反序列化并判断载荷结构"), ("process", "提取数据集合并逐条遍历"), ("process", "按传感器编码查询传感器表"), ("judge", "匹配是否成功"), ("process", "根据传感器类型映射宽表字段"), ("process", "构建监测数据实体"), ("process", "执行报警判断并生成记录"), ("process", "写入监测数据并广播"), ("process", "按桥梁分组推送到前端回调"), ("start", "结束")], "模拟监测数据接入与处理流程图")
    flow_diagram("fig4_4", [("start", "开始"), ("io", "前端页面提交桥梁 传感器 时间范围 和查询类型"), ("process", "控制器接收请求"), ("judge", "判断查询类型"), ("process", "分页查询并返回分页结果"), ("process", "聚合分析并返回统计序列"), ("process", "统计分析并计算最大 最小 平均值"), ("process", "多传感器联查并返回对比数据"), ("judge", "判断导出格式"), ("process", "生成表格文件或电子表格文件"), ("process", "前端下载并渲染图表"), ("start", "结束")], "历史数据分析与导出流程图")

    architecture_diagram("fig4_1", ["前端管理平台\n仪表盘 实时监测 历史分析 报警管理 桥梁概览\n养护任务 维修记录 我的工作台 联动统计 系统日志 系统设置", "通信层\n管理接口通信  实时推送通信", "后端系统\n控制器层 服务层 数据访问层", "数据库层\n用户权限表 桥梁传感器表 监测数据表 报警维护表 系统支撑表"], [("传感器数据模拟器", (60, 590, 320, 760)), ("浏览器客户端", (1880, 210, 2140, 380))], "系统总体架构图")
    block_diagram("fig4_2", "系统分层模块图", [("前端展示层", ["页面模块 仪表盘 实时监测 历史分析 报警管理 联动统计 桥梁概览 工作台 养护任务 维修记录 系统日志 设置", "接口模块 管理接口客户端 实时客户端", "可视化组件 图表组件 页面组件"]), ("接口与通信层", ["控制器 认证 用户 桥梁 传感器 监测数据 历史数据 报警 养护任务 维修记录 桥梁分析 统计 日志", "实时通信 实时消息中心 中间件接入"]), ("业务服务层", ["用户服务 桥梁服务 传感器服务 监测处理服务 实时推送服务 历史分析服务 报警服务 养护任务服务 维修记录服务 桥梁分析服务 统计服务 日志服务", "工具服务 令牌服务 密码处理"]), ("数据持久层", ["实体模型 用户 角色 权限 桥梁 传感器 监测数据 分析数据 报警记录 养护任务 维修记录 系统日志", "数据访问 上下文 对象关系映射", "数据库 平台数据库"])])
    er_diagram()
    class_diagram()

    sequence_diagram("fig5_1", "登录认证时序图", ["前端页面", "登录控制器", "用户服务", "令牌服务", "数据库"], [(0, 1, "提交登录请求", False), (1, 2, "校验用户身份", False), (2, 4, "查询用户信息", False), (4, 2, "返回用户实体", True), (2, 2, "校验密码摘要", False), (2, 1, "返回校验结果", True), (1, 3, "生成访问令牌", False), (3, 3, "构造声明与过期时间", False), (3, 1, "返回令牌字符串", True), (1, 0, "返回登录成功结果", True), (0, 0, "本地保存令牌", False), (0, 1, "后续请求携带令牌", False), (1, 1, "中间件验证令牌", False), (1, 0, "允许访问受保护接口", True)])
    sequence_diagram("fig5_2", "模拟器发送数据时序图", ["数据模拟器", "接入中间件", "监测处理服务", "数据库", "报警服务", "实时推送服务", "消息中心", "前端页面"], [(0, 1, "建立实时连接", False), (0, 1, "发送监测数据", False), (1, 1, "反序列化监测载荷", False), (1, 2, "提交批量处理请求", False), (2, 3, "按编码查询传感器", False), (3, 2, "返回传感器集合", True), (2, 2, "映射宽表字段", False), (2, 2, "构造监测数据实体", False), (2, 4, "执行报警判断", False), (4, 3, "查询桥梁阈值", False), (3, 4, "返回阈值参数", True), (4, 4, "比较实测值与阈值", False), (4, 3, "写入报警记录", False), (3, 4, "返回报警结果", True), (4, 2, "返回报警列表", True), (2, 2, "采样窗口判断", False), (2, 3, "批量写入监测数据", False), (2, 5, "广播实时数据", False), (5, 6, "按桥梁分组推送", False), (6, 7, "推送实时监测数据", False), (7, 7, "刷新表格 图表 卡片", False), (2, 3, "写入监测日志", False)])
    sequence_diagram("fig5_3", "报警转养护任务时序图", ["前端页面", "报警控制器", "报警服务", "养护任务控制器", "养护任务服务", "数据库"], [(0, 1, "提交报警确认请求", False), (1, 2, "执行确认操作", False), (2, 5, "更新报警确认信息", False), (5, 2, "返回更新成功", True), (2, 1, "返回报警记录", True), (1, 0, "返回确认结果", True), (0, 3, "提交由报警创建任务请求", False), (3, 4, "执行创建任务", False), (4, 5, "查询报警关联信息", False), (5, 4, "返回报警记录", True), (4, 4, "构造养护任务实体", False), (4, 5, "写入养护任务", False), (5, 4, "返回任务编号", True), (4, 3, "返回新任务", True), (3, 0, "返回创建成功结果", True), (0, 0, "跳转并显示任务信息", False)])


if __name__ == "__main__":
    main()
