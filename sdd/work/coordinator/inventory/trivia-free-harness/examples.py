"""Print examples for gap-difference keys. Usage: python3 -I examples.py <out-dir> <substring-of-raw-key> [n] [--short]"""
import json, pathlib, sys, random
out, needle = sys.argv[1], sys.argv[2]
n = int(sys.argv[3]) if len(sys.argv) > 3 and sys.argv[3].isdigit() else 3
short = "--short" in sys.argv
items = []
for p in sorted(pathlib.Path(out).glob("*.jsonl")):
    for line in p.open(encoding="utf-8"):
        r = json.loads(line)
        for d in r.get("diffs", []):
            k = f"{d['type']} | {d['lca']} | {d['left']} -> {d['right']}"
            if needle in k:
                items.append((r["corpus"], r["file"], k, d))
random.seed(1)
items.sort(key=lambda x: len(x[3]["exM"]))
pick = items[:n] if short else random.sample(items, min(n, len(items)))
for corpus, f, k, d in pick:
    print(f"=== {k}  [{corpus}:{f} A:{d['aLine']} B:{d['bLine']} bLineLen={d['bLineLength']} aLineLen={d['aLineLength']}]")
    print("M:", d["exM"])
    print("B:\n" + d["exB"])
    print("A:\n" + d["exA"])
