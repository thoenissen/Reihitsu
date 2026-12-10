Role: spec author
Commit: 821c033 (statements derived from it; this amendment is committed on top)
Verdict: change doc written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It asked for the amendment that decisions 2 to 6 in `00-lead.md` describe.

## Changed requirements

- RH5109-003 — The fix lays out the parameter list — changed. This follows decision 5:
  - The list is now judged "once it has made every join inside a parameter (FMT-PIPE-035, *Joins inside a part*), such as …". The draft said "the joins inside a parameter that FMT-BREAK-012 names". The `Uses` row is unchanged.
  - New sentence: "A blank line behind the comma of a parameter stays, as the formatter keeps it there." This follows decision 3.
  - Two new examples: the further joins (decision 2) and the blank line (decision 3).
- Change doc `sdd/changes/2026-12/rh5109-fix-follows-formatter.md` — `Status: Accepted`, as the lead accepted it.
  - *Affected requirements* now names the rule page.
  - The *What* join bullet now gives examples and says the list is not complete.
  - New *What* bullets:
    - `[A]⏎[B]` becomes `[A] [B]`;
    - the blank line is kept;
    - no fix in a document with a syntax error (SHARED-FIX-011);
    - the rule page.
  - The "rule page stays" item is replaced by "the page's example stays".
  - New visible changes:
    - 7: further joins (`ref`, `this`, `params`, `int⏎[]`, `int⏎?`, `System⏎.Int32`, `global::⏎`, `nameof(⏎K)`, `-⏎1`, `(long)⏎1`, `[A]⏎[B]`);
    - 8: a union case type;
    - 9: the blank line;
    - 10: a syntax error elsewhere;
    - 11: the rule page text, before and after.
  - Three new *Decisions* subsections: decisions 2 to 4, decision 5, and decision 6.
- Rule page `documentation/rules/RH5109.md`, *How to fix it* (decision 6). It now reads: "The code fix puts each parameter on its own line. When the parameters wrap only inside a single parameter, for example between its type and its name, the code fix removes that line break and keeps the list on one line instead." The examples are unchanged, and the page does not mention the formatter.
- No new requirement IDs. `requirement-ids.txt` and `sdd/specs/README.md` are unchanged.

## Examples for the tests

RH5109-003 has two new example blocks, in addition to the six from 02:
- the further joins: `Ref`, `Arr`, `Nul`, `Qual`, `NameofOpen`, `Neg`, `TwoAttr`;
- the blank line `M`.

The change doc's cases 7 to 10 are also test seeds:
- 7: `This`, `Params`, `Glob`, `Cast`, which need a static class or the extra joins;
- 8: the union;
- 10: the syntax error, with no fix and Fix All unchanged, mirroring RH5102's `[Requirement("SHARED-FIX-011")]` test.

Remember the skeptic's trap: each fixture needs three parameters, so that two of them start on one line.

## Examples checked

Fixtures are under `/tmp/sa04/`. The change is not built, so every "after" is derived.

- **RH5109-003, further-joins example** (`/tmp/sa04/sx/in/j.cs`, `out/j.cs`):
  - `compile-fixture.sh`: input and output compile.
  - `apply-fix.sh --diagnostics-only RH5109`: 7 diagnostics on the input, one at each marked `(`, LF and CRLF. Nothing reported on the output.
  - `format.sh` on a copy, run twice (the second run formatted 0 files): equals the output for every list except `TwoAttr`, where the formatter writes `[A, B]`. The example states this. Other differences lie outside the lists: `class AAttribute : Attribute;` and the final newline.
- **RH5109-003, blank-line example** (`/tmp/sa04/sx/in/b.cs`, `out/b.cs`):
  - Input and output compile.
  - 1 diagnostic at the marked `(`. Nothing reported on the output.
  - `format.sh` output equals the example's output, apart from the final newline.
- **Change doc 7** (`/tmp/sa04/in/j.cs`):
  - The input compiles.
  - "Before" is the real `apply-fix.sh RH5109 --max-iterations 30` result: `fixed (1 action(s), 11 iteration(s))`, LF and CRLF alike.
  - "After" is the `format.sh` result with `[A, B]` replaced by `[A] [B]` (`/tmp/sa04/cdout/j.cs`). It compiles, and RH5109 reports nothing on it.
- **Change doc 8** (`/tmp/sa04/un/u.cs`):
  - The input compiles.
  - "Before" is the real `apply-fix.sh` result, LF and CRLF.
  - "After" is the `format.sh` result. It compiles and is not reported.
- **Change doc 9** (`/tmp/sa04/bl/b.cs`):
  - The input compiles.
  - "Before" is the real `apply-fix.sh` result, LF and CRLF, with the blank line removed.
  - "After" is the `format.sh` result. It compiles and is not reported.
- **Change doc 10** (`/tmp/sa04/se/s.cs`): `apply-fix.sh` stops with `parse-error` by design, so this example cannot be measured.
  - "Before" is read from `ReihitsuCodeFixProviderBase`, line 130: the syntax-error check applies only when `FormatsThroughFormatter` is true, and the RH5109 provider does not override it.
  - "After" follows from SHARED-FIX-011.
  - The input does not compile, on purpose (missing `;`).
- **Tests and lane check:**
  - `scripts/test.sh --project architecture`: 282 passed.
  - `scripts/test.sh --project analyzer --filter FullyQualifiedName~RuleDocumentation`: 7 passed.
  - `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

## Output questions

_None._ Every visible change is covered by answer 1A or by SHARED-FIX-011, as decisions 2 to 4 record.

The maintainer should still see two items with the next batch or in the PR's Review notes. They are visible, but already decided:
- `TwoAttr` gives `[A] [B]` from the fix and `[A, B]` from the formatter;
- the rule page's new sentence.

## Internal choices

- I added two spec examples to RH5109-003, for the further joins and the blank line, so that the tests derive from the spec and not only from the change doc. The alternative was to list them only in the change doc.
- The blank-line sentence in RH5109-003 cites no FMT requirement. The gap behind a comma belongs to the phases under FMT-PIPE-035, *Blank lines between parts*, and the measured formatter output keeps the blank line. The alternative was to name the FMT-BREAK requirement that keeps blank lines in a list, which I did not pin down.
- The rule page names the one-line result with a single example, "between its type and its name", and does not list the joins (`create-rule-doc`: no lists of special shapes).

## Follow-up candidates

_None new._ The skeptic's two follow-ups stay in `00-lead.md`: the RH5102 rule page sentence and the RH5102-003 join wording.
