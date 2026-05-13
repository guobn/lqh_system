from __future__ import annotations

import subprocess
import textwrap
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


OUT_DIR = Path("毕业论文") / "图件_黑白"
FONT_NAMES = ["SimSun", "Microsoft YaHei", "SimHei"]
FONT_PATHS = [
    Path(r"C:\Windows\Fonts\simsun.ttc"),
    Path(r"C:\Windows\Fonts\msyh.ttc"),
    Path(r"C:\Windows\Fonts\simhei.ttf"),
]


def wrap(text: str) -> str:
    return textwrap.dedent(text).strip() + "\n"


def dot_render(name: str, source: str) -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    dot_path = OUT_DIR / f"{name}.dot"
    png_path = OUT_DIR / f"{name}.png"
    dot_path.write_text(source, encoding="utf-8")
    subprocess.run(["dot", "-Tpng", str(dot_path), "-Gdpi=220", "-o", str(png_path)], check=True)


def actor_node(name: str) -> str:
    return f'"{name}" [shape=plaintext, fontname="{FONT_NAMES[0]}", fontsize=14];'


def uc_node(key: str, label: str) -> str:
    return f'{key} [shape=ellipse, label="{label}", fontname="{FONT_NAMES[0]}", fontsize=14, color=black];'


def make_usecase(name: str, system_label: str, actors_left: list[str], actors_right: list[str], usecases: list[tuple[str, str]], edges: list[tuple[str, str]], ranks: list[list[str]]) -> None:
    actor_defs = "\n".join(actor_node(a) for a in actors_left + actors_right)
    uc_defs = "\n".join(uc_node(k, v) for k, v in usecases)
    edge_defs = "\n".join(f'"{a}" -> {u} [dir=none, color=black];' for a, u in edges)
    rank_defs = "\n".join("{rank=same; " + "; ".join(r) + ";}" for r in ranks)
    left_rank = "{rank=min; " + "; ".join(f'"{a}"' for a in actors_left) + ";}" if actors_left else ""
    right_rank = "{rank=max; " + "; ".join(f'"{a}"' for a in actors_right) + ";}" if actors_right else ""
    source = wrap(
        f"""
        digraph G {{
          graph [rankdir=LR, bgcolor=white, splines=ortho, nodesep=0.45, ranksep=0.8, pad=0.25];
          node [fontname="{FONT_NAMES[0]}", fontsize=14, style=solid, color=black, fillcolor=white];
          edge [color=black, arrowsize=0.8];
          {actor_defs}
          subgraph cluster_system {{
            label="{system_label}";
            color=black;
            style=solid;
            penwidth=1.2;
            {uc_defs}
            {rank_defs}
          }}
          {left_rank}
          {right_rank}
          {edge_defs}
        }}
        """
    )
    dot_render(name, source)


def make_flowchart(name: str, body: str) -> None:
    source = wrap(
        f"""
        digraph G {{
          graph [rankdir=TB, bgcolor=white, nodesep=0.35, ranksep=0.45, pad=0.25];
          node [fontname="{FONT_NAMES[0]}", fontsize=13, color=black, style=solid, fillcolor=white];
          edge [fontname="{FONT_NAMES[0]}", fontsize=12, color=black, arrowsize=0.8];
          {body}
        }}
        """
    )
    dot_render(name, source)


def make_architecture(name: str, body: str) -> None:
    source = wrap(
        f"""
        digraph G {{
          graph [rankdir=TB, bgcolor=white, nodesep=0.4, ranksep=0.55, pad=0.25, splines=ortho];
          node [shape=box, fontname="{FONT_NAMES[0]}", fontsize=13, color=black, style=solid, fillcolor=white];
          edge [fontname="{FONT_NAMES[0]}", fontsize=12, color=black, arrowsize=0.8];
          {body}
        }}
        """
    )
    dot_render(name, source)


