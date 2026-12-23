Role: spec author
Commit: 0498c56
Verdict: spec written (amendment of the draft for rows 8 to 11 of *Decisions taken*; change doc still `Status: Draft`); no new output question; the three open ones of `00-lead.md` stay open and are decided nowhere in the draft

This handover holds only what the amendment changes; `02-spec-author.md` stays valid for the rest. "Main" is this branch, whose `src/` is unchanged. "The prototype" is the throwaway clone of `02-spec-author.md`, whose list-element fact was corrected for this amendment; it is no source of expected values.

## thoenissen/Reihitsu#1097

### Changed requirements

- SHARED-COMMENT-009 — Inside a region, a comment before an anchored link of a chain stays valid — changed further: which dots of a dotted name are links

### Visible output changes added to the change doc, section 1

| Change | Follows |
|---|---|
| New report: `a?[0] /*c*/ .B()` | #1097: an element access is no link |
| No longer reported: `System.Math /*c*/ .Abs(1)` | #1097: any link anchors, and the rules read only the syntax |
| Unchanged, shown as neighbours: `System /*c*/ .Math.Abs(1)`, `new System.Text /*c*/ .StringBuilder()`, `typeof(System.Text /*c*/ .StringBuilder)` reported | #1097: a comment before the first link is reported; SHARED-COMMENT-004 for the type names |

### Where each open answer changes the draft

**A dotted name in a pattern** (`03-skeptic.md`, question 1). The draft decides a dotted name only in an expression outside a pattern and where only a type can stand.

| Place | Under A | Under B |
|---|---|---|
| SHARED-COMMENT-009, bullet "The dots of a dotted name …" | drop "outside a pattern", add a name in a pattern to the positions without links, drop the last sentence | name the positions the parser reads as a chain (behind `not`, `and`, `or`) as links and the one behind `is` as none, drop the last sentence |
| SHARED-COMMENT-009, last sentence of `Why:`, and the example for dotted names | add the reason and the three inputs, all reported | add the reason and the three inputs, only the one behind `is` reported |
| Change doc, *What*, first paragraph ("in an expression outside a pattern") | as the bullet | as the bullet |
| Change doc, section 1 | add the inputs to the neighbours that keep their verdict | add the inputs behind `not` and `or` to the comments no longer reported, the one behind `is` to the neighbours |
| Change doc, *The anchor of a chain* | record the answer | record the answer |

**The rule page of RH5049** (`02-spec-author.md`). The draft holds A. Under B: revert `documentation/rules/RH5049.md` and drop section 7 of the change doc. Under both, record the answer in *`is` and `as`*.

### Examples for the tests

SHARED-COMMENT-009, the new example for dotted names, besides those of `02-spec-author.md`; section 1 of the change doc for `a?[0] /*c*/ .B()`.

### Examples checked

- SHARED-COMMENT-005, -006, -007, -009, RH5049-001, and sections 1 to 4 of the change doc: `apply-fix.sh --diagnostics-only` with RH5038 and RH5049, LF and CRLF. Every *before* block matches main and every *after* block and requirement example the prototype, for the rule each block marks. Behind `is` and `??`, RH5049 also reports comments that a block for RH5038 marks for RH5038 only (section 4, and the second example of SHARED-COMMENT-006).
- `compile-fixture.sh`: all compile, apart from the two blocks with `->`, which are parsed only (`CS9401`, no `/unsafe` switch).

### Output questions

No new one.

### Internal choices

- A name in a type position is named by its cause, "where the syntax takes only a type". Alternative: a list of the positions.
- `::` is no link operator, so `global::System` is a root. Alternative: leave it unsaid; the verdicts are the same.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Changed requirements

- FMT-BREAK-046 — An array initializer stands on one line or puts its braces on lines of their own — changed (title too): it owns the join of the opening brace inside a list element
- FMT-BREAK-015 — Wraps inside a list element are joined — changed further: a property pattern is judged on the lines as written; an array initializer's brace is left to FMT-BREAK-046
- FMT-BREAK-063 — A line break a join removes counts by the construct around it — changed: names the new join
- FMT-PIPE-024 — Node-level input facts are plain values — changed: row *List element*, the line-break bullet, one new example
- FMT-INDENT-013 — A line inside a list element aligns with the element — clarified: which tokens a construct holds, one new example; no output changes

