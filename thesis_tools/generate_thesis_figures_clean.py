from __future__ import annotations

import math
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


OUT_DIR = Path("thesis_clean_figures")
FONT_REG_PATH = Path(r"C:\Windows\Fonts\simsun.ttc")
FONT_BOLD_PATH = Path(r"C:\Windows\Fonts\simhei.ttf")

WHITE = 255
BLACK = 0
GRAY = 235
LINE_W = 3


def get_font(size: int, bold: bool = False):
    path = FONT_BOLD_PATH if bold and FONT_BOLD_PATH.exists() else FONT_REG_PATH
    return ImageFont.truetype(str(path), size=size) if path.exists() else ImageFont.load_default()


FONT_TITLE = get_font(34, True)
FONT_TEXT = get_font(26, False)
FONT_SMALL = get_font(22, False)


def canvas(width=2600, height=1800):
    return Image.new("L", (width, height), WHITE)


def save(img: Image.Image, name: str):
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    img.save(OUT_DIR / f"{name}.png", dpi=(240, 240))


def wrapped_lines(draw: ImageDraw.ImageDraw, text: str, font, width: int):
    lines = []
    for block in text.split("\n"):
        cur = ""
        for ch in block:
            trial = cur + ch
            if draw.textlength(trial, font=font) <= width or not cur:
                cur = trial
            else:
                lines.append(cur)
                cur = ch
        lines.append(cur if cur else "")
    return lines


def center_text(draw, box, text, font, gap=6):
    lines = wrapped_lines(draw, text, font, box[2] - box[0] - 24)
    line_h = font.size + gap
    total_h = len(lines) * line_h - gap
    y = box[1] + (box[3] - box[1] - total_h) / 2
    for line in lines:
        w = draw.textlength(line, font=font)
        x = box[0] + (box[2] - box[0] - w) / 2
        draw.text((x, y), line, font=font, fill=BLACK)
        y += line_h


def rect(draw, box, text="", fill=WHITE, font=FONT_TEXT, rounded=False):
    if rounded:
        draw.rounded_rectangle(box, radius=16, outline=BLACK, width=LINE_W, fill=fill)
    else:
        draw.rectangle(box, outline=BLACK, width=LINE_W, fill=fill)
    if text:
        center_text(draw, box, text, font)


def ellipse(draw, box, text="", font=FONT_TEXT):
    draw.ellipse(box, outline=BLACK, width=LINE_W, fill=WHITE)
    if text:
        center_text(draw, box, text, font)


def diamond(draw, box, text="", font=FONT_TEXT):
    x1, y1, x2, y2 = box
    pts = [((x1 + x2) / 2, y1), (x2, (y1 + y2) / 2), ((x1 + x2) / 2, y2), (x1, (y1 + y2) / 2)]
    draw.polygon(pts, outline=BLACK, fill=WHITE, width=LINE_W)
    if text:
        center_text(draw, box, text, font)


def parallelogram(draw, box, text="", font=FONT_TEXT):
    x1, y1, x2, y2 = box
    s = 30
    pts = [(x1 + s, y1), (x2, y1), (x2 - s, y2), (x1, y2)]
    draw.polygon(pts, outline=BLACK, fill=WHITE, width=LINE_W)
    if text:
        center_text(draw, box, text, font)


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
                draw.line((sx, sy, ex, ey), fill=BLACK, width=LINE_W)
    else:
        draw.line((x1, y1, x2, y2), fill=BLACK, width=LINE_W)
    ang = math.atan2(y2 - y1, x2 - x1)
    for da in (2.6, -2.6):
        x = x2 + 18 * math.cos(ang + da)
        y = y2 + 18 * math.sin(ang + da)
        draw.line((x2, y2, x, y), fill=BLACK, width=LINE_W)
    if text:
        mx = (x1 + x2) / 2
        my = (y1 + y2) / 2 - 24
        tw = draw.textlength(text, font=FONT_SMALL)
        draw.rectangle((mx - tw / 2 - 8, my - 4, mx + tw / 2 + 8, my + FONT_SMALL.size + 4), fill=WHITE)
        draw.text((mx - tw / 2, my), text, font=FONT_SMALL, fill=BLACK)


