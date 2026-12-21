Role: spec author
Commit: 9311f2b
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the worklist from `00-lead.md` (decisions 15 and 16) and `16-auditor.md` (#4, #5, the *Why* hint), which I worked from.

## Changed requirements

- RH5110-003 — The fix puts each constraint clause on its own line — clarified (no behavior change):
  - Finding #5: the tab paragraph's condition is now "the code … spans lines" instead of "has a later line that moves", and the unreachable "or none of its later lines moves" clause is dropped; the other side reads "where that code stands on one line". The tab in front of a later line still counts only for a later line that moves (SHARED-FIX-013's *Withholding*), unchanged.
  - *Why*: the sentence "the formatter replaces that tab with four spaces (FMT-TAB-001)" now says that the kept column counts the tab as one while the result shows it wider: replaced by four spaces in the whitespace of the code (FMT-TAB-001), kept inside a comment or literal (FMT-TAB-003), written back as written in front of the target's first token (FMT-PIPE-018). It also names a declaration that starts behind another member on its line. Uses gains FMT-PIPE-018 and FMT-TAB-003.
  - Finding #4: new example (no spec example decided these inputs before, only the statement): `B` (a tab between `int x;` and a declaration whose head spans lines), `D` (a tab in a comment in front of a method body's `{`), `E` (the same in front of a type body's `{`), all reported, no code fix offered. These are the auditor's fixtures `c`, `d`, `e` combined.

Change doc `sdd/changes/2026-12/async-arrow-join.md`:
- *Visible output changes* lead-in and the availability subsection (renamed *a tab on the line of the first token of kept code*, decisions 11, 12, and 15) now state the change for every kept part: offered for kept code on one line, withheld for kept code that spans lines, for the expression, the code in front of the first clause, and a body. Added the `B`/`D`/`E` input with `main`'s fix result as *Before* and "no code fix is offered" as *After*.
- The decision entry is renamed *A tab in front of kept code withholds the fix only where that code spans lines* and covers every kept part. The change doc never repeated the "none of its later lines moves" clause.
- No rule page change (a withheld fix in a corner case).

## Examples for the tests

RH5110-003: the new `B`/`D`/`E` example (fixtures `c`, `d`/`e`). The test implementer pins at least one head cell and one body cell, as decision 15 says.

## Examples checked

- RH5110-003 new example (`/tmp/sa17/fx/example.cs`): `apply-fix.sh --diagnostics-only RH5110` gives 3 diagnostics at the three marked `where` tokens (4,27), (6,17), and (14,12), under LF and CRLF. `apply-fix.sh RH5110` on head gives `no-fix-offered` under LF and CRLF. `compile-fixture.sh` compiles it.
- Change doc *Before*: `apply-fix.sh RH5110` from a temporary worktree of `origin/main` (82ad10a) gives `fixed` under LF and CRLF, and the diff equals the doc's *Before* block. The worktree has since been removed.
- `scripts/test.sh --project architecture` passes 331 of 331. The first run failed on the missing `Uses` rows FMT-TAB-003 and FMT-PIPE-018, which I then added.

## Output questions

_None._ Withholding the fix for this rare class is decision 15.

## Internal choices

- I added the `B`/`D`/`E` example to the spec rather than to the change doc only. The spec had no example for a tab on the first token's line of a head or a body part, and FC-002 asks for an example on each side. The alternative was to rely on the statement alone.

## Follow-up candidates

_None new._