def make_er(name: str) -> None:
    source = wrap(
        f"""
        digraph G {{
          graph [rankdir=LR, bgcolor=white, splines=ortho, nodesep=0.45, ranksep=0.75, pad=0.25];
          node [shape=record, fontname="{FONT_NAMES[0]}", fontsize=12, color=black, style=solid, fillcolor=white];
          edge [fontname="{FONT_NAMES[0]}", fontsize=11, color=black, arrowsize=0.7];

          user [label="{{用户|用户编号 主键\\l登录名\\l密码摘要\\l姓名\\l联系方式\\l}}"];
          role [label="{{角色|角色编号 主键\\l角色名称\\l说明\\l}}"];
          perm [label="{{权限|权限编号 主键\\l权限名称\\l说明\\l}}"];
          userrole [label="{{用户角色|编号 主键\\l用户编号 外键\\l角色编号 外键\\l}}"];
          roleperm [label="{{角色权限|编号 主键\\l角色编号 外键\\l权限编号 外键\\l}}"];

          bridge [label="{{桥梁|桥梁编号 主键\\l桥梁名称\\l位置\\l桥型\\l位移阈值\\l应变阈值\\l温湿度阈值\\l风速交通阈值\\l}}"];
          sensortype [label="{{传感器类型|类型编号 主键\\l类型名称\\l单位\\l说明\\l}}"];
          sensor [label="{{传感器|传感器编号 主键\\l传感器编码\\l类型编号 外键\\l桥梁编号 外键\\l安装位置\\l状态\\l采样频率\\l}}"];
          sensordata [label="{{监测数据|数据编号 主键\\l传感器编号 外键\\l记录时间\\l数值一至数值六\\l整型值\\l状态\\l}}"];

          analysistype [label="{{分析类型|类型编号 主键\\l类型名称\\l间隔天数\\l}}"];
          analysis [label="{{桥梁分析数据|分析编号 主键\\l桥梁编号 外键\\l分析类型编号 外键\\l分析时间\\l健康指数\\l各项评分\\l}}"];

          alarm [label="{{报警记录|报警编号 主键\\l桥梁编号 外键\\l传感器编号 外键\\l报警时间\\l报警等级\\l实测值\\l阈值\\l确认状态\\l解决状态\\l}}"];
          task [label="{{养护任务|任务编号 主键\\l桥梁编号 外键\\l标题\\l优先级\\l状态\\l指派人\\l完成时间\\l}}"];
          record [label="{{维修记录|记录编号 主键\\l桥梁编号 外键\\l任务编号 外键\\l维修日期\\l维修类型\\l执行人\\l费用\\l}}"];
          log [label="{{系统日志|日志编号 主键\\l用户编号 外键\\l操作时间\\l操作类型\\l详细信息\\l地址\\l}}"];

          user -> userrole [label="一对多"];
          role -> userrole [label="一对多"];
          role -> roleperm [label="一对多"];
          perm -> roleperm [label="一对多"];

          bridge -> sensor [label="一对多"];
          sensortype -> sensor [label="一对多"];
          sensor -> sensordata [label="一对多"];

          bridge -> alarm [label="一对多"];
          sensor -> alarm [label="一对多"];
          bridge -> task [label="一对多"];
          task -> record [label="一对多"];
          bridge -> record [label="一对多"];
          bridge -> analysis [label="一对多"];
          analysistype -> analysis [label="一对多"];
          user -> log [label="一对多"];
        }}
        """
    )
    dot_render(name, source)


