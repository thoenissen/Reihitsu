Role: spec author
Commit: c17d563
Verdict: change doc written

Spec diff and change doc (`sdd/changes/2027-01/rh5403-waits-for-one-line-code.md`, Draft) are both written, on answer 1A.

## Changed requirements

- RH5403-005 — The fix is withheld inside code that RH5417 or RH5405 reports for standing on one line — added
- RH5403-003 — The fix lays out the statement — changed: points to RH5403-005, no other edit

Unchanged on purpose: RH5120-008 (RH5403-005 takes two of the three bodies it names), SHARED-FIX-013 (its nested RH5403 example is the other side of RH5403-005), and every example in other specs that shows an RH5403 fix (a search of `sdd/specs` found none inside code that RH5417 or RH5405 reports on one line). `specs/README.md` needs no change, since no code owner changes.

## Examples for the tests

- RH5403-005, all blocks, and the nested RH5403 example under SHARED-FIX-013 as the kept case
- The five cases of the change doc; cases 1 and 3 also give the rule order RH5417 or RH5405, then RH5403

## Examples checked

All blocks are extracted from the files with the markup removed. `scripts/compile-fixture.sh`: 7 of 7 of RH5403-005 and 11 of 11 of the change doc compile.

- RH5403-005, withheld blocks (functions and accessors, `if`/`else` bodies, suppressed rule): `apply-fix.sh RH5403` reports and still fixes each block, LF and CRLF, because the change is not built. `--diagnostics-only`: RH5417 reports the 7 bodies and RH5405 the 5 `while` bodies the text names. `apply-fix.sh RH5405` fixes four of the five and leaves the one in `try` with no fix offered.
- RH5403-005, after the other fix: the RH5417 fix on `F` and the RH5405 fix on `H` give the input shown; `apply-fix.sh RH5403` gives the output shown, LF and CRLF.
- RH5403-005, the other side: `apply-fix.sh RH5403` gives the output shown; RH5406 reports the body that spans several lines.
- Change doc: each "before" result equals today's RH5403 result (cases 1 to 4; case 5 is the same fix, run on the spec's block). The RH5417, RH5405, and RH5403 fixes in that order give the "after" results of cases 1 and 3. On the "before" results, RH5417 and RH5405 report nothing, RH5406 reports cases 3 and 4 without a fix, and RH5207 fixes the anonymous method of case 2.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test tags RH5403-005 yet. The test implementer's tests close it. Behind that run, one sentence of RH5403-005 was reworded, without a change to an ID.

## Output questions

_None._ Answer 1A covers every change the change doc lists.

## Internal choices

- RH5403-005 names its two bodies through RH5120-008 instead of a new shared requirement. Alternative: move the list to `shared/`; that renames what three specs reference, for no change in behavior.
- The suppressed rule has its own example in RH5403-005, so a test covers row 6. Alternative: leave it to RH5120-008's sentence.
- The rule page `documentation/rules/RH5403.md` stays as it is: a withheld fix does not change it.

## Follow-up candidates

_None_ beyond the RH3208 candidate of `01-spec-author.md`, which `00-lead.md` already lists.
