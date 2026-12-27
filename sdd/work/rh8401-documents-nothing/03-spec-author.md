Role: spec author
Commit: 4cbec32
Verdict: change doc written

Amendment for decisions 2 and 3 of `00-lead.md`. Files: `sdd/specs/analyzer/RH8401.md`, `sdd/changes/2026-12/rh8401-documents-nothing.md` (now Accepted).

## Changed requirements

- RH8401-004 — The fix turns the whole comment into a `//` comment — clarified: covers every reported comment, whatever stands in front of its slashes; the example gained `/* c */ /// three`
- RH8401-008 — The fix is withheld when it could change which comments document the declaration — rewritten and retitled (added in this run, so its ID stays): withheld when the reported comment documents a declaration and a `/** */` comment, or a `///` comment with XML, stands in front of it behind the last code in front of the declaration

The change doc's *What*, entries 3 to 5, *Decisions*, and *Alternatives considered* follow this; the rule-page entry is now entry 6. `requirement-ids.txt`, `specs/README.md`, and the rule page need no change.

## Examples for the tests

RH8401-002, RH8401-004, RH8401-006, RH8401-007, RH8401-008.

## Examples checked

Every `csharp` block of both files, markup removed, was its own fixture (31). `scripts/compile-fixture.sh`: 31 compiled, 0 with errors. `scripts/apply-fix.sh RH8401` and `--diagnostics-only`, LF and CRLF: no parse error, no invalid result. The byte order mark of RH8401-005 was not in its fixture, and mode `None` (RH8401-006) cannot be run there.

- RH8401-004: the new `/* c */ /// three` is reported and fixed as shown today; the comment with XML is not reported yet (the change).
- RH8401-008, withheld examples: diagnostics match today; today every fix is offered (the change).
- RH8401-008, offered example: diagnostics and fix match today.
- RH8401-008, last example: `New` is reported today, `<summary>Old</summary>` is not yet (RH8401-007). Its result, as an input, is reported and fixed today as the text states.
- Change doc entries 3 to 5: each *Before* output is today's real output. In entry 5, the fix of every remark is offered today.
- RH8401-001, RH8401-002, RH8401-005 to RH8401-007 and change doc entries 1 and 2: unchanged by this amendment, results as in `01-spec-author.md`.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH8401-007 and RH8401-008, which the tests of this run have to cover.

## Output questions

_None._ Entries 3 and 4 are demanded by SHARED-FIX-003. Entry 5 withholds a fix that gave a safe result; the class is rare (`sdd/policy.md`, *Code-fix coverage*), so the pull request names it under `Review notes`.

## Internal choices

- RH8401-008 says "behind the last code in front of the declaration, also on the line of that code" instead of "in the same leading trivia": in mode `None`, a comment behind code belongs to the token in front of it, and RH8401-006 demands the same result there. The implementation must read that trailing trivia as well. Alternative: "leading trivia", which is wrong for mode `None`.
- A detached `///` comment with XML withholds the fix although the rule reports it, as decision 2 states. Once its own fix has run, the other one is offered, so Fix All may need two applications (SHARED-FIX-002).

## Follow-up candidates

_None._
