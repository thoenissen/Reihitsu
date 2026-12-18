Role: spec author
Commit: 75add35
Verdict: text written

Scope of this pass: `00-lead.md` *Decisions taken* row 14 — bring `sdd/formatter-architecture.md` in line with the accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md` and the spec diff (`git diff origin/main...HEAD -- sdd/specs`). No spec, change doc, rule page, code, or test changed. The prompt carried no intended fix or verdict beyond the task itself.

## thoenissen/Reihitsu#1549

### Changed requirements
_None._ `sdd/formatter-architecture.md`, `LineBreakPhase` row: the list of joins now names the join of a line break behind an attribute list's `[`, around its target's `:`, and in front of its `]`, on every owner (FMT-BREAK-068). The row's mechanism column already names `ContinuationJoinRewriter`, which holds the join (`IsJoinedAttributeListGap`), so it is unchanged.

### Examples for the tests
_None._

### Examples checked
_None_ — the edit adds no example.

### Output questions
_None._

### Internal choices
- FMT-BREAK-068 is added to the `LineBreakPhase` row as its own item behind the designation join, rather than folded into "the join of wraps inside … attribute- … list elements": that phrase covers gaps between and inside elements, which FMT-BREAK-068 explicitly leaves alone.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Changed requirements
_None._ `sdd/formatter-architecture.md`, `StructuralTransformPhase` row: the merged lists now read "on parameters, type parameters, and a parenthesized lambda (its own lists, in front of its parameter list, whatever their target), and of `param:`/`typevar:` lists on any non-accessor owner", matching FMT-STRUCT-029 and FMT-STRUCT-028 as changed. The mechanism column (`AttributeListShapeUtilities.SplitAttributeLists`/`MergeAttributeLists`/`UsesMergedListShape`) is still accurate and unchanged.

### Examples for the tests
_None._

### Examples checked
_None._

### Output questions
_None._

### Internal choices
- The `LineBreakPhase` row's "the placement of every attribute list" already covers a lambda's own lists staying on its line (FMT-BREAK-027), so I left it unchanged. The deleted FMT-BREAK-014/FMT-BREAK-062 lambda exception machinery in `LineBreakListRewriter` was never named in the document. A search of the whole file for `lambda`, `attribute`, `annotation`, `merge`, `LineBreakListRewriter`, and `AttributeTargetFormatting` found no other stale statement.

### Follow-up candidates
_None._

## Checks

- Not run: `scripts/test.sh --project architecture`. The lead's prompt forbids a build while the test implementer builds in the same tree. The edit adds no requirement-ID reference to a spec, no `Uses` row, and no code owner. It adds one ID mention (FMT-BREAK-068) to `sdd/formatter-architecture.md`, and that ID exists in `sdd/specs/requirement-ids.txt`.
