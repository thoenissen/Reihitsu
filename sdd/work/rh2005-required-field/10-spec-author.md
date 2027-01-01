Role: spec author
Commit: 8b86eadbdfcdde8c89d80769b6e5ed51b4cff9c2
Verdict: text written

## Changed requirements

RH2005-006 — The fix is withheld for a field that is or may be `required` — clarified: only the sentence on the gap of SHARED-FIX-012 (finding 1 of `09-auditor.md`). It now says that the analyzed build excludes the branch and the other build compiles it. What the requirement demands is unchanged.

Proof: `scripts/verify-text-only.sh --base 8b86eadbdfcdde8c89d80769b6e5ed51b4cff9c2 --head worktree`, run before this handover was written:

`TEXT-ONLY PROOF: PASS — base=8b86ead head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`

The three files are the spec, `00-lead.md`, and `09-auditor.md`.

## Examples for the tests

_None._

## Examples checked

_None_; no example changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
