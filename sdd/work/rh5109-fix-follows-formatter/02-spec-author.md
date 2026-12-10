Role: spec author
Commit: 2a99c94 (statements derived from it; this draft is committed on top)
Verdict: change doc written

## Changed requirements

- RH5109-003 — The fix lays out the parameter list — changed. It was "The fix puts every parameter on its own line". It is rewritten on the maintainer's answer A and modelled on RH5102-003: the list is the construct and its parameters are the parts (SHARED-FIX-013, FMT-PIPE-035), the joins inside a parameter are made, and the list is judged after them. One line or one parameter per line. A parameter that spans lines moves as one piece, and one that cannot keep its lines is laid out as the formatter does.
- RH5109-004 — A comment or directive in the parameter list withholds the fix — clarified. Only `Why:` is reworded, because the fix no longer rebuilds text. The normative sentence is unchanged.
- RH5109 header — the intro sentence is reworded, and the `Uses` row now lists FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-015, FMT-BREAK-016, FMT-BREAK-061, FMT-BREAK-062, FMT-INDENT-012, FMT-PIPE-035, SHARED-DIAG-008, SHARED-FIX-013.
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — changed (one phrase). The shape bullet names "an argument list or a parameter list (FMT-BREAK-012, FMT-BREAK-013)", so the layout-only mode decides a parameter list's one-line-or-one-per-line shape on the parts as kept.
- Change doc: `sdd/changes/2026-12/rh5109-fix-follows-formatter.md`, Status Draft.
- No new requirement IDs, so the ledger is unchanged. `sdd/specs/README.md` is unchanged because the code owners did not change.
- Rule page `documentation/rules/RH5109.md` left alone. Its example and its "one-parameter-per-line form" are the normal case, which does not change; the changed results are corner cases (role file step 4).

## Examples for the tests

RH5109-003: all six blocks:
- the basic `M`/`N`;
- the joins `P`, `Q`, `R`, `S`, `T`;
- the type argument list `M` and the attribute list `N`;
- the multi-line parameter `M` (`1+2`), `N` and `O` (moves as one piece, `O` exactly at the boundary column);
- the other side `M` (laid out as the formatter does).

The change doc's case 5 (raw string literal default) and case 6 (tab withholding, SHARED-FIX-013) follow the shared requirements and may be tested too.

FMT-PIPE-035: the phrase change has no example of its own. It is exercised through the RH5109-003 examples.

## Examples checked

Fixtures are under `/tmp/rh5109/s/{in,out}` and `/tmp/rh5109/d/out`. The change is not built, so every "after" is derived.
- RH5109-003 inputs (`in/e2.cs` joins, `in/e3.cs` type argument and attribute list, `in/e4.cs` multi-line parameters, `in/e5.cs` other side): `scripts/compile-fixture.sh` compiles all 4. `scripts/apply-fix.sh --diagnostics-only RH5109` reports 11 lists per ending, every marked span.
- RH5109-003 outputs (`out/e2..e5.cs`, `/tmp/rh5109/d/out/d.cs`): all compile, and `--diagnostics-only RH5109` reports nothing.
- `scripts/format.sh` on the inputs gives exactly the outputs of e2, e3, e5 for the lists. The only differences are outside the examples: the final newline, and `class AAttribute : Attribute;` for the empty class.
- `scripts/apply-fix.sh RH5109` on e4 (today's fix) matches the "after" for the unchanged part (`M`, `1+2`). It gives the change doc's "before" for `N` and `O`.
- The basic `M`/`N` block is unchanged from the previous RH5109-003 and matches today's fix.
- The change doc's "before" blocks are the real `apply-fix.sh RH5109` output, LF and CRLF alike (fixtures `/tmp/rh5109/q/in`, `/tmp/rh5109/n/in`). Its case 5 "after" equals the formatter's output for that list.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None new._ One point the lead must see: in `01-spec-author.md`, option A's `O` block showed `2` in column 19. Under the answered rule (the later line moves with the parameter), the input with `2` in column 22 gives column 15, a shift of seven to the left. The answer's reason gives exactly one output, so I treat it as covered by the answered pattern and recorded it in the change doc's Decisions. The spec examples use inputs whose result reads plainly: `2` aligned under `1`, and `2` landing exactly in the column of `void`. If you judge the miscounted column material to the maintainer's choice, re-ask with the corrected block.

## Internal choices

- I treat these shapes as following the answered pattern, each decided by SHARED-FIX-013 and FMT-PIPE-035 as for RH5102. All are listed in the change doc so they can be accepted:
  - the type-name join, the gap behind `=`, and `nameof(K⏎)`, which the issue names;
  - the attribute-list join (FMT-BREAK-062);
  - a part that cannot keep its lines (cases 4 and 5);
  - the tab withholding (case 6), a rare class under `maintainer.md`, which goes in the PR's Review notes.

  Alternative: ask each separately.
- RH5109-003 is changed in place, keeping its ID. Alternative: retire it and add RH5109-005. Rejected, because it still decides the same thing, the fix result.
- FMT-PIPE-035's shape bullet is extended rather than left as is. Its list reads as complete, so a parameter-list target would otherwise be undecided. Alternative: leave it and rely on "as the formatter lays it out".
- The cross-reference to RH5102-003 is dropped from RH5109-003's `Why:`, because listing another rule's requirement under `Uses` would make it a dependency. The `Why:` names the RH5102 fix in plain words.
- The rule page is left unchanged (see above).

## Follow-up candidates

_None._
