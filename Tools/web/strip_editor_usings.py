"""Entfernt Editor-Imports aus Spielskripten, die einen Build ausserhalb des Editors verhindern.

Betroffen sind nur using-Zeilen ausserhalb von #if-Bloecken und ausserhalb von Editor- und Test-Ordnern.
"""
import pathlib
import re
import sys

USING = re.compile(rb"^\xef\xbb\xbf?\s*using\s+(UnityEditor|NUnit|Unity\.Android)\b[^;(]*;|^\s*using\s+(UnityEditor|NUnit|Unity\.Android)\b[^;(]*;")
SKIP = {"Editor", "Tests"}

for path in sorted(pathlib.Path(sys.argv[1]).rglob("*.cs")):
    if SKIP & set(path.parts):
        continue
    depth, kept, removed = 0, [], []
    for line in path.read_bytes().splitlines(keepends=True):
        word = line.strip()
        if word.startswith(b"#if"):
            depth += 1
        elif word.startswith(b"#endif"):
            depth -= 1
        if depth == 0 and USING.match(line):
            removed.append(word.decode("utf-8", "replace").lstrip("\ufeff"))
        else:
            kept.append(line)
    if removed:
        path.write_bytes(b"".join(kept))
        print(f"{path}: {', '.join(removed)}")
