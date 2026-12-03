Role: spec author
Commit: 315d6ef
Verdict: spec written

Repair round 3, text only. This covers lead decision 19 (`00-lead.md`) on auditor finding 4 (`28-auditor.md`). Decision 17 now covers the whole class. My prompt passed on the lead's decision and nothing else, so there was no suspected cause to set aside.

## thoenissen/Reihitsu#1785

Nothing to do.

## thoenissen/Reihitsu#1636

### Changed requirements

- RH5110-006 — *A declaration directly behind comment text or its own label on its line is not reported* — clarified (text only; what is reported is unchanged):
  - **Reported-side bullet.** It no longer claims SHARED-FIX-007 for every token in front. It now points to a new paragraph below the bullet list.
  - **New paragraph.** It claims SHARED-FIX-007 (*Shared line*) only under three conditions together:
    - the declaration is a member;
    - the token directly in front is the last token of another member of the same member list;
    - the line on which the declaration starts begins with a member of that list. This is defined as RH3202-002 defines it: the line's first token starts the line behind only whitespace and comments whose text starts on that line, and it is the first token of the declaration or of a member in front of it.
  - **The decision**, recorded per `sdd/policy.md`, *Code-fix coverage*: behind any other token, the fix keeps the declaration on its line and lays out the clauses and body from the first token's column (RH5110-003). Formatting the document then moves the declaration. The paragraph names every member found. It states why this is a decision: neither result is reported again, the two converge, and the input is rare.
  - **Why.** The SHARED-FIX-007 clause gains the same line condition. The *Why* also says why the fix does not break the line behind the other tokens: it would lay out the gap outside the declaration it formats, for a rare input, while its result already converges.
- Change doc `sdd/changes/2026-12/extension-block-layout.md`: only the *Decisions* paragraph that repeated the bullet (the sentence "A declaration directly behind another token on its line keeps the report …") is restated to match. The *What* bullet for RH5110-006 and the paragraph at the comment class do not repeat the claim, so they are unchanged.
- The rule page is unchanged, because what is reported did not change.

**Beyond finding 4: the line condition.** "The token in front ends a member" is not enough on its own. In `internal class O { private int _a; internal void M<T>() where T : class` the token in front is a field's `;`, yet the fix keeps `M` in place: the line begins with the type's header, and `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` only splits on a line that begins with a member. The same holds for a top-level statement in front of a local function: a global statement is a `MemberDeclarationSyntax`, but the fixed declaration is a local function, not a member. Without the line condition, the restated claim would again be false for these cells. So I wrote the condition in, inside the decision's scope. It names no new behavior.

### Examples for the tests

None new. No example was added or changed, and every cell the paragraph names was already the fix's behavior. If the lead wants the decision pinned, the cells are the ones listed under *Examples checked*. I wrote no test request, because the round is text only.

### Examples checked

All runs were on 315d6ef. Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sa29/` and `…/scratchpad/au28/`.

- **Splits the line (holds SHARED-FIX-007).** Auditor's `au28/rep`, re-run with `apply-fix.sh RH5110`: each cell gives `fixed (1 iteration)`, LF and CRLF. The cells are a field `;`, a delegate `;`, and the `}` of a type, an extension block, and a method. `au28/more` `b9_ctorinit` covers a constructor's `}`. My `sa29/enum` covers an enum's `}` on a line that begins with the enum: it is split, compiles, and gives `fixed (1 iteration)`.
- **In place (the decision).**
  - Auditor cells, re-run, each `fixed (1 iteration)`: `a3_stmt`, `a4_using`, `a11_filens`, `a5_extbrace`, `a6_case`, `b2_default`, `b6_casepattern`, `b7_lambdaline`, `b8_ifblock`.
  - New cells in `sa29`: a top-level statement in front of a local function (`top`), an assembly attribute list (`asm`), a namespace `{` (`nsbrace`), and a field `;` on a line that begins with a type header (`hdr`). Each gives `fixed (1 iteration)` with the declaration kept on its line. The fix results are in `sa29/res`, and `apply-fix.sh` on them gives 8 `no-diagnostic`.
  - `format.sh` was run twice on a copy, `sa29/resf`; the second run formatted 0 files. Every declaration ends on a line of its own, and `apply-fix.sh` on the copy gives 8 `no-diagnostic`. The auditor's `au28/fmt` gives 38 `no-diagnostic`.
- **Compiling.** `compile-fixture.sh`: `enum`, `asm`, `nsbrace`, and `hdr` compile. `top` gives only CS8805 (top-level statements in a library), which is expected for a top-level fixture; `apply-fix.sh` runs it as an executable.
- **Architecture tests.** `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions

_None._ Nothing visible changes. The spec now states the fix's existing results (decision 19).

### Internal choices

- **Line condition.** I added the "line begins with a member" condition (see above), restated inline rather than cited from RH3202-002, because an analyzer requirement ID is not a `Uses` row. The alternative was to claim "ends a member" only, which the `hdr` and `top` cells show is false.
- **Placement of the decision.** It is a paragraph after the condition's bullet list, not a longer bullet, so that the bullet keeps the shape of its two siblings.

### Follow-up candidates

_None._ Decision 19 keeps the class as it is today and drops it as a follow-up.
