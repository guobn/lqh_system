from __future__ import annotations

from pathlib import Path

from docx import Document
from docx.oxml import OxmlElement
from docx.shared import Inches, Pt
from docx.text.paragraph import Paragraph
from docx.enum.text import WD_ALIGN_PARAGRAPH


DOCX_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文.docx"
FALLBACK_PATH = Path("毕业论文") / "桥梁振动数据管理服务器设计与实现_论文正文_插图修复.docx"
FIG_DIR = Path("thesis_clean_figures")


def insert_paragraph_before(paragraph: Paragraph, style: str = "Normal") -> Paragraph:
    new_p = OxmlElement("w:p")
    paragraph._p.addprevious(new_p)
    new_para = Paragraph(new_p, paragraph._parent)
    new_para.style = style
    return new_para


def has_drawing(paragraph: Paragraph) -> bool:
    return bool(paragraph._element.xpath(".//w:drawing"))


def delete_paragraph(paragraph: Paragraph) -> None:
    p = paragraph._element
    p.getparent().remove(p)
    paragraph._p = paragraph._element = None


def find_caption(doc: Document, caption: str) -> Paragraph:
    for p in doc.paragraphs:
        if p.text.strip() == caption:
            return p
    raise ValueError(f"caption not found: {caption}")


def insert_figure(doc: Document, caption: str, filename: str, width_inches: float) -> None:
    fig_path = FIG_DIR / filename
    if not fig_path.exists():
        raise FileNotFoundError(fig_path)

    caption_para = find_caption(doc, caption)
    prev = caption_para._p.getprevious()
    if prev is not None:
        prev_para = Paragraph(prev, caption_para._parent)
        if has_drawing(prev_para):
            delete_paragraph(prev_para)

    pic_para = insert_paragraph_before(caption_para)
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


def main() -> None:
    doc = Document(DOCX_PATH)
    figures = [
        ("图3-1 系统总体用例图", "fig3_1.png", 5.8),
        ("图3-2 用户与权限管理用例图", "fig3_2.png", 5.8),
        ("图3-3 桥梁信息管理用例图", "fig3_3.png", 5.8),
        ("图3-4 传感器与类型管理用例图", "fig3_4.png", 5.8),
        ("图3-5 监测数据接入与存储用例图", "fig3_5.png", 5.8),
        ("图3-6 实时监测与订阅推送用例图", "fig3_6.png", 5.8),
        ("图3-7 历史数据分析与导出用例图", "fig3_7.png", 5.8),
        ("图3-8 报警管理与处置用例图", "fig3_8.png", 5.8),
        ("图3-9 维护任务与维修记录用例图", "fig3_9.png", 5.8),
        ("图3-10 工作台、统计与系统支撑用例图", "fig3_10.png", 5.8),
        ("图3-11 传感器数据模拟器驱动的数据接入流程图", "fig3_11.png", 5.8),
        ("图3-12 报警处置业务流程图", "fig3_12.png", 5.8),
        ("图4-1 系统总体架构图", "fig4_1.png", 5.8),
        ("图4-2 系统分层模块图", "fig4_2.png", 5.8),
        ("图4-3 模拟监测数据接入与处理流程图", "fig4_3.png", 5.8),
        ("图4-4 历史数据分析与导出流程图", "fig4_4.png", 5.8),
        ("图4-5 系统核心实体关系图", "fig4_5.png", 5.8),
        ("图4-6 系统核心类图", "fig4_6.png", 5.8),
        ("图5-1 登录认证时序图", "fig5_1.png", 5.8),
        ("图5-2 模拟器发送数据时序图", "fig5_2.png", 5.8),
        ("图5-3 报警转养护任务时序图", "fig5_3.png", 5.8),
    ]

    for caption, filename, width in figures:
        insert_figure(doc, caption, filename, width)

    try:
        doc.save(DOCX_PATH)
        print(f"saved:{DOCX_PATH}")
    except PermissionError:
        doc.save(FALLBACK_PATH)
        print(f"saved:{FALLBACK_PATH}")


if __name__ == "__main__":
    main()
