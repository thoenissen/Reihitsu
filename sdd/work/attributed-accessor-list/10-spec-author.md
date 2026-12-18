Role: spec author
Commit: 6713546
Verdict: #1552: spec written (no change); #2059: spec written, change doc written

Repair round 1. I carried out decision 12 of `00-lead.md`, which resolves finding #1 of `09-auditor.md`. My prompt contained no intended fix, suspected cause, or hoped-for verdict beyond that recorded decision. The change doc stays `Status: Accepted`.

## thoenissen/Reihitsu#1552

### Changed requirements
_None._ This repair does not touch the initializer bullet of FMT-BREAK-024 or the cells of the change doc that come from #1552.

### Examples for the tests
_None new._

### Examples checked
_None new._

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Changed requirements
- FMT-BREAK-024 (Simple auto-property accessor lists are on one line), clarified. These are the two bullets under the second sentence, in `sdd/specs/formatter/line-breaks-attributes-accessors.md`.
  - *A line break the phase joins does not count* now covers a line break the phase joins in front of the list or inside it. It adds FMT-BREAK-041 (an accessor's modifier, `private⏎set;`) and FMT-BREAK-019/-061 (a member access in a parameter's default value or in an attribute's argument). It also gives a second example: `int P { [A(int.⏎MaxValue)] get; set; }` becomes `int P { [A(int.MaxValue)] get; set; }`.
  - *A line break the phase keeps counts* is now stated by its cause: any line break the phase keeps, from the first token judged through the list's closing brace, in front of the list or inside it. The examples are:
    - a comment;
    - a kept wrap in front of the list (FMT-BREAK-012/-058) or in an accessor attribute's argument (`[A(1⏎+ 2)]`, FMT-BREAK-017);
    - a line break the phase does not join for an attributed list. That is one directly in front of `{`, or one between the list's braces, its accessors, and their attribute lists (`int S { [A]⏎get; set; }`, `int W⏎{⏎[A] get; set;⏎}`).
  - The false claim is removed. It said a line break inside the list is never joined.
- Change doc `sdd/changes/2026-12/attributed-accessor-list.md`:
  - *What*, second bullet: a new paragraph covers the inside-list join. The chain join (`int P { [A(int.⏎MaxValue)] get; set; }`) changes. The earlier joins (FMT-BREAK-041 `private⏎set;`, `typeof(System.⏎String)`) already kept the list on the line.
  - *What stays*: reworded to "a line break the phase keeps, in front of the list or inside it", with the same examples as the spec.
  - *Decisions*, 2A paragraph: the inside-list join is recorded as an answered pattern of 2A, with the reason "only a line break the phase keeps counts; the same declaration written without it keeps its list on its line". The paragraph also says that RH5530 still reports the as-written input (SHARED-ATTR-006), as it does for head joins.
  - *Visible output changes*: new subsection *Formatter — a line break the phase joins inside the list*, placed before *Analyzer diagnostics*. Its *after* is HEAD output, as the subsection states.

### Examples for the tests
The change doc's new subsection *Formatter — a line break the phase joins inside the list* (FMT-BREAK-024). Its members are:
- `P`: property, chain join with a trailing dot. This is the changed cell.
- `Q`: second accessor, leading-dot chain join, with an initializer. Changed.
- the indexer `this[int a]`: chain join. Changed.
- `R`: `typeof(System.⏎String)`, joined before the layout. Unchanged, on the line.
- `S`: `[A]⏎get;`, kept. Unchanged, laid out.
- `T`: `[A(1⏎+ 2)]`, kept. Unchanged, laid out.

This matches decision 12's request: a chain-joined property and indexer, plus one cell joined before the layout. `S` and `T` are the kept sides (FC-003). The second example in the FMT-BREAK-024 bullet is the same as `P`.

### Examples checked
- Input `/tmp/sa10/d/in/d.cs`. `scripts/format.sh` at HEAD 6713546 gives the doc's *After* exactly (apart from the final newline). A second pass leaves it unchanged. Under CRLF the output is the same.
- `scripts/format.sh` on a worktree of main 42be213 gives the doc's *Before* exactly.
- `scripts/compile-fixture.sh` compiles the input and the output once `AAttribute` with constructors `()`, `(int)` and `(System.Type)` is appended. As written in the doc, they parse only, because `A` is undeclared (CS0246).
- `scripts/apply-fix.sh --diagnostics-only RH5530` on the input reports 6 diagnostics under LF and CRLF, one on each attributed member except `S`. That includes `R`, which the formatter also keeps on the line, so the analyzer judges as written. On the output it reports 0. RH5531 reports 0 on the output.
- The auditor's wider member set (`/tmp/sa10/in/c.cs`: P1, P2, Q9, indexer, Q14 `return:`, Q16, R1, R2, R3, R5, R6) matches 09-auditor.md on both HEAD and main.
- `scripts/test.sh --project architecture`: 302 passed.

### Output questions
_None._ Decision 12 recorded the case as an answered pattern of 2A.

### Internal choices
- **The kept side, stated by cause.** I described it as "a line break the phase keeps", with a list given only as explanation (role step 6). The alternative was to enumerate the joined kinds inside the list, which would miss members.
- **Requirement IDs for the inside-list joins.** I cited FMT-BREAK-041 for the accessor modifier. The `typeof(System.⏎String)` join is described in the change doc without an ID, because its requirement (a continuation or list-element join) did not need to be pinned down for the text.

### Follow-up candidates
_None._ RH5530's fix converges by moving `get` down, which the formatter then lays out. That is the same as-written split SHARED-ATTR-006 already accepts, and decision 12 keeps it.

## Whole run
- Files changed: `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/changes/2026-12/attributed-accessor-list.md`, and this handover.
- No rule page changed. No requirement ID was added, and no `Uses` row or code owner changed.
- Fixtures are under `/tmp/sa10/`, outside the repository. The temporary main worktree is at `/tmp/sa10/main`, and I remove it before handing back.