def make_class(name: str) -> None:
    source = wrap(
        f"""
        digraph G {{
          graph [rankdir=TB, bgcolor=white, splines=ortho, nodesep=0.4, ranksep=0.6, pad=0.25];
          node [shape=record, fontname="{FONT_NAMES[0]}", fontsize=12, color=black, style=solid, fillcolor=white];
          edge [fontname="{FONT_NAMES[0]}", fontsize=11, color=black, arrowsize=0.8];

          subgraph cluster_controller {{
            label="控制层";
            color=black;
            c1 [label="{{传感器数据控制器| |获取全部\\l按编号查询\\l按桥梁查询\\l}}"];
            c2 [label="{{历史数据控制器| |分页查询\\l聚合分析\\l统计分析\\l对比分析\\l导出数据\\l}}"];
            c3 [label="{{报警控制器| |查询列表\\l查看详情\\l确认报警\\l批量确认\\l解决报警\\l删除报警\\l}}"];
          }}

          subgraph cluster_service {{
            label="服务层";
            color=black;
            s1 [label="{{传感器监测服务|上下文\\l报警服务\\l实时推送服务\\l日志对象\\l|批量处理\\l匹配传感器\\l转换监测数据\\l采样判断\\l}}"];
            s2 [label="{{实时数据服务|消息上下文\\l|广播监测数据\\l广播报警信息\\l}}"];
            s3 [label="{{报警服务|上下文\\l实时推送服务\\l|阈值判断与生成报警\\l查询报警\\l确认报警\\l解决报警\\l}}"];
            s4 [label="{{历史数据服务|上下文\\l|分页查询\\l聚合分析\\l统计分析\\l对比分析\\l导出数据\\l}}"];
            s5 [label="{{桥梁服务|上下文\\l|查询桥梁\\l新增桥梁\\l修改桥梁\\l删除桥梁\\l}}"];
            s6 [label="{{传感器服务|上下文\\l|查询传感器\\l按桥梁查询\\l新增传感器\\l修改传感器\\l删除传感器\\l}}"];
          }}

          subgraph cluster_entity {{
            label="实体层";
            color=black;
            e1 [label="{{桥梁|桥梁编号\\l桥梁名称\\l位置\\l桥型\\l位移阈值\\l应变阈值\\l加速度阈值\\l温湿度阈值\\l风速交通阈值\\l|}}"];
            e2 [label="{{传感器|传感器编号\\l传感器编码\\l类型编号\\l桥梁编号\\l位置\\l状态\\l量程\\l采样频率\\l|}}"];
            e3 [label="{{监测数据|数据编号\\l传感器编号\\l记录时间\\l数值字段\\l状态\\l|}}"];
            e4 [label="{{报警记录|报警编号\\l桥梁编号\\l传感器编号\\l报警时间\\l报警等级\\l消息\\l实测值\\l阈值\\l确认状态\\l解决状态\\l|}}"];
          }}

          c1 -> s1 [label="调用"];
          c2 -> s4 [label="调用"];
          c3 -> s3 [label="调用"];
          s1 -> s3 [label="调用"];
          s1 -> s2 [label="调用"];
          s1 -> e1 [style=dashed, label="依赖"];
          s1 -> e2 [style=dashed, label="依赖"];
          s1 -> e3 [style=dashed, label="依赖"];
          s3 -> e1 [style=dashed, label="依赖"];
          s3 -> e4 [style=dashed, label="依赖"];
          s4 -> e2 [style=dashed, label="依赖"];
          s4 -> e3 [style=dashed, label="依赖"];
          s5 -> e1 [style=dashed, label="依赖"];
          s6 -> e2 [style=dashed, label="依赖"];
        }}
        """
    )
    dot_render(name, source)


def get_font(size: int) -> ImageFont.FreeTypeFont:
    for path in FONT_PATHS:
        if path.exists():
            return ImageFont.truetype(str(path), size=size)
    return ImageFont.load_default()


def draw_arrow(draw: ImageDraw.ImageDraw, start: tuple[int, int], end: tuple[int, int], dashed: bool = False) -> None:
    if dashed:
        x1, y1 = start
        x2, y2 = end
        step = 10
        if x1 == x2:
            for y in range(y1, y2, step * 2):
                draw.line((x1, y, x2, min(y + step, y2)), fill="black", width=2)
        else:
            for x in range(x1, x2, step * 2 if x2 >= x1 else -step * 2):
                nx = x + (step if x2 >= x1 else -step)
                draw.line((x, y1, nx, y2), fill="black", width=2)
    else:
        draw.line((start, end), fill="black", width=2)
    x1, y1 = start
    x2, y2 = end
    if x2 >= x1:
        draw.polygon([(x2, y2), (x2 - 10, y2 - 4), (x2 - 10, y2 + 4)], fill="black")
    else:
        draw.polygon([(x2, y2), (x2 + 10, y2 - 4), (x2 + 10, y2 + 4)], fill="black")


def draw_centered_text(draw: ImageDraw.ImageDraw, box: tuple[int, int, int, int], text: str, font: ImageFont.ImageFont) -> None:
    lines = text.split("\n")
    line_h = font.size + 4
    total_h = len(lines) * line_h
    y = box[1] + (box[3] - box[1] - total_h) / 2
    for line in lines:
        w = draw.textlength(line, font=font)
        x = box[0] + (box[2] - box[0] - w) / 2
        draw.text((x, y), line, fill="black", font=font)
        y += line_h


