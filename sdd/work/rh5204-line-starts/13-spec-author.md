Role: spec author
Commit: 64a4056
Verdict: spec written

Merge of `origin/main` (1aeac34, RH5207) by decision 14 of `00-lead.md`. Only `sdd/specs/analyzer/RH5204.md` conflicted; every other file merged automatically.

## Changed requirements

- RH5204-004 — Literal lines and tab indentation are not reported — conflict in the `Why:` resolved: this run's clause on the code in front of a literal, and `main`'s clause on an anonymous method's block (FMT-INDENT-031, RH5207). The normative sentence is this run's.
- `Uses` row of RH5204 — conflict resolved as the union: FMT-INDENT-031 from `main`; FMT-INDENT-034 and SHARED-DIAG-003 from this run.

The non-goals of RH5204 took `main`'s pointers to RH5207 without a conflict. Nothing else was stale: RH5204-001, RH5204-002, and the change doc already say that a line of an anonymous method's block body has no scope level and is not reported, which is where RH5207 begins, and none of their examples contains an anonymous method. The change doc, the rule page, and RH5207.md are not edited.

## Examples for the tests

_None new._

## Examples checked

- No example changed in the merge, so none was run again.
- Boundary with RH5207, a throwaway fixture of two anonymous methods (misplaced braces, a comment above a brace, misindented statements in the block, and a misindented statement that holds one), LF and CRLF: `scripts/compile-fixture.sh` compiles it; `scripts/apply-fix.sh --diagnostics-only RH5204` reports only the statement outside the blocks, and `--diagnostics-only RH5207` only the two opening braces.
- `scripts/test.sh --project architecture` on the merged tree: build without warnings, 368 passed. The other test projects were not run.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