def orthogonal(draw, start, end, text=None):
    x1, y1 = start
    x2, y2 = end
    mid_x = (x1 + x2) / 2
    draw.line((x1, y1, mid_x, y1), fill=BLACK, width=LINE_W)
    draw.line((mid_x, y1, mid_x, y2), fill=BLACK, width=LINE_W)
    arrow(draw, (mid_x, y2), (x2, y2), text=text)


def actor(draw, center, label):
    x, y = center
    draw.ellipse((x - 24, y, x + 24, y + 48), outline=BLACK, width=LINE_W, fill=WHITE)
    draw.line((x, y + 48, x, y + 124), fill=BLACK, width=LINE_W)
    draw.line((x - 42, y + 74, x + 42, y + 74), fill=BLACK, width=LINE_W)
    draw.line((x, y + 124, x - 38, y + 176), fill=BLACK, width=LINE_W)
    draw.line((x, y + 124, x + 38, y + 176), fill=BLACK, width=LINE_W)
    draw.text((x - draw.textlength(label, font=FONT_TEXT) / 2, y + 188), label, font=FONT_TEXT, fill=BLACK)


def title(draw, text):
    return


def usecase_arrow(draw, start, end, direction="right"):
    x1, y1 = start
    x2, y2 = end
    draw.line((x1, y1, x2, y2), fill=BLACK, width=LINE_W)
    if direction == "right":
        pts = [(x2, y2), (x2 - 18, y2 - 10), (x2 - 18, y2 + 10)]
    else:
        pts = [(x2, y2), (x2 + 18, y2 - 10), (x2 + 18, y2 + 10)]
    draw.polygon(pts, fill=BLACK)


def draw_usecase(name: str, fig_title: str, groups: list[dict]):
    uc_w, uc_h = 300, 86
    row_gap = 18
    col_gap = 42
    margin_top = 56
    margin_bottom = 56
    min_band = 232

    normalized = []
    for idx, group in enumerate(groups):
        if isinstance(group, dict):
            normalized.append(group)
        else:
            act, ucs = group
            normalized.append({"side": "left" if idx % 2 == 0 else "right", "actor": act, "usecases": ucs})

    def calc_height(group):
        ucs = group["usecases"]
        cols = 1
        per_col = math.ceil(len(ucs) / cols)
        grid_h = per_col * uc_h + (per_col - 1) * row_gap
        return max(min_band, grid_h + 80)

    bands = []
    i = 0
    while i < len(normalized):
        left_group = normalized[i]
        right_group = None
        if i + 1 < len(normalized):
            right_group = normalized[i + 1]
        bands.append((left_group, right_group, max(calc_height(left_group), calc_height(right_group) if right_group else 0)))
        i += 2

    has_right = len(normalized) > 1
    img_w = 2500 if has_right else 1800
    img_h = max(920, margin_top + margin_bottom + sum(b[2] for b in bands) + 18 * (len(bands) - 1))
    img = canvas(img_w, img_h)
    d = ImageDraw.Draw(img)
    title(d, fig_title)

    current_top = margin_top
    for left_group, right_group, band_h in bands:
        band_top = current_top
        band_bottom = band_top + band_h
        band_mid = (band_top + band_bottom) / 2

        for slot, group in enumerate([left_group, right_group]):
            if not group:
                continue
            side = "left" if slot == 0 else "right"
            act = group["actor"]
            ucs = group["usecases"]
            cols = 1
            per_col = math.ceil(len(ucs) / cols)
            actor_top = int(band_mid - 90)

            if side == "left":
                actor_x = 210
                trunk_x = 440
                col_left = 560
                actor(d, (actor_x, actor_top), act)
                actor_port = (actor_x + 42, actor_top + 74)
                arrow_dir = "right"
            else:
                actor_x = img_w - 210
                trunk_x = img_w - 440
                col_left = img_w - 740 if cols == 1 else img_w - 1020
                actor(d, (actor_x, actor_top), act)
                actor_port = (actor_x - 42, actor_top + 74)
                arrow_dir = "left"

            grid_h = per_col * uc_h + (per_col - 1) * row_gap
            first_y = int(band_mid - grid_h / 2)
            boxes = []
            for j, uc in enumerate(ucs):
                c = j // per_col
                r = j % per_col
                x1 = col_left + c * (uc_w + col_gap)
                y1 = first_y + r * (uc_h + row_gap)
                box = (x1, y1, x1 + uc_w, y1 + uc_h)
                ellipse(d, box, uc, FONT_TEXT)
                boxes.append(box)

            ys = [int((b[1] + b[3]) / 2) for b in boxes]
            min_y, max_y = min(ys), max(ys)
            d.line((actor_port[0], actor_port[1], trunk_x, actor_port[1]), fill=BLACK, width=LINE_W)
            d.line((trunk_x, actor_port[1], trunk_x, min_y), fill=BLACK, width=LINE_W)
            d.line((trunk_x, min_y, trunk_x, max_y), fill=BLACK, width=LINE_W)

            for box, cy in zip(boxes, ys):
                if side == "left":
                    d.line((trunk_x, cy, box[0] - 24, cy), fill=BLACK, width=LINE_W)
                    usecase_arrow(d, (box[0] - 24, cy), (box[0], cy), arrow_dir)
                else:
                    box_right = box[2]
                    d.line((trunk_x, cy, box_right + 24, cy), fill=BLACK, width=LINE_W)
                    usecase_arrow(d, (box_right + 24, cy), (box_right, cy), arrow_dir)

        current_top = band_bottom + 18

    save(img, name)


