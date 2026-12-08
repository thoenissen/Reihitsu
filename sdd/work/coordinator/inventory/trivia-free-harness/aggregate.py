"""Aggregates the per-file JSONL records of the TriviaFree harness.

Usage: python3 -I aggregate.py <out-dir> [--key raw|class] [--top N]
Prints status counts per corpus and the most frequent gap-difference keys.
"""
import collections
import json
import pathlib
import sys

MEMBERS = {
    "FieldDeclaration", "PropertyDeclaration", "MethodDeclaration", "ConstructorDeclaration", "EventFieldDeclaration",
    "EventDeclaration", "IndexerDeclaration", "OperatorDeclaration", "ConversionOperatorDeclaration", "DestructorDeclaration",
    "ClassDeclaration", "StructDeclaration", "RecordDeclaration", "RecordStructDeclaration", "InterfaceDeclaration",
    "EnumDeclaration", "DelegateDeclaration",
}
TYPES = {"ClassDeclaration", "StructDeclaration", "RecordDeclaration", "RecordStructDeclaration", "InterfaceDeclaration"}


def norm(kind):
    if kind.endswith("Statement") and kind not in ("LocalFunctionStatement",):
        return "Stmt"
    if kind in MEMBERS:
        return "Member"
    if kind.startswith("'"):
        return kind
    return kind


def key_of(d, mode):
    if mode == "raw":
        return f"{d['type']} | {d['lca']} | {d['left']} -> {d['right']}"
    return f"{d['type']} | {norm(d['lca'])} | {norm(d['left'])} -> {norm(d['right'])}"


def load(out_dir):
    records = []
    for path in sorted(pathlib.Path(out_dir).glob("*.jsonl")):
        for line in path.open(encoding="utf-8"):
            records.append(json.loads(line))
    return records


def main():
    out_dir = sys.argv[1]
    mode = "class"
    top = 80
    args = sys.argv[2:]
    if "--key" in args:
        mode = args[args.index("--key") + 1]
    if "--top" in args:
        top = int(args[args.index("--top") + 1])
    records = load(out_dir)
    by_corpus = collections.defaultdict(collections.Counter)
    for r in records:
        by_corpus[r["corpus"]][r["status"]] += 1
        by_corpus["ALL"][r["status"]] += 1
    for corpus, counter in by_corpus.items():
        eligible = sum(v for k, v in counter.items() if not k.startswith("skipped") and k != "excluded-directives")
        print(corpus, dict(counter), "eligible", eligible, "pass", counter["pass"], f"{100 * counter['pass'] / max(eligible, 1):.1f}%")
    occ = collections.Counter()
    files = collections.defaultdict(set)
    for r in records:
        for d in r.get("diffs", []):
            k = key_of(d, mode)
            occ[k] += 1
            files[k].add((r["corpus"], r["file"]))
    print("types:", collections.Counter(d["type"] for r in records for d in r.get("diffs", [])))
    for k, n in occ.most_common(top):
        print(f"{n:6d} {len(files[k]):5d}  {k}")


if __name__ == "__main__":
    main()
