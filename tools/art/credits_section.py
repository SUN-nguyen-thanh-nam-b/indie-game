"""Rewrite one marked section of docs/art-credits.md, keeping the rest of the file."""
from pathlib import Path

CREDITS = Path(__file__).resolve().parents[2] / "docs/art-credits.md"


def replace_section(name, lines):
    start, end = f"<!-- {name}:start -->", f"<!-- {name}:end -->"
    text = CREDITS.read_text(encoding="utf-8")
    if start not in text or end not in text:
        raise RuntimeError(f"{CREDITS.name} lacks the {start} … {end} markers")
    head, rest = text.split(start, 1)
    _, tail = rest.split(end, 1)
    CREDITS.write_text(head + start + "\n" + "\n".join(lines) + "\n" + end + tail, encoding="utf-8")
