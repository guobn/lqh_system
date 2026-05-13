from __future__ import annotations

from io import BytesIO
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Emu


ROOT = Path(__file__).resolve().parents[1]
ORIG = ROOT / "orig_thesis.docx"
REVISED = ROOT / "revised_thesis.docx"
FINAL = ROOT / "毕业论文" / "刘泉宏-初稿_修订版.docx"


FIGURE_MAP = {
    100: ("图3-1 用户与权限管理用例图", 5303520, 1951355),
    103: ("图3-2 桥梁信息管理用例图", 5303520, 1951355),
    107: ("图3-3 传感器与类型管理用例图", 5303520, 1951355),
    113: ("图3-4 监测数据接入与存储用例图", 5303520, 1951355),
    115: ("图3-5 传感器数据模拟器驱动的数据接入流程图", 3176270, 4652010),
    119: ("图3-6 养护任务与维修记录用例图", 5303520, 2963545),
    125: ("图3-7 工作台、统计分析与系统支撑用例图", 5303520, 2082800),
}


def has_drawing(paragraph) -> bool:
    return "w:drawing" in paragraph._p.xml or "pic:pic" in paragraph._p.xml or "v:shape" in paragraph._p.xml


def extract_image_blobs() -> dict[int, bytes]:
    doc = Document(str(ORIG))
    blobs: dict[int, bytes] = {}
    for idx in FIGURE_MAP:
        blips = doc.paragraphs[idx]._p.xpath(".//a:blip")
        rid = blips[0].get("{http://schemas.openxmlformats.org/officeDocument/2006/relationships}embed")
        blobs[idx] = doc.part.related_parts[rid].blob
    return blobs


def find_paragraph(doc: Document, text: str):
    for p in doc.paragraphs:
        if p.text.strip() == text:
            return p
    raise ValueError(f"paragraph not found: {text}")


def insert_image_into_paragraph(paragraph, blob: bytes, cx: int, cy: int) -> None:
    paragraph.text = ""
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = paragraph.add_run()
    run.add_picture(BytesIO(blob), width=Emu(cx), height=Emu(cy))


def main() -> None:
    blobs = extract_image_blobs()
    doc = Document(str(REVISED))

    # Reuse existing blank slots where possible.
    slot_map = {
        "图3-1 用户与权限管理用例图": 100,
        "图3-3 传感器与类型管理用例图": 107,
        "图3-4 监测数据接入与存储用例图": 113,
        "图3-5 传感器数据模拟器驱动的数据接入流程图": 115,
        "图3-6 养护任务与维修记录用例图": 122,
    }

    for caption, slot_idx in slot_map.items():
        orig_idx = next(k for k, v in FIGURE_MAP.items() if v[0] == caption)
        p = doc.paragraphs[slot_idx]
        if not has_drawing(p):
            insert_image_into_paragraph(p, blobs[orig_idx], FIGURE_MAP[orig_idx][1], FIGURE_MAP[orig_idx][2])

    # Figure 3-2 needs an inserted paragraph between the requirement text and caption.
    caption_p = find_paragraph(doc, "图3-2 桥梁信息管理用例图")
    prev_xml = caption_p._p.getprevious()
    prev_has_drawing = prev_xml is not None and ("w:drawing" in prev_xml.xml or "pic:pic" in prev_xml.xml or "v:shape" in prev_xml.xml)
    if not prev_has_drawing:
        prev = caption_p.insert_paragraph_before("")
        insert_image_into_paragraph(prev, blobs[103], FIGURE_MAP[103][1], FIGURE_MAP[103][2])

    # Figure 3-7 belongs to 3.2.7 and needs both the image and caption restored.
    workbench_text = "除核心监测与处置流程外，系统还应具备个人工作台、统计分析、桥梁分析记录管理和系统日志查看等支撑性业务功能。用户能够查看个人资料、我的任务和我的记录，管理人员能够查看报警与任务联动统计结果、桥梁分析记录以及系统运行日志。这些模块虽然不直接参与实时监测数据接入，但构成了系统的管理支撑面，负责个人工作组织、统计决策支撑、桥梁分析沉淀以及审计追踪。"
    workbench_p = find_paragraph(doc, workbench_text)
    if "如图3-7所示" not in workbench_p.text:
        workbench_p.text = workbench_p.text[:-1] + "，其主要业务用例如图3-7所示。"

    heading_33 = find_paragraph(doc, "3.3 非功能性需求分析")
    if not any(p.text.strip() == "图3-7 工作台、统计分析与系统支撑用例图" for p in doc.paragraphs):
        caption_p = heading_33.insert_paragraph_before("图3-7 工作台、统计分析与系统支撑用例图")
        caption_p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        image_p = caption_p.insert_paragraph_before("")
        insert_image_into_paragraph(image_p, blobs[125], FIGURE_MAP[125][1], FIGURE_MAP[125][2])

    doc.save(str(REVISED))
    doc.save(str(FINAL))


if __name__ == "__main__":
    main()
