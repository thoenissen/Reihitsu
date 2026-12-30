Role: spec author
Commit: b2fdb54f81a390cfe5ac22f3f795bd003d6ab4c5
Verdict: text written

Both findings of `15-auditor.md` are resolved in `sdd/specs/analyzer/RH5119.md` and `sdd/changes/2026-12/extern-alias-line-rule.md` (stays `Accepted`). No visible output, code, test, resource text, or rule page changes. No prompt or handover carried an intended code fix; the auditor's suggested wordings are part of its findings.

## Changed requirements

- RH5119-005 — An `extern` keyword without the `alias` keyword is not an extern alias directive — clarified
  - Finding 1: a directive with the keyword counts "where the parser makes an extern alias directive of" it. `Why:` states that in a file the parser makes one only of a complete directive, and one example shows it. The change doc's sentence (*Incomplete directives*) is bound to the inside of a namespace.
  - Finding 2: the sentence covers the requirements of this spec, and SHARED-USING-010 only for the fix of RH5119. The change doc's counterpart now says "For RH5119 and its fix".

The other requirements, SHARED-USING-010, and RH5114 are unchanged.

## Examples for the tests

None required. The new example of RH5119-005 (file, `extern alias X; extern alias ;`) shows existing behavior; no test holds this input. The requirement stays covered by its existing tests.

## Examples checked

A harness outside the repository ran the RH5119 and RH5114 analyzers of the Release build:

- RH5119-005, the new example — nothing is reported; the parser makes one directive node, for `X`. Parsed only (`scripts/compile-fixture.sh`): CS0430, CS0116, CS8805, CS8937.
- In a file, `extern alias X; extern alias Y` without its semicolon, at the end of the file and with a class behind it — nothing is reported, one node.
- In a file-scoped and a block namespace, name or semicolon missing — reported, as the requirement states.
- `namespace N; extern X; using System;` — RH5114 reports the using directive, so finding 2's premise holds.

`scripts/test.sh --project architecture`: 368 passed, 0 failed.

`TEXT-ONLY PROOF: PASS — base=f355aa5 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` (run before this handover was written, which is a Markdown file too).

## Output questions

_None._

## Internal choices

- The file example was added, because RH5119-005 now has a condition that needs an example on each side (FC-002). Alternative: state it in `Why:` only.

## Follow-up candidates

_None._