`sdd/formatter-architecture.md`, row `LineBreakPhase`, names the joined brace of a one-line array initializer.

### Visible output changes added to the change doc

| Change | Section | Follows |
|---|---|---|
| `}⏎switch` becomes `} switch`, also behind another switch expression | 5 | 4A |
| `Use(new object[]⏎{ Get(⏎a) }, b)` becomes `Use(new object[] { Get(a) }, b)` in one pass | 5 | 4A with FMT-BREAK-046, FMT-BREAK-063, FMT-PIPE-004 |
| A joined line over the maximum length is wrapped by width | 5 | 4A, then the unchanged wrap by width |
| The RH5206, RH5302, and RH5308 fixes join such line breaks in the node they format | 6 | 4A; RH5206-003 |

### Where the open answer changes the draft

**A multi-line string in front of `switch`** (`03-skeptic.md`, question 2). FMT-BREAK-015 still lists "multi-line literals" among the gaps it does not join, as on main, and does not say whether that covers the gap behind one.

| Place | Under A | Under B |
|---|---|---|
| FMT-BREAK-015, first paragraph, "multi-line literals" | "the gap in front of a multi-line literal, and the line breaks inside it" | "the gaps in front of and behind a multi-line literal" |
| FMT-BREAK-015, bullet "Between the first token and the opening delimiter" | add the `switch` behind such a string, and the input as an example | name the exception, and the input as an example that stays |
| Change doc, section 5 | add the input with its output | add it to the list behind "These stay as they are" |
| Change doc, *What a construct owns*, last item | record the answer | record the answer |

### Examples for the tests

FMT-BREAK-046 (new example), FMT-PIPE-024 (new example), FMT-INDENT-013 (new example, today's output), besides those of `02-spec-author.md`; sections 5 and 6 of the change doc, for the fixes with RH5206, RH5302, and RH5308 as well.

### Examples checked

- FMT-BREAK-015: `format.sh` on the prototype gives the shown outputs, a second run changes nothing. All compile but the requirement's older example (`CS0103` for `Foo`, `Bar`, `a`, `b`, `c`).
- FMT-BREAK-046, new example, and the array initializer in section 5: the prototype does not give this output in one pass, which is the first defect of `03-skeptic.md`. Checked instead on main and on the prototype, with the brace of the first statements written on the line: both give the shown output, and it is stable on both. No run confirms the one-pass result; the tests have to.
- FMT-PIPE-024, new example, and section 6 with RH5206: `apply-fix.sh RH5206` on the prototype gives the shown output; *before* is main's. In a list element, formatting the document gives the same lines. Compiles.
- Section 6 with RH5302 and RH5308: both fixes run one after the other on the input give *before* on main and *after* on the prototype. Compiles.
- FMT-INDENT-013, new example: main and the prototype give the shown output; compiles.
- Section 5, `} switch` and the long line: *before* on main, *after* on the prototype, stable; compiles.
- `apply-fix.sh` for RH5108, RH5205, RH5206, RH5301, RH5302, RH5303, RH5305, and RH5308 on the examples of their own specs, main against the corrected prototype: identical, so none is stale.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed. Afterwards, two phrases of the change doc's prose changed; no ID, heading, or `Uses` row did.

### Output questions

No new one.

### Internal choices

- FMT-BREAK-046 states the joined brace and FMT-BREAK-015 refers to it, so one requirement owns the gap. Alternative: state it in FMT-BREAK-015 with a condition on later joins, against row 8.
- FMT-PIPE-024 decides the fact for the root's first token, and the root's own construct decides the lines inside the root. Alternative: keep the list of constructs in the row, a second statement of the boundary.
- RH5206-003 stays as it is; the example stands in FMT-PIPE-024 and the change doc. Alternative: repeat it in RH5206.
- FMT-INDENT-013 states its boundary as every token of the construct's syntax, with the collection expression as the one exception. Alternative: a list of first tokens per construct.

### Notes for the later roles

- For a line inside a node-level root, the root's own delimiters have to count. The prototype first left the root out of the search and joined the first arm onto the `{` (`switch {_ => 1`), and the RH5206 fix then made no progress. The new FMT-PIPE-024 example covers it.

### Follow-up candidates

None beyond the one in `03-skeptic.md`.
