"""Groups the gap differences of the TriviaFree harness into named classes.

Usage: python3 -I classify.py <out-dir> [--examples N]
Each class is marked GAP (the trivia-free result is not a canonical layout) or AUTHORED (B is a plausible layout that
differs only because A keeps a choice the author made and the formatter keeps). AUTHORED occurrences whose B line exceeds
LONG characters are counted separately: the formatter has no width-based wrap decision.
"""
import collections
import json
import pathlib
import sys

LONG = 150
TYPE_DECLS = {"ClassDeclaration", "StructDeclaration", "RecordDeclaration", "RecordStructDeclaration", "InterfaceDeclaration"}
BINARY = {"LogicalAndExpression", "LogicalOrExpression", "CoalesceExpression", "BitwiseOrExpression", "BitwiseAndExpression",
          "EqualsExpression", "NotEqualsExpression", "AddExpression", "SubtractExpression", "MultiplyExpression",
          "DivideExpression", "IsPatternExpression"}
INITIALIZERS = {"CollectionExpression", "ArrayInitializerExpression", "ObjectInitializerExpression",
                "CollectionInitializerExpression", "AnonymousObjectCreationExpression", "ImplicitArrayCreationExpression"}


def classify(d):
    t, lca, left, right = d["type"], d["lca"], d["left"], d["right"]
    if t == "space":
        if lca == "PropertyPatternClause":
            return "GAP", "space missing behind `{` of a property pattern (`{Prop: x }`)"
        if lca == "ArrayInitializerExpression":
            return "GAP", "space missing behind `{` of a one-line array initializer (`{0xFF, 0xFE }`)"
        if right in ("TupleType", "NullableType") and left.startswith("'"):
            return "GAP", "space missing between a modifier and a tuple return type (`static(int A, int B) M()`)"
        if right == "'switch'":
            return "GAP", "space missing in front of `switch` behind `)`/`]` (`M()switch`)"
        if lca == "CatchFilterClause":
            return "GAP", "space missing between catch filter `when` and `(`"
        if lca == "RangeExpression":
            return "GAP", "range operator `..` keeps the separator of the input (`[.. 1024]`)"
        if lca == "CompilationUnit":
            return "GAP", "using directive and assembly attribute joined on one line"
        return "GAP", f"other spacing: {lca} {left} -> {right}"
    if t in ("blank-missing", "blank-extra"):
        if lca in TYPE_DECLS:
            if d.get("lMulti") or d.get("rMulti"):
                return "GAP", "blank line between members not inserted (a multi-line member)"
            return "AUTHORED", "blank line between single-line members (fields, auto-properties)"
        if lca == "CompilationUnit":
            return "GAP", "blank line between using directives and namespace / first declaration not inserted"
        if lca in ("FileScopedNamespaceDeclaration", "NamespaceDeclaration"):
            return "GAP", "blank line behind the namespace declaration / between top-level types not inserted"
        if lca == "Block":
            return "AUTHORED", "blank line between statements of one kind (author's grouping)"
        if lca in ("SwitchStatement", "SwitchSection"):
            return "AUTHORED", "blank line between switch sections"
        if lca == "SwitchExpression":
            return "AUTHORED", "blank line between switch-expression arms"
        return "AUTHORED", f"other blank line: {lca}"
    if t == "break-missing":
        if lca == "EnumDeclaration":
            return "GAP", "enum members not placed one per line"
        if lca == "CompilationUnit":
            return "GAP", "using directive and assembly attribute joined on one line"
        if lca == "UsingStatement":
            return "GAP", "stacked `using (...)` statement stays on the line of the previous header"
        if lca in ("SimpleMemberAccessExpression", "ConditionalAccessExpression"):
            return "AUTHORED", "member-access / invocation chain not wrapped"
        if lca in ("ArgumentList", "BracketedArgumentList", "TupleExpression"):
            return "AUTHORED", "argument list not wrapped"
        if lca in ("ParameterList", "BracketedParameterList"):
            return "AUTHORED", "parameter list not wrapped"
        if lca in ("LogicalAndExpression", "LogicalOrExpression"):
            return "AUTHORED", "`&&` / `||` chain not wrapped"
        if lca in BINARY:
            return "AUTHORED", "other binary operator not wrapped (`??`, `|`, `==`, `+`, ...)"
        if lca == "ConditionalExpression":
            return "AUTHORED", "conditional `? :` not wrapped"
        if lca in ("OrPattern", "AndPattern"):
            return "AUTHORED", "pattern combinator (`or`/`and`) chain not wrapped"
        if lca in INITIALIZERS:
            return "AUTHORED", "collection expression / initializer kept on one line"
        if lca in ("PropertyPatternClause", "RecursivePattern", "Subpattern"):
            return "AUTHORED", "property pattern kept on one line"
        if lca == "BaseList":
            return "AUTHORED", "base list not wrapped"
        return "AUTHORED", f"other wrap not made: {lca}"
    if t == "break-extra":
        return "GAP", f"line break inserted that A does not have: {lca}"
    if t == "indent":
        if lca in INITIALIZERS or lca in ("ObjectCreationExpression",):
            return "CONSEQUENCE", "indentation of initializer / anonymous object differs (follows from an unwrapped chain or argument)"
        return "CONSEQUENCE", "indentation differs (follows from a wrap made in A only)"
    return "OTHER", t


