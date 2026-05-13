from __future__ import annotations

from pathlib import Path

from docx import Document
from docx.text.paragraph import Paragraph


ROOT = Path(__file__).resolve().parents[1]
DOC_PATH = ROOT / "thesis_tools" / "thesis_revision_final2.docx"


def paragraph_index(doc: Document, target_text: str) -> int:
    for i, p in enumerate(doc.paragraphs):
        if p.text.strip() == target_text:
            return i
    raise ValueError(target_text)


def move_paragraph_after(source: Paragraph, target: Paragraph) -> None:
    target._p.addnext(source._p)


def move_paragraph_before(source: Paragraph, target: Paragraph) -> None:
    target._p.addprevious(source._p)


def main() -> None:
    doc = Document(str(DOC_PATH))

    # Reorder 4.3 figures to: draw3 -> caption3 -> draw4 -> caption4
    idx_cap3 = paragraph_index(doc, "图4-3 模拟监测数据接入与处理流程图")
    idx_cap4 = paragraph_index(doc, "图4-4 历史数据分析与导出流程图")
    draw3 = doc.paragraphs[idx_cap3 - 2]
    draw4 = doc.paragraphs[idx_cap4 - 2]
    cap3 = doc.paragraphs[idx_cap3]
    cap4 = doc.paragraphs[idx_cap4]
    move_paragraph_after(cap3, draw3)
    move_paragraph_after(draw4, cap3)
    move_paragraph_after(cap4, draw4)

    # Reorder 5.4 to: heading -> body -> draw -> caption
    idx_heading54 = paragraph_index(doc, "5.4 模拟监测数据接入实现")
    idx_body54 = paragraph_index(
        doc,
        "模拟监测数据接入是本项目区别于普通后台管理系统的关键实现点。传感器数据模拟器持续生成多类型监测数据并发送到后端，后端在接收后完成数据解析、设备匹配、结构转换、报警判断、采样入库和实时广播等处理，从而把模拟数据稳定转化为系统内部可用的监测记录与实时状态信息。模拟器发送数据的时序关系如图5-2所示。",
    )
    idx_caption52 = paragraph_index(doc, "图5-2 模拟器发送数据时序图")
    heading54 = doc.paragraphs[idx_heading54]
    body54 = doc.paragraphs[idx_body54]
    caption52 = doc.paragraphs[idx_caption52]
    draw52 = doc.paragraphs[idx_caption52 - 1]
    move_paragraph_before(heading54, body54)
    move_paragraph_after(body54, heading54)
    move_paragraph_after(draw52, body54)
    move_paragraph_after(caption52, draw52)

    doc.save(str(DOC_PATH))
    print(DOC_PATH)


if __name__ == "__main__":
    main()
