from pathlib import Path

from docx import Document


docx_path = max(Path("毕业论文").glob("*论文正文*.docx"), key=lambda p: p.stat().st_mtime)
doc = Document(docx_path)

for i, p in enumerate(doc.paragraphs):
    text = p.text.strip()
    if text.startswith("图3-") or text.startswith("图4-") or text.startswith("图5-"):
        print(i, text)