def main():
    out = pathlib.Path(sys.argv[1])
    n_examples = int(sys.argv[sys.argv.index("--examples") + 1]) if "--examples" in sys.argv else 0
    occ = collections.Counter()
    long_occ = collections.Counter()
    files = collections.defaultdict(set)
    kinds = {}
    examples = collections.defaultdict(list)
    per_file_kinds = {}
    records = []
    for p in sorted(out.glob("*.jsonl")):
        for line in p.open(encoding="utf-8"):
            r = json.loads(line)
            records.append(r)
            fk = set()
            for d in r.get("diffs", []):
                kind, name = classify(d)
                kinds[name] = kind
                occ[name] += 1
                files[name].add((r["corpus"], r["file"]))
                fk.add(kind)
                if kind == "AUTHORED" and d["bLineLength"] > LONG:
                    long_occ[name] += 1
                examples[name].append((len(d["exM"]), r["corpus"], r["file"], d))
            per_file_kinds[(r["corpus"], r["file"])] = fk
    # pass rates
    for corpus in ("reihitsu", "scruffy", None):
        rs = [r for r in records if corpus is None or r["corpus"] == corpus]
        el = [r for r in rs if r["status"] in ("pass", "diff") or r["status"].startswith(("A-", "B-", "minify"))]
        strict = sum(r["status"] == "pass" for r in el)
        no_gap = sum(r["status"] in ("pass", "diff") and "GAP" not in per_file_kinds[(r["corpus"], r["file"])] for r in el)
        no_gap_no_long = sum(r["status"] in ("pass", "diff") and "GAP" not in per_file_kinds[(r["corpus"], r["file"])]
                             and r.get("bLinesOver150", 0) <= r.get("aLinesOver150", 0) for r in el)
        print(f"{corpus or 'ALL'}: files={len(rs)} eligible={len(el)} strict-pass={strict} ({100*strict/len(el):.1f}%) "
              f"no-GAP-class={no_gap} ({100*no_gap/len(el):.1f}%) no-GAP-and-no-new-long-lines={no_gap_no_long} ({100*no_gap_no_long/len(el):.1f}%)")
        st = collections.Counter(r["status"] for r in rs)
        print("   statuses:", dict(st), "regions removed:", sum(1 for r in rs if r.get("regionsRemoved")))
        if any("bLines" in r for r in el):
            print("   lines A/B:", sum(r.get("aLines", 0) for r in el), sum(r.get("bLines", 0) for r in el),
                  " lines >150 A/B:", sum(r.get("aLinesOver150", 0) for r in el), sum(r.get("bLinesOver150", 0) for r in el),
                  " max B line:", max(r.get("bMaxLine", 0) for r in el))
    print()
    print(f"{'kind':12s} {'occ':>6s} {'files':>5s} {'B>150':>6s}  class")
    for name, n in occ.most_common():
        print(f"{kinds[name]:12s} {n:6d} {len(files[name]):5d} {long_occ[name]:6d}  {name}")
    if n_examples:
        for name, n in occ.most_common():
            ex = sorted(examples[name], key=lambda x: x[0])
            # prefer short but non-trivial fragments
            ex = [e for e in ex if e[0] >= 25] or ex
            print(f"\n##### {name}")
            for _, corpus, f, d in ex[:n_examples]:
                print(f"--- {corpus}:{f} (A line {d['aLine']}, B line {d['bLine']})")
                print("M:", d["exM"])
                print("B:", d["exB"])
                print("A:", d["exA"])


if __name__ == "__main__":
    main()
