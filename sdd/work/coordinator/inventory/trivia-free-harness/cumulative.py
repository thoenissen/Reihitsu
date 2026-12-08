"""What-if pass rates: a file passes when every class of its differences is in the fixed set. Usage: python3 -I cumulative.py <out-dir>"""
import json, pathlib, sys, collections
sys.path.insert(0, str(pathlib.Path(__file__).parent))
from classify import classify
recs = [json.loads(l) for p in sorted(pathlib.Path(sys.argv[1]).glob("*.jsonl")) for l in p.open(encoding="utf-8")]
el = [r for r in recs if r["status"] in ("pass", "diff")]
sets = [(r["corpus"], {classify(d)[1] for d in r.get("diffs", [])}, {classify(d)[0] for d in r.get("diffs", [])}) for r in el]
steps = [
    ("blank lines using/namespace/top-level", lambda n: n.startswith("blank line between using") or n.startswith("blank line behind the namespace")),
    ("+ blank line between multi-line members", lambda n: n.startswith("blank line between members")),
    ("+ spacing defects, enum, using/attribute, stacked using", lambda n: n.startswith(("space missing", "range operator", "enum members", "using directive and", "stacked"))),
    ("+ every AUTHORED/CONSEQUENCE class accepted", lambda n: True),
]
fixed = []
for label, pred in steps:
    fixed.append(pred)
    for corpus in ("reihitsu", "scruffy", None):
        sel = [s for c, s, k in sets if corpus is None or c == corpus]
        ok = sum(all(any(p(n) for p in fixed) for n in s) for s in sel)
        print(f"{label:60s} {corpus or 'ALL':8s} {ok:5d}/{len(sel)} {100*ok/len(sel):5.1f}%")
# files with only AUTHORED/CONSEQUENCE after gaps fixed: how many have no wrap-type difference at all
sel = [s for c, s, k in sets]
only_blank = sum(all(n.startswith("blank") or n.startswith("space") or n.startswith("range") or n.startswith("enum") or n.startswith("using directive") or n.startswith("stacked") for n in s) for s in sel)
print("files whose differences are all blank-line/spacing/enum classes (no wrap/indent difference):", only_blank, "/", len(sel))
