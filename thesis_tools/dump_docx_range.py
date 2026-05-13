from pathlib import Path
import sys

from docx import Document


def main() -> None:
    if len(sys.argv) != 4:
        raise SystemExit("Usage: python dump_docx_range.py <docx> <start> <end>")

    path = Path(sys.argv[1])
    start = int(sys.argv[2])
    end = int(sys.argv[3])

    doc = Document(str(path))
    for i in range(start, min(end, len(doc.paragraphs))):
        p = doc.paragraphs[i]
        text = p.text.replace("\n", "\\n")
        print(f"{i}\t{p.style.name if p.style else ''}\t{text}")


if __name__ == "__main__":
    main()
