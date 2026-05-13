from __future__ import annotations

import sys
import time
from pathlib import Path

import pythoncom
import win32com.client


ROOT = Path(__file__).resolve().parents[1]


def resolve_target() -> Path:
    if len(sys.argv) > 1:
        return Path(sys.argv[1]).resolve()

    candidates = sorted(
        [p for p in ROOT.rglob("*.docx") if not p.name.startswith("~$")],
        key=lambda p: p.stat().st_mtime,
        reverse=True,
    )
    for path in candidates:
        if "修订版" in path.name or path.name == "revised_thesis.docx":
            return path.resolve()
    if not candidates:
        raise FileNotFoundError("未找到可更新目录的 DOCX 文件")
    return candidates[0].resolve()


def main() -> None:
    docx_path = resolve_target()

    pythoncom.CoInitialize()
    word = win32com.client.Dispatch("Word.Application")
    word.Visible = False
    word.DisplayAlerts = 0

    doc = word.Documents.Open(str(docx_path))
    try:
        for toc in doc.TablesOfContents:
            toc.Update()
        for field in doc.Fields:
            field.Update()
        doc.Save()
        time.sleep(1)
    finally:
        doc.Close(False)
        word.Quit()
        pythoncom.CoUninitialize()

    print(f"updated:{docx_path}")


if __name__ == "__main__":
    main()