def draw_flow(name: str, fig_title: str, nodes: list[tuple[str, str]]):
    img = canvas(2200, 220 + len(nodes) * 150)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    x1, x2 = 650, 1550
    y = 140
    boxes = []
    for kind, text in nodes:
        if kind == "开始结束":
            box = (x1, y, x2, y + 84)
            rect(d, box, text, rounded=True)
        elif kind == "处理":
            box = (x1, y, x2, y + 92)
            rect(d, box, text, rounded=False)
        elif kind == "判断":
            box = (730, y - 10, 1470, y + 120)
            diamond(d, box, text, FONT_SMALL)
        else:
            box = (x1, y, x2, y + 92)
            parallelogram(d, box, text)
        boxes.append((kind, box))
        y += 140
    for i in range(len(boxes) - 1):
        b1 = boxes[i][1]
        b2 = boxes[i + 1][1]
        arrow(d, ((b1[0] + b1[2]) / 2, b1[3]), ((b2[0] + b2[2]) / 2, b2[1]))
    save(img, name)


def draw_architecture(name: str, fig_title: str, layers: list[str], left_label: str | None = None, right_label: str | None = None):
    img = canvas(2500, 1700)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    boxes = []
    top = 180
    for i, text in enumerate(layers):
        box = (520, top + i * 280, 1980, top + i * 280 + 180)
        rect(d, box, text, fill=GRAY)
        boxes.append(box)
    for i in range(len(boxes) - 1):
        arrow(d, ((boxes[i][0] + boxes[i][2]) / 2, boxes[i][3]), ((boxes[i + 1][0] + boxes[i + 1][2]) / 2, boxes[i + 1][1]))
    if left_label:
        box = (80, 640, 360, 800)
        rect(d, box, left_label, fill=WHITE)
        orthogonal(d, (360, 720), (520, 720), "实时接入")
    if right_label:
        box = (2120, 240, 2400, 400)
        rect(d, box, right_label, fill=WHITE)
        orthogonal(d, (1980, 270), (2120, 270), "页面访问")
    save(img, name)


def draw_layer_blocks(name: str, fig_title: str, layers: list[tuple[str, list[str]]]):
    img = canvas(2500, 2000)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    top = 140
    for i, (layer_name, items) in enumerate(layers):
        outer = (120, top + i * 450, 2380, top + i * 450 + 340)
        rect(d, outer)
        d.text((outer[0] + 16, outer[1] - 36), layer_name, font=FONT_TITLE, fill=BLACK)
        inner_y = outer[1] + 24
        for item in items:
            box = (210, inner_y, 2290, inner_y + 78)
            rect(d, box, item, fill=GRAY, font=FONT_SMALL)
            inner_y += 92
        if i < len(layers) - 1:
            arrow(d, ((outer[0] + outer[2]) / 2, outer[3]), ((outer[0] + outer[2]) / 2, top + (i + 1) * 450))
    save(img, name)


