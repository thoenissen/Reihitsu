Role: spec author
Commit: 88bc8c0 (audited SHA e3ec93f)
Verdict: text written

Text-only follow-up after the audit (lead decision 7, auditor hint in `09-auditor.md`).

## Change

`sdd/changes/2026-12/case-keyword-spacing.md`, *Decisions*, section "Rule scope stated by the keyword token": the sentence "Widening FMT-SPACE-012's list of statement keywords was rejected: ..." now reads

> In the spec, FMT-SPACE-033 is its own requirement, and `case` was not added to FMT-SPACE-012's list of statement keywords: FMT-SPACE-012's exceptions (`return;`, `new()`) do not apply to `case`, and `case` starts no statement. This concerns the requirement text only; the code that carries FMT-SPACE-012 may carry FMT-SPACE-033 as well.

This agrees with `06-implementer.md` (`KeywordSpacingRule.IsSpacedKeyword` carries both requirements; FMT-SPACE-012's text is unchanged). No spec, requirement ID, rule page, or visible output changes.

## Proof

`scripts/verify-text-only.sh --base e3ec93f --head worktree`:

    TEXT-ONLY PROOF: PASS — base=e3ec93f head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none

(The other two files are the run's own `00-lead.md` and `09-auditor.md`, committed after the audited SHA.)

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None_ — no example changed.

## Output questions
_None._

## Internal choices
- Kept the reason (FMT-SPACE-012's exceptions, `case` starts no statement) and added an explicit statement that the sentence is about requirement text; alternative was deleting the sentence, which would lose the reason for a separate requirement.

## Follow-up candidates
_None._
