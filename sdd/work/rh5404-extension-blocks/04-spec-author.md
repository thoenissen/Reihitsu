Role: spec author
Commit: 5069184
Verdict: #1446: spec written; #1959: spec written

This round applies the maintainer's answers to questions 3 and 4 (recorded in `00-lead.md`) and the two corrections from `03-skeptic.md`. The skeptic's handover carried no intended fix that I followed. Its corrections are facts, and I checked them.

## thoenissen/Reihitsu#1446

### Changed requirements
- RH5404-003 — The fix lays out the declaration — clarified. A new example shows that the fix formats the whole reported multi-line type, including members that already stand on their own lines (answer 3A). The normative text is unchanged: it already says the fix formats the reported declaration as the formatter does.

### Change doc (`sdd/changes/2026-12/rh5404-brace-line-and-trailing-semicolon.md`)
- `Status: Accepted`.
- *Visible output changes*:
  - New §7: a big multi-line type, before and after.
  - The rule-page entry is now §8 and words what is reported as the declaration.
- *Decisions*: new "The fix formats the whole reported type" (question 3, A).
- *Alternatives considered*: question 3's option B (withhold the fix), with the reason it was rejected.

### Rule page (`documentation/rules/RH5404.md`)
The Description now says that the type is reported, not "a member": "a type whose first member is written on the line of its opening brace, or whose last member is written on the line of its closing brace, is reported". I did not name the diagnostic's location on the page. The location differs for extension blocks (RH5404-002), and the page does not describe locations for any other case either.

### Examples for the tests
- RH5404-003: the new multi-line `K` example, before and after.

### Output questions
_None._

### Internal choices
- In the big example I replaced the skeptic's `System.Serializable` with `System.CLSCompliant(false)`. `Serializable` on a method does not compile (CS0592). Nothing visible depends on the choice.

## thoenissen/Reihitsu#1959

### Changed requirements
None this round. RH5404-004 already states what answer 4A decides: the declaration is reported and no fix is offered.

### Change doc
- §6 is corrected. On `main`, `H` in `class H { class I { int _x; } /* c */; }` is already reported and fixed, and its fix output is unchanged. Only `C` and `I` are new. I confirmed this with `scripts/apply-fix.sh RH5404 /tmp/sb/in` in round 2 (`r004_nested`: fixed, 1 iteration, LF and CRLF).
- *Decisions*: new "A comment between the closing brace and the semicolon is not declared unsupported" (question 4, A).
- *Alternatives considered*: declaring that shape unsupported, with the reason it was rejected.

### Output questions
_None._

## Whole run

### Examples checked
- RH5404-003, big `K` (`/tmp/sc/in/big.cs`):
  - `scripts/compile-fixture.sh`: 1 of 1 compiles.
  - `scripts/format.sh` twice (`/tmp/sc/f1`, `/tmp/sc/f2`): identical, and it matches the example's output.
  - `scripts/apply-fix.sh RH5404`: `no-diagnostic` under LF and CRLF, as expected before the change is built; no parse error.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which names only RH5404-005 and RH5404-006. It is expected until the tests carry their tags.

### Follow-up candidates
_None._