def draw_er(name: str, fig_title: str):
    img = canvas(2600, 1900)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    entities = {
        "用户": (140, 220, 760, 420, "用户\n用户编号 主键\n登录名\n角色编号 外键"),
        "角色": (960, 220, 1580, 420, "角色\n角色编号 主键\n角色名称"),
        "桥梁": (1800, 220, 2420, 420, "桥梁\n桥梁编号 主键\n桥梁名称"),
        "传感器类型": (140, 760, 760, 960, "传感器类型\n类型编号 主键\n类型名称"),
        "传感器": (960, 760, 1580, 960, "传感器\n传感器编号 主键\n类型编号 外键\n桥梁编号 外键"),
        "监测数据": (1800, 760, 2420, 960, "监测数据\n数据编号 主键\n传感器编号 外键"),
        "报警记录": (1360, 1320, 1980, 1520, "报警记录\n报警编号 主键\n桥梁编号 外键\n传感器编号 外键"),
    }
    for _, box in entities.items():
        rect(d, box[:4], box[4], fill=GRAY, font=FONT_SMALL)

    orthogonal(d, (760, 320), (960, 320), "多对一")
    orthogonal(d, (1580, 320), (1800, 320), "一对多")
    orthogonal(d, (760, 860), (960, 860), "一对多")
    orthogonal(d, (1270, 420), (1270, 760), "一对多")
    orthogonal(d, (1580, 860), (1800, 860), "一对多")
    orthogonal(d, (2110, 420), (2110, 1320), "一对多")
    orthogonal(d, (1580, 960), (1580, 1320), "一对多")
    save(img, name)


def draw_class(name: str, fig_title: str):
    img = canvas(2600, 1900)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    boxes = {
        "传感器数据控制器": (120, 220, 760, 480, "传感器数据控制器\n获取全部\n按编号查询\n按桥梁查询"),
        "历史数据控制器": (120, 620, 760, 940, "历史数据控制器\n分页查询\n聚合分析\n统计分析\n对比分析\n导出数据"),
        "报警控制器": (120, 1080, 760, 1360, "报警控制器\n查询列表\n查看详情\n确认报警\n批量确认\n解决报警"),
        "监测处理服务": (980, 180, 1660, 560, "监测处理服务\n上下文 报警服务 实时推送 日志\n批量处理\n匹配传感器\n转换监测数据\n采样判断"),
        "历史数据服务": (980, 680, 1660, 960, "历史数据服务\n上下文\n分页 聚合 统计 对比 导出"),
        "报警服务": (980, 1120, 1660, 1440, "报警服务\n上下文 实时推送\n阈值判断\n生成报警\n确认报警\n解决报警"),
        "监测数据": (1840, 320, 2440, 540, "监测数据\n数据编号\n传感器编号\n记录时间\n数值字段"),
        "报警记录": (1840, 1120, 2440, 1340, "报警记录\n报警编号\n桥梁编号\n传感器编号\n报警等级"),
    }
    for key, box in boxes.items():
        rect(d, box[:4], box[4], fill=GRAY if "控制器" in key or "服务" in key else WHITE, font=FONT_SMALL)
    orthogonal(d, (760, 350), (980, 350), "调用")
    orthogonal(d, (760, 780), (980, 780), "调用")
    orthogonal(d, (760, 1220), (980, 1220), "调用")
    orthogonal(d, (1660, 350), (1840, 430), "依赖")
    orthogonal(d, (1660, 1270), (1840, 1230), "依赖")
    save(img, name)


