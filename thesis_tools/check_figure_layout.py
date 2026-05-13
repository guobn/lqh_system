from pathlib import Path

from docx import Document
from docx.text.paragraph import Paragraph


docx_path = max(Path("毕业论文").glob("*论文正文*.docx"), key=lambda p: p.stat().st_mtime)
doc = Document(docx_path)

for i, p in enumerate(doc.paragraphs):
    text = p.text.strip()
    if text.startswith("图3-") or text.startswith("图4-") or text.startswith("图5-"):
        prev = p._p.getprevious()
        width_in = None
        pic_before = None
        pic_after = None
        if prev is not None:
            prev_para = Paragraph(prev, p._parent)
            pic_before = prev_para.paragraph_format.space_before.pt if prev_para.paragraph_format.space_before else 0
            pic_after = prev_para.paragraph_format.space_after.pt if prev_para.paragraph_format.space_after else 0
            exts = prev_para._element.xpath('.//*[local-name()="extent"]')
            if exts:
                cx = int(exts[0].get("cx"))
                width_in = round(cx / 914400, 3)
        cap_before = p.paragraph_format.space_before.pt if p.paragraph_format.space_before else 0
        cap_after = p.paragraph_format.space_after.pt if p.paragraph_format.space_after else 0
        print(i, text, "width_in=", width_in, "pic_before=", pic_before, "pic_after=", pic_after, "cap_before=", cap_before, "cap_after=", cap_after)
