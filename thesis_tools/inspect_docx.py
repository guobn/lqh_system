from pathlib import Path

from docx import Document


def main() -> None:
    thesis_dir = Path("毕业论文")
    docx_files = sorted(path for path in thesis_dir.glob("*.docx") if not path.name.startswith("~$"))
    if not docx_files:
        raise SystemExit("No DOCX files found under 毕业论文")

    for path in docx_files:
        print(f"=== {path} ===")
        doc = Document(str(path))
        for i, p in enumerate(doc.paragraphs):
            text = p.text.strip()
            if not text:
                continue
            if text.startswith(("第4章", "4.", "第5章", "5.", "第6章", "6.", "第7章")):
                style = p.style.name if p.style else ""
                print(f"{i}\t{style}\t{text}")
        print()


if __name__ == "__main__":
    main()