def draw_er_clean(name: str, fig_title: str):
    img = canvas(2600, 1800)
    d = ImageDraw.Draw(img)
    title(d, fig_title)

    def entity(box, text):
        rect(d, box, text, fill=GRAY, font=FONT_SMALL)

    def relation(p1, p2, label):
        x1, y1 = p1
        x2, y2 = p2
        if x1 == x2 or y1 == y2:
            d.line((x1, y1, x2, y2), fill=BLACK, width=LINE_W)
            tx = (x1 + x2) / 2
            ty = (y1 + y2) / 2 - 30
        else:
            mid_y = (y1 + y2) / 2
            d.line((x1, y1, x1, mid_y), fill=BLACK, width=LINE_W)
            d.line((x1, mid_y, x2, mid_y), fill=BLACK, width=LINE_W)
            d.line((x2, mid_y, x2, y2), fill=BLACK, width=LINE_W)
            tx = (x1 + x2) / 2
            ty = mid_y - 30
        tw = d.textlength(label, font=FONT_SMALL)
        d.rectangle((tx - tw / 2 - 8, ty - 4, tx + tw / 2 + 8, ty + FONT_SMALL.size + 4), fill=WHITE)
        d.text((tx - tw / 2, ty), label, font=FONT_SMALL, fill=BLACK)

    user = (120, 180, 700, 380)
    role = (120, 640, 700, 840)
    bridge = (980, 180, 1560, 380)
    sensor_type = (1880, 180, 2460, 380)
    sensor = (980, 640, 1560, 840)
    sensor_data = (1880, 640, 2460, 840)
    alarm = (980, 1120, 1560, 1320)
    task = (1880, 1120, 2460, 1320)

    entity(user, "用户\n用户编号 主键\n登录名")
    entity(role, "角色\n角色编号 主键\n角色名称")
    entity(bridge, "桥梁\n桥梁编号 主键\n桥梁名称")
    entity(sensor_type, "传感器类型\n类型编号 主键\n类型名称")
    entity(sensor, "传感器\n传感器编号 主键\n桥梁编号 外键\n类型编号 外键")
    entity(sensor_data, "监测数据\n数据编号 主键\n传感器编号 外键")
    entity(alarm, "报警记录\n报警编号 主键\n桥梁编号 外键\n传感器编号 外键")
    entity(task, "养护任务\n任务编号 主键\n桥梁编号 外键")

    relation((410, 380), (410, 640), "多对多")
    relation((1270, 380), (1270, 640), "一对多")
    relation((2170, 380), (1560, 740), "一对多")
    relation((1560, 740), (1880, 740), "一对多")
    relation((1270, 840), (1270, 1120), "一对多")
    relation((1270, 380), (2170, 1120), "一对多")
    relation((1270, 380), (2170, 1320), "一对多")
    save(img, name)


draw_er = draw_er_clean


def draw_er_better(name: str, fig_title: str):
    img = canvas(2400, 1600)
    d = ImageDraw.Draw(img)
    title(d, fig_title)

    def entity(box, text):
        rect(d, box, text, fill=GRAY, font=FONT_SMALL)

    def put_label(x, y, text):
        tw = d.textlength(text, font=FONT_SMALL)
        d.rectangle((x - tw / 2 - 8, y - 4, x + tw / 2 + 8, y + FONT_SMALL.size + 4), fill=WHITE)
        d.text((x - tw / 2, y), text, font=FONT_SMALL, fill=BLACK)

    user = (120, 160, 700, 360)
    role = (120, 520, 700, 720)
    bridge = (920, 160, 1500, 360)
    sensor = (920, 520, 1500, 760)
    sensor_type = (1720, 160, 2300, 360)
    sensor_data = (1720, 520, 2300, 720)
    alarm = (1720, 980, 2300, 1180)

    entity(user, "用户\n用户编号 主键\n登录名")
    entity(role, "角色\n角色编号 主键\n角色名称")
    entity(bridge, "桥梁\n桥梁编号 主键\n桥梁名称")
    entity(sensor, "传感器\n传感器编号 主键\n桥梁编号 外键\n类型编号 外键")
    entity(sensor_type, "传感器类型\n类型编号 主键\n类型名称")
    entity(sensor_data, "监测数据\n数据编号 主键\n传感器编号 外键")
    entity(alarm, "报警记录\n报警编号 主键\n桥梁编号 外键\n传感器编号 外键")

    d.line((410, 360, 410, 520), fill=BLACK, width=LINE_W)
    put_label(470, 418, "多对多")

    d.line((1210, 360, 1210, 520), fill=BLACK, width=LINE_W)
    put_label(1270, 418, "一对多")

    d.line((2010, 360, 2010, 430), fill=BLACK, width=LINE_W)
    d.line((2010, 430, 1500, 430), fill=BLACK, width=LINE_W)
    d.line((1500, 430, 1500, 640), fill=BLACK, width=LINE_W)
    put_label(1755, 388, "一对多")

    d.line((1500, 620, 1720, 620), fill=BLACK, width=LINE_W)
    put_label(1610, 578, "一对多")

    d.line((2010, 720, 2010, 980), fill=BLACK, width=LINE_W)
    put_label(2070, 828, "一对多")

    d.line((1210, 760, 1210, 870), fill=BLACK, width=LINE_W)
    d.line((1210, 870, 1720, 870), fill=BLACK, width=LINE_W)
    d.line((1720, 870, 1720, 1080), fill=BLACK, width=LINE_W)
    put_label(1465, 828, "一对多")
    save(img, name)