def make_sequence(name: str, participants: list[str], messages: list[tuple[int, int, str, bool]]) -> None:
    width = max(2200, 320 * len(participants))
    top = 120
    left = 120
    spacing = (width - left * 2) // (len(participants) - 1)
    row_h = 78
    height = top + 110 + row_h * len(messages) + 120
    img = Image.new("RGB", (width, height), "white")
    draw = ImageDraw.Draw(img)
    header_font = get_font(26)
    body_font = get_font(22)
    box_w = 200
    lifeline_bottom = height - 60
    xs: list[int] = []

    for idx, part in enumerate(participants):
        x = left + idx * spacing
        xs.append(x)
        box = (x - box_w // 2, top, x + box_w // 2, top + 54)
        draw.rectangle(box, outline="black", width=2)
        draw_centered_text(draw, box, part, header_font)
        for y in range(top + 54, lifeline_bottom, 16):
            draw.line((x, y, x, min(y + 8, lifeline_bottom)), fill="black", width=2)

    y = top + 100
    for frm, to, label, dashed in messages:
        start = (xs[frm], y)
        end = (xs[to], y)
        draw_arrow(draw, start, end, dashed=dashed)
        mid_x = (start[0] + end[0]) / 2
        tw = draw.textlength(label, font=body_font)
        draw.rectangle((mid_x - tw / 2 - 8, y - 28, mid_x + tw / 2 + 8, y - 2), fill="white")
        draw.text((mid_x - tw / 2, y - 28), label, fill="black", font=body_font)
        act_x = xs[to if not dashed else frm]
        draw.rectangle((act_x - 6, y - 10, act_x + 6, y + 26), outline="black", width=2)
        y += row_h

    OUT_DIR.mkdir(parents=True, exist_ok=True)
    img.save(OUT_DIR / f"{name}.png")


def main() -> None:
    make_usecase(
        "fig3_1",
        "桥梁振动数据管理服务器系统",
        ["系统管理员", "监测工程师", "维护工程师"],
        ["普通操作员", "传感器数据模拟器", "实时监测客户端"],
        [
            ("uc1", "用户认证与权限管理"),
            ("uc2", "桥梁信息管理"),
            ("uc3", "传感器与类型管理"),
            ("uc4", "监测数据接入与存储"),
            ("uc5", "实时监测与订阅推送"),
            ("uc6", "历史数据分析与导出"),
            ("uc7", "报警管理与处置"),
            ("uc8", "维护任务管理"),
            ("uc9", "维修记录管理"),
            ("uc10", "个人工作台查看"),
            ("uc11", "联动统计分析"),
            ("uc12", "系统日志查看"),
        ],
        [
            ("系统管理员", "uc1"), ("系统管理员", "uc2"), ("系统管理员", "uc3"), ("系统管理员", "uc12"),
            ("监测工程师", "uc5"), ("监测工程师", "uc6"), ("监测工程师", "uc7"), ("监测工程师", "uc11"),
            ("维护工程师", "uc8"), ("维护工程师", "uc9"), ("维护工程师", "uc7"),
            ("普通操作员", "uc10"),
            ("传感器数据模拟器", "uc4"),
            ("实时监测客户端", "uc5"),
        ],
        [["uc1", "uc2", "uc3"], ["uc4", "uc5", "uc6"], ["uc7", "uc8", "uc9"], ["uc10", "uc11", "uc12"]],
    )

    make_usecase(
        "fig3_2",
        "用户与权限管理子系统",
        ["系统管理员"],
        ["普通用户"],
        [("uc1", "用户注册"), ("uc2", "用户登录"), ("uc3", "刷新令牌"), ("uc4", "退出登录"), ("uc5", "用户信息修改"), ("uc6", "角色分配"), ("uc7", "密码修改"), ("uc8", "用户列表查询"), ("uc9", "用户创建"), ("uc10", "用户删除")],
        [("普通用户", "uc1"), ("普通用户", "uc2"), ("普通用户", "uc3"), ("普通用户", "uc4"), ("普通用户", "uc5"), ("普通用户", "uc7"), ("系统管理员", "uc8"), ("系统管理员", "uc9"), ("系统管理员", "uc10"), ("系统管理员", "uc6")],
        [["uc1", "uc2", "uc3", "uc4"], ["uc5", "uc6", "uc7"], ["uc8", "uc9", "uc10"]],
    )

    make_usecase(
        "fig3_3",
        "桥梁信息管理子系统",
        ["系统管理员"],
        ["监测工程师"],
        [("uc1", "桥梁新增"), ("uc2", "桥梁编辑"), ("uc3", "桥梁删除"), ("uc4", "桥梁列表查询"), ("uc5", "桥梁详情查看"), ("uc6", "按桥梁查询传感器"), ("uc7", "桥梁统计"), ("uc8", "桥梁概览查看"), ("uc9", "桥梁搜索")],
        [("系统管理员", "uc1"), ("系统管理员", "uc2"), ("系统管理员", "uc3"), ("系统管理员", "uc4"), ("系统管理员", "uc5"), ("系统管理员", "uc6"), ("系统管理员", "uc7"), ("系统管理员", "uc8"), ("系统管理员", "uc9"), ("监测工程师", "uc4"), ("监测工程师", "uc5"), ("监测工程师", "uc6"), ("监测工程师", "uc7"), ("监测工程师", "uc8"), ("监测工程师", "uc9")],
        [["uc1", "uc2", "uc3"], ["uc4", "uc5", "uc6"], ["uc7", "uc8", "uc9"]],
    )

    make_usecase(
        "fig3_4",
        "传感器与类型管理子系统",
        ["系统管理员"],
        ["监测工程师"],
        [("uc1", "传感器类型新增"), ("uc2", "传感器类型查询"), ("uc3", "传感器新增"), ("uc4", "传感器编辑"), ("uc5", "传感器删除"), ("uc6", "传感器状态更新"), ("uc7", "传感器树查询"), ("uc8", "按桥梁查询传感器"), ("uc9", "设备统计")],
        [("系统管理员", "uc1"), ("系统管理员", "uc2"), ("系统管理员", "uc3"), ("系统管理员", "uc4"), ("系统管理员", "uc5"), ("系统管理员", "uc6"), ("监测工程师", "uc7"), ("监测工程师", "uc8"), ("监测工程师", "uc9")],
        [["uc1", "uc2", "uc3"], ["uc4", "uc5", "uc6"], ["uc7", "uc8", "uc9"]],
    )

    make_usecase(
        "fig3_5",
        "监测数据接入与存储子系统",
        ["传感器数据模拟器"],
        [],
        [("uc1", "连接建立"), ("uc2", "监测数据发送"), ("uc3", "数据格式解析"), ("uc4", "传感器编码匹配"), ("uc5", "数据类型转换"), ("uc6", "宽表数据映射"), ("uc7", "采样窗口控制"), ("uc8", "监测日志写入"), ("uc9", "数据持久化存储")],
        [("传感器数据模拟器", "uc1"), ("传感器数据模拟器", "uc2")],
        [["uc1", "uc2"], ["uc3", "uc4", "uc5"], ["uc6", "uc7", "uc8", "uc9"]],
    )

    make_usecase(
        "fig3_6",
        "实时监测与订阅推送子系统",
        ["实时监测客户端"],
        ["监测工程师"],
        [("uc1", "建立实时连接"), ("uc2", "加入桥梁分组"), ("uc3", "离开桥梁分组"), ("uc4", "接收实时监测数据"), ("uc5", "接收报警推送"), ("uc6", "页面数据刷新"), ("uc7", "图表动态更新")],
        [("实时监测客户端", "uc1"), ("实时监测客户端", "uc2"), ("实时监测客户端", "uc3"), ("实时监测客户端", "uc4"), ("实时监测客户端", "uc5"), ("监测工程师", "uc6"), ("监测工程师", "uc7")],
        [["uc1", "uc2", "uc3"], ["uc4", "uc5"], ["uc6", "uc7"]],
    )

    make_usecase(
        "fig3_7",
        "历史数据分析与导出子系统",
        ["监测工程师"],
        [],
        [("uc1", "按条件分页查询"), ("uc2", "按传感器聚合分析"), ("uc3", "统计数据计算"), ("uc4", "多传感器对比分析"), ("uc5", "导出为电子表格"), ("uc6", "导出为表格文件"), ("uc7", "趋势图展示"), ("uc8", "对比图展示")],
        [("监测工程师", "uc1"), ("监测工程师", "uc2"), ("监测工程师", "uc3"), ("监测工程师", "uc4"), ("监测工程师", "uc5"), ("监测工程师", "uc6"), ("监测工程师", "uc7"), ("监测工程师", "uc8")],
        [["uc1", "uc2", "uc3", "uc4"], ["uc5", "uc6"], ["uc7", "uc8"]],
    )

    make_usecase(
        "fig3_8",
        "报警管理与处置子系统",
        ["监测工程师"],
        ["维护工程师"],
        [("uc1", "报警列表查询"), ("uc2", "报警详情查看"), ("uc3", "报警确认"), ("uc4", "批量确认"), ("uc5", "报警解决"), ("uc6", "报警删除"), ("uc7", "手工创建报警"), ("uc8", "最新报警查看"), ("uc9", "报警统计"), ("uc10", "从报警创建养护任务")],
        [("监测工程师", "uc1"), ("监测工程师", "uc2"), ("监测工程师", "uc3"), ("监测工程师", "uc4"), ("监测工程师", "uc5"), ("监测工程师", "uc6"), ("监测工程师", "uc7"), ("监测工程师", "uc8"), ("监测工程师", "uc9"), ("维护工程师", "uc1"), ("维护工程师", "uc2"), ("维护工程师", "uc3"), ("维护工程师", "uc10")],
        [["uc1", "uc2", "uc3", "uc4"], ["uc5", "uc6", "uc7"], ["uc8", "uc9", "uc10"]],
    )

    make_usecase(
        "fig3_9",
        "维护任务与维修记录子系统",
        ["维护工程师"],
        [],
        [("uc1", "养护任务新增"), ("uc2", "养护任务编辑"), ("uc3", "养护任务删除"), ("uc4", "任务状态修改"), ("uc5", "任务列表查询"), ("uc6", "任务详情查看"), ("uc7", "从报警创建任务"), ("uc8", "维修记录新增"), ("uc9", "维修记录编辑"), ("uc10", "维修记录删除"), ("uc11", "维修记录查询")],
        [("维护工程师", "uc1"), ("维护工程师", "uc2"), ("维护工程师", "uc3"), ("维护工程师", "uc4"), ("维护工程师", "uc5"), ("维护工程师", "uc6"), ("维护工程师", "uc7"), ("维护工程师", "uc8"), ("维护工程师", "uc9"), ("维护工程师", "uc10"), ("维护工程师", "uc11")],
        [["uc1", "uc2", "uc3", "uc4"], ["uc5", "uc6", "uc7"], ["uc8", "uc9", "uc10", "uc11"]],
    )

    make_usecase(
        "fig3_10",
        "工作台与系统支撑子系统",
        ["系统管理员", "监测工程师"],
        ["维护工程师", "普通操作员"],
        [("uc1", "个人资料查看"), ("uc2", "我的任务查看"), ("uc3", "我的记录查看"), ("uc4", "报警任务联动统计"), ("uc5", "桥梁分析类型查询"), ("uc6", "桥梁分析记录管理"), ("uc7", "系统日志查看"), ("uc8", "系统日志详情查看")],
        [("系统管理员", "uc1"), ("系统管理员", "uc7"), ("系统管理员", "uc8"), ("监测工程师", "uc1"), ("监测工程师", "uc4"), ("监测工程师", "uc5"), ("监测工程师", "uc6"), ("维护工程师", "uc1"), ("维护工程师", "uc2"), ("维护工程师", "uc3"), ("普通操作员", "uc1"), ("普通操作员", "uc2")],
        [["uc1", "uc2", "uc3"], ["uc4", "uc5", "uc6"], ["uc7", "uc8"]],
    )

    make_flowchart(
        "fig3_11",
        """
        start [shape=oval, label="开始"];
        in1 [shape=parallelogram, label="模拟器启动并建立连接"];
        p1 [shape=box, label="生成各类模拟监测数据"];
        p2 [shape=box, label="序列化后通过实时连接发送"];
        p3 [shape=box, label="中间件接收并反序列化"];
        d1 [shape=diamond, label="数据格式是否有效"];
        p4 [shape=box, label="批量处理并匹配传感器编码"];
        d2 [shape=diamond, label="传感器是否存在"];
        p5 [shape=box, label="映射为宽表监测数据"];
        p6 [shape=box, label="调用报警服务进行阈值判断"];
        d3 [shape=diamond, label="是否超限"];
        p7 [shape=box, label="生成报警记录并直接入库"];
        d4 [shape=diamond, label="是否到达采样窗口"];
        p8 [shape=box, label="批量写入监测数据表"];
        p9 [shape=box, label="缓存保留"];
        p10 [shape=box, label="构造实时数据对象并广播"];
        p11 [shape=box, label="推送到前端并写入监测日志"];
        p12 [shape=box, label="记录未匹配日志并跳过"];
        end [shape=oval, label="结束"];
        start -> in1 -> p1 -> p2 -> p3 -> d1;
        d1 -> p4 [label="是"];
        d1 -> end [label="否"];
        p4 -> d2;
        d2 -> p5 [label="是"];
        d2 -> p12 [label="否"];
        p12 -> end;
        p5 -> p6 -> d3;
        d3 -> p7 [label="是"];
        d3 -> d4 [label="否"];
        p7 -> p10;
        d4 -> p8 [label="是"];
        d4 -> p9 [label="否"];
        p8 -> p10;
        p9 -> p10;
        p10 -> p11 -> end;
        """
    )

    make_flowchart(
        "fig3_12",
        """
        start [shape=oval, label="开始"];
        p1 [shape=box, label="监测数据入库"];
        p2 [shape=box, label="执行阈值对比"];
        d1 [shape=diamond, label="是否超限"];
        p3 [shape=box, label="自动生成报警记录"];
        p4 [shape=box, label="前端报警列表更新"];
        p5 [shape=box, label="监测工程师查看并确认报警"];
        d2 [shape=diamond, label="是否需要养护"];
        p6 [shape=box, label="创建养护任务"];
        p7 [shape=box, label="维护工程师接单并执行"];
        p8 [shape=box, label="填写维修记录"];
        p9 [shape=box, label="任务状态更新为已完成"];
        p10 [shape=box, label="报警解决并关闭记录"];
        p11 [shape=box, label="直接解决报警并关闭记录"];
        end [shape=oval, label="结束"];
        start -> p1 -> p2 -> d1;
        d1 -> p3 [label="是"];
        d1 -> end [label="否"];
        p3 -> p4 -> p5 -> d2;
        d2 -> p6 [label="是"];
        d2 -> p11 [label="否"];
        p6 -> p7 -> p8 -> p9 -> p10 -> end;
        p11 -> end;
        """
    )

    make_flowchart(
        "fig4_3",
        """
        start [shape=oval, label="开始"];
        in1 [shape=parallelogram, label="模拟器客户端发送实时数据"];
        p1 [shape=box, label="进入实时接入端点"];
        p2 [shape=box, label="中间件接收文本消息"];
        p3 [shape=box, label="反序列化并判断载荷结构"];
        p4 [shape=box, label="提取数据集合并逐条遍历"];
        p5 [shape=box, label="按传感器编码查询传感器表"];
        d1 [shape=diamond, label="匹配是否成功"];
        p6 [shape=box, label="根据传感器类型映射宽表字段"];
        p7 [shape=box, label="构建监测数据实体"];
        p8 [shape=box, label="执行报警判断并生成记录"];
        p9 [shape=box, label="写入监测数据并广播"];
        p10 [shape=box, label="按桥梁分组推送到前端回调"];
        p11 [shape=box, label="记录未匹配日志"];
        end [shape=oval, label="结束"];
        start -> in1 -> p1 -> p2 -> p3 -> p4 -> p5 -> d1;
        d1 -> p6 [label="是"];
        d1 -> p11 [label="否"];
        p11 -> end;
        p6 -> p7 -> p8 -> p9 -> p10 -> end;
        """
    )

    make_flowchart(
        "fig4_4",
        """
        start [shape=oval, label="开始"];
        in1 [shape=parallelogram, label="前端页面提交查询条件"];
        p1 [shape=box, label="控制器接收请求"];
        d1 [shape=diamond, label="查询类型"];
        p2 [shape=box, label="分页查询并返回分页结果"];
        p3 [shape=box, label="聚合分析并返回统计序列"];
        p4 [shape=box, label="统计分析并计算最大最小平均值"];
        p5 [shape=box, label="多传感器联查并返回对比数据"];
        d2 [shape=diamond, label="导出格式"];
        p6 [shape=box, label="生成表格文件"];
        p7 [shape=box, label="生成电子表格文件"];
        p8 [shape=box, label="前端下载并渲染图表"];
        end [shape=oval, label="结束"];
        start -> in1 -> p1 -> d1;
        d1 -> p2 [label="分页查询"];
        d1 -> p3 [label="聚合分析"];
        d1 -> p4 [label="统计分析"];
        d1 -> p5 [label="对比分析"];
        d1 -> d2 [label="导出"];
        d2 -> p6 [label="表格文件"];
        d2 -> p7 [label="电子表格"];
        p2 -> p8;
        p3 -> p8;
        p4 -> p8;
        p5 -> p8;
        p6 -> p8;
        p7 -> p8;
        p8 -> end;
        """
    )

    make_architecture(
        "fig4_1",
        """
        browser [label="浏览器客户端"];
        simulator [label="传感器数据模拟器"];
        layer1 [label="前端管理平台\n仪表盘 实时监测 历史分析 报警管理 桥梁概览\n养护任务 维修记录 我的工作台 联动统计 系统日志 系统设置", width=10];
        layer2 [label="通信层\n管理接口通信\n实时推送通信", width=10];
        layer3 [label="后端系统\n控制器层 服务层 数据访问层", width=10];
        layer4 [label="数据库层\n用户权限表 桥梁传感器表 监测数据表 报警维护表 系统支撑表", width=10];
        browser -> layer1 [label="访问页面"];
        layer1 -> layer2 [label="管理接口"];
        layer2 -> layer3 [label="接口调用"];
        layer3 -> layer4 [label="数据读写"];
        simulator -> layer3 [label="实时接入"];
        layer3 -> layer1 [label="实时推送"];
        {rank=same; browser; layer1; simulator;}
        """
    )

    make_architecture(
        "fig4_2",
        """
        layer1 [label="前端展示层\n页面模块 仪表盘 实时监测 历史分析 报警管理 联动统计 桥梁概览 工作台 养护任务 维修记录 系统日志 设置\n接口模块 管理接口客户端 实时客户端\n可视化组件 图表组件 页面组件", width=12];
        layer2 [label="接口与通信层\n控制器 认证 用户 桥梁 传感器 监测数据 历史数据 报警 养护任务 维修记录 桥梁分析 统计 日志\n实时通信 实时消息中心 中间件接入", width=12];
        layer3 [label="业务服务层\n用户服务 桥梁服务 传感器服务 监测处理服务 实时推送服务 历史分析服务 报警服务 养护任务服务 维修记录服务 桥梁分析服务 统计服务 日志服务\n工具服务 令牌服务 密码处理", width=12];
        layer4 [label="数据持久层\n实体模型 用户 角色 权限 桥梁 传感器 监测数据 分析数据 报警记录 养护任务 维修记录 系统日志\n数据访问 上下文 对象关系映射\n数据库 SQL Server", width=12];
        layer1 -> layer2 [label="调用"];
        layer2 -> layer3 [label="业务处理"];
        layer3 -> layer4 [label="持久化"];
        """
    )

    make_er("fig4_5")
    make_class("fig4_6")

    make_sequence(
        "fig5_1",
        ["前端页面", "登录控制器", "用户服务", "令牌服务", "数据库"],
        [
            (0, 1, "提交登录请求", False),
            (1, 2, "校验用户身份", False),
            (2, 4, "查询用户信息", False),
            (4, 2, "返回用户实体", True),
            (2, 2, "校验密码摘要", False),
            (2, 1, "返回校验结果", True),
            (1, 3, "生成访问令牌", False),
            (3, 3, "构造声明与过期时间", False),
            (3, 1, "返回令牌字符串", True),
            (1, 0, "返回成功结果", True),
            (0, 0, "本地保存令牌", False),
            (0, 1, "后续请求携带令牌", False),
            (1, 1, "中间件验证令牌", False),
            (1, 0, "允许访问受保护接口", True),
        ],
    )

    make_sequence(
        "fig5_2",
        ["数据模拟器", "接入中间件", "监测处理服务", "数据库", "报警服务", "实时推送服务", "消息中心", "前端页面"],
        [
            (0, 1, "建立实时连接", False),
            (0, 1, "发送监测数据", False),
            (1, 1, "反序列化监测载荷", False),
            (1, 2, "提交批量处理请求", False),
            (2, 3, "按编码查询传感器", False),
            (3, 2, "返回传感器集合", True),
            (2, 2, "映射宽表字段", False),
            (2, 2, "构造监测数据实体", False),
            (2, 4, "执行报警判断", False),
            (4, 3, "查询桥梁阈值", False),
            (3, 4, "返回阈值参数", True),
            (4, 4, "比较实测值与阈值", False),
            (4, 3, "写入报警记录", False),
            (3, 4, "返回报警结果", True),
            (4, 2, "返回报警列表", True),
            (2, 2, "采样窗口判断", False),
            (2, 3, "批量写入监测数据", False),
            (2, 5, "广播实时数据", False),
            (5, 6, "按桥梁分组推送", False),
            (6, 7, "推送实时监测数据", False),
            (7, 7, "刷新表格图表卡片", False),
            (2, 3, "写入监测日志", False),
        ],
    )

    make_sequence(
        "fig5_3",
        ["前端页面", "报警控制器", "报警服务", "养护任务控制器", "养护任务服务", "数据库"],
        [
            (0, 1, "提交报警确认请求", False),
            (1, 2, "执行确认操作", False),
            (2, 5, "更新报警确认信息", False),
            (5, 2, "返回更新成功", True),
            (2, 1, "返回报警记录", True),
            (1, 0, "返回确认结果", True),
            (0, 3, "提交由报警创建任务请求", False),
            (3, 4, "执行创建任务", False),
            (4, 5, "查询报警关联信息", False),
            (5, 4, "返回报警记录", True),
            (4, 4, "构造养护任务实体", False),
            (4, 5, "写入养护任务", False),
            (5, 4, "返回任务编号", True),
            (4, 3, "返回新任务", True),
            (3, 0, "返回创建成功结果", True),
            (0, 0, "跳转并显示任务信息", False),
        ],
    )


if __name__ == "__main__":
    main()