draw_er = draw_er_better


def draw_sequence(name: str, fig_title: str, parts: list[str], msgs: list[tuple[int, int, str, bool]]):
    img = canvas(2600, 2000)
    d = ImageDraw.Draw(img)
    title(d, fig_title)
    xs = [180 + i * 320 for i in range(len(parts))]
    top = 140
    for x, part in zip(xs, parts):
        box = (x - 110, top, x + 110, top + 64)
        rect(d, box, part, fill=GRAY, font=FONT_SMALL)
        y = top + 64
        while y < 1840:
            d.line((x, y, x, min(y + 12, 1840)), fill=BLACK, width=2)
            y += 24
    y = 260
    for frm, to, label, dashed in msgs:
        arrow(d, (xs[frm], y), (xs[to], y), label, dashed=dashed)
        ax = xs[to if not dashed else frm]
        d.rectangle((ax - 8, y - 10, ax + 8, y + 40), outline=BLACK, width=2, fill=WHITE)
        y += 88
    save(img, name)


def main():
    draw_usecase("fig3_1", "图三减一 系统总体用例图", [
        ("系统管理员", ["用户与权限管理", "桥梁信息管理", "传感器管理", "系统支撑"]),
        ("监测工程师", ["实时监测推送", "历史分析导出", "报警处置", "联动统计"]),
        ("维护工程师", ["养护任务管理", "维修记录管理", "报警处置"]),
        ("普通操作员", ["个人工作台查看"]),
        ("传感器数据模拟器", ["监测数据接入存储"]),
        ("实时监测客户端", ["实时监测推送"]),
    ])
    draw_usecase("fig3_2", "图三减二 用户与权限管理用例图", [
        ("普通用户", ["用户注册", "用户登录", "刷新令牌", "退出登录", "信息修改", "密码修改"]),
        ("系统管理员", ["用户管理", "角色分配"]),
    ])
    draw_usecase("fig3_3", "图三减三 桥梁信息管理用例图", [
        ("系统管理员", ["新增桥梁", "编辑桥梁", "删除桥梁", "桥梁查询"]),
        ("监测工程师", ["详情查看", "桥梁统计", "桥梁概览", "桥梁搜索"]),
    ])
    draw_usecase("fig3_4", "图三减四 传感器与类型管理用例图", [
        ("系统管理员", ["类型管理", "新增传感器", "编辑传感器", "删除传感器", "状态更新"]),
        ("监测工程师", ["传感器树查询", "按桥梁查询", "设备统计"]),
    ])
    draw_usecase("fig3_5", "图三减五 监测数据接入与存储用例图", [
        ("传感器数据模拟器", ["建立连接", "发送数据"]),
        ("系统内部处理", ["解析格式", "匹配传感器", "类型转换", "宽表映射", "采样控制", "数据入库与日志"]),
    ])
    draw_usecase("fig3_6", "图三减六 实时监测与订阅推送用例图", [
        ("实时监测客户端", ["建立实时连接", "加入桥梁分组", "离开桥梁分组", "接收监测数据", "接收报警推送"]),
        ("监测工程师", ["页面刷新", "图表更新"]),
    ])
    draw_usecase("fig3_7", "图三减七 历史数据分析与导出用例图", [
        ("监测工程师", ["分页查询", "聚合分析", "统计分析", "多传感器对比", "导出表格文件", "导出电子表格", "趋势展示", "对比展示"]),
    ])
    draw_usecase("fig3_8", "图三减八 报警管理与处置用例图", [
        ("监测工程师", ["报警列表", "报警详情", "报警确认", "批量确认", "报警解决", "报警删除", "报警统计"]),
        ("维护工程师", ["报警确认", "转养护任务"]),
    ])
    draw_usecase("fig3_9", "图三减九 维护任务与维修记录用例图", [
        ("维护工程师", ["新增任务", "编辑任务", "删除任务", "任务查询", "任务详情", "状态修改", "新增记录", "查询记录"]),
    ])
    draw_usecase("fig3_10", "图三减十 工作台统计与系统支撑用例图", [
        ("系统管理员", ["个人资料查看", "日志列表查看", "日志详情查看"]),
        ("监测工程师", ["个人资料查看", "联动统计", "分析类型查询", "分析记录管理"]),
        ("维护工程师", ["个人资料查看", "我的任务查看", "我的记录查看"]),
        ("普通操作员", ["个人资料查看", "我的任务查看"]),
    ])

    draw_flow("fig3_11", "图三减十一 传感器数据模拟器驱动的数据接入流程图", [
        ("开始结束", "开始"),
        ("输入输出", "模拟器启动并建立实时连接"),
        ("处理", "生成各类模拟监测数据"),
        ("处理", "序列化后发送数据"),
        ("处理", "中间件接收并反序列化"),
        ("判断", "数据格式是否有效"),
        ("处理", "匹配传感器并转换为宽表结构"),
        ("判断", "传感器是否存在"),
        ("处理", "执行阈值判断"),
        ("判断", "是否超限"),
        ("处理", "报警入库或按采样窗口写入数据"),
        ("处理", "广播实时数据并写入日志"),
        ("开始结束", "结束"),
    ])
    draw_flow("fig3_12", "图三减十二 报警处置业务流程图", [
        ("开始结束", "开始"),
        ("处理", "监测数据入库"),
        ("处理", "执行阈值对比"),
        ("判断", "是否超限"),
        ("处理", "生成报警记录"),
        ("处理", "监测工程师查看并确认"),
        ("判断", "是否需要养护"),
        ("处理", "创建养护任务并执行维护"),
        ("处理", "填写维修记录并关闭报警"),
        ("开始结束", "结束"),
    ])

    draw_architecture("fig4_1", "图四减一 系统总体架构图", [
        "前端管理平台\n仪表盘 实时监测 历史分析 报警管理 桥梁概览\n养护任务 维修记录 工作台 联动统计 日志 设置",
        "通信层\n管理接口通信  实时推送通信",
        "后端系统\n控制器层 服务层 数据访问层",
        "数据库层\n用户权限数据 桥梁传感器数据 监测数据 报警维护数据 系统支撑数据",
    ], left_label="传感器数据模拟器", right_label="浏览器客户端")
    draw_layer_blocks("fig4_2", "图四减二 系统分层模块图", [
        ("前端展示层", ["页面模块 仪表盘 实时监测 历史分析 报警管理 联动统计 桥梁概览 工作台 养护任务 维修记录 日志 设置", "接口模块 管理接口客户端 实时客户端", "可视化模块 图表组件 页面组件"]),
        ("接口与通信层", ["控制器模块 认证 用户 桥梁 传感器 监测数据 历史数据 报警 养护任务 维修记录 桥梁分析 统计 日志", "实时模块 实时消息中心 中间件接入"]),
        ("业务服务层", ["用户服务 桥梁服务 传感器服务 监测处理服务 实时推送服务 历史分析服务 报警服务 养护任务服务 维修记录服务 桥梁分析服务 统计服务 日志服务", "工具服务 令牌服务 密码处理"]),
        ("数据持久层", ["实体模型 用户 角色 权限 桥梁 传感器 监测数据 分析数据 报警记录 养护任务 维修记录 日志", "数据访问 上下文 对象映射", "数据库 平台数据库"]),
    ])
    draw_flow("fig4_3", "图四减三 模拟监测数据接入与处理流程图", [
        ("开始结束", "开始"),
        ("输入输出", "模拟器发送实时数据"),
        ("处理", "进入实时接入端点"),
        ("处理", "接收文本消息"),
        ("处理", "反序列化并判断载荷结构"),
        ("处理", "提取数据集合并逐条遍历"),
        ("判断", "匹配传感器是否成功"),
        ("处理", "映射宽表字段并构建监测数据"),
        ("处理", "执行报警判断与入库"),
        ("处理", "按桥梁分组推送到前端"),
        ("开始结束", "结束"),
    ])
    draw_flow("fig4_4", "图四减四 历史数据分析与导出流程图", [
        ("开始结束", "开始"),
        ("输入输出", "前端提交桥梁 传感器 时间范围 查询类型"),
        ("处理", "控制器接收请求"),
        ("判断", "判断查询类型"),
        ("处理", "分页查询 聚合分析 统计分析 或对比分析"),
        ("判断", "是否导出"),
        ("处理", "生成表格文件或电子表格文件"),
        ("处理", "前端下载并渲染图表"),
        ("开始结束", "结束"),
    ])

    draw_er("fig4_5", "图四减五 系统核心实体关系图")
    draw_class("fig4_6", "图四减六 系统核心类图")

    draw_sequence("fig5_1", "图五减一 登录认证时序图", ["前端页面", "登录控制器", "用户服务", "令牌服务", "数据库"], [
        (0, 1, "提交登录请求", False),
        (1, 2, "校验用户身份", False),
        (2, 4, "查询用户信息", False),
        (4, 2, "返回用户实体", True),
        (2, 2, "校验密码摘要", False),
        (2, 1, "返回校验结果", True),
        (1, 3, "生成访问令牌", False),
        (3, 1, "返回令牌字符串", True),
        (1, 0, "返回成功结果", True),
        (0, 0, "本地保存令牌", False),
    ])
    draw_sequence("fig5_2", "图五减二 模拟器发送数据时序图", ["数据模拟器", "接入中间件", "监测处理服务", "数据库", "报警服务", "实时推送服务", "消息中心", "前端页面"], [
        (0, 1, "建立实时连接", False),
        (0, 1, "发送监测数据", False),
        (1, 2, "提交批量处理请求", False),
        (2, 3, "按编码查询传感器", False),
        (3, 2, "返回传感器集合", True),
        (2, 4, "执行报警判断", False),
        (4, 3, "查询阈值并写入报警", False),
        (3, 4, "返回报警结果", True),
        (4, 2, "返回报警列表", True),
        (2, 3, "写入监测数据", False),
        (2, 5, "广播实时数据", False),
        (5, 6, "按桥梁分组推送", False),
        (6, 7, "推送到前端页面", False),
        (7, 7, "刷新表格图表卡片", False),
    ])
    draw_sequence("fig5_3", "图五减三 报警转养护任务时序图", ["前端页面", "报警控制器", "报警服务", "养护任务控制器", "养护任务服务", "数据库"], [
        (0, 1, "提交报警确认请求", False),
        (1, 2, "执行确认操作", False),
        (2, 5, "更新报警确认信息", False),
        (5, 2, "返回更新成功", True),
        (2, 1, "返回报警记录", True),
        (1, 0, "返回确认结果", True),
        (0, 3, "提交创建养护任务请求", False),
        (3, 4, "执行创建任务", False),
        (4, 5, "查询报警关联信息", False),
        (5, 4, "返回报警记录", True),
        (4, 5, "写入养护任务", False),
        (5, 4, "返回任务编号", True),
        (4, 3, "返回新任务", True),
        (3, 0, "返回创建成功结果", True),
    ])


if __name__ == "__main__":
    main()
