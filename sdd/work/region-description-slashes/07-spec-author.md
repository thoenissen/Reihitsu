Role: spec author
Commit: f1c2d01
Verdict: text written

## Changed requirements
- SHARED-REGDESC-001 — The description of a region directive — `Why` corrected. It said that the text behind a region directive is a preprocessing message and not a comment; that is untrue for text that starts with `//`.
- FMT-REGION-002 — `#endregion` repeats the region description — `Why` corrected. It said the same of the text after `#endregion`, where `// Name` is the usual form.

No requirement statement, ID, title, example, or `Uses` row changed. No change doc: no intended behavior changes.

Verified with a throwaway program on Microsoft.CodeAnalysis.CSharp 5.13.0, for `#region` and `#endregion`, active and inside `#if false`: ` // Fields`, `//Fields`, and ` /// x` give a `SingleLineCommentTrivia`; ` Fields`, ` /* Fields */`, ` Fields // more`, and ` /* a */ // b` give a `PreprocessingMessageTrivia`. Both kinds hold the text as written.

Searched `sdd/specs/` and `documentation/rules/` for the statement ("preprocessing message", "not a comment", "message trivia", "directive's message", and the compiler, message, and comment mentions of the region specs): no third place repeats it. Left as written, because they are true:
- `sdd/specs/shared/diagnostics.md` calls the text behind a region directive "the region's name or label, not a comment, also when it starts with `//`": it states how the rules treat the text, not what the compiler gives.
- `sdd/specs/playground/playground.md` already tells the message trivia from the comment trivia.

Proof, `scripts/verify-text-only.sh --base ee3a3c3e7b1ddc557083379a6776b8a185da2fb6 --head worktree`:

```text
TEXT-ONLY PROOF: PASS — base=ee3a3c3 head=worktree — 5 changed file(s) (5 non-compiled, 0 C# comment/layout-only); xml-doc impact: none
```

## Examples for the tests
_None._

## Examples checked
_None._ No example changed.

## Output questions
_None._

## Internal choices
- FMT-REGION-002 is corrected without naming the two kinds, which SHARED-REGDESC-001 now states; the alternative was to repeat them there.

## Follow-up candidates
_None._

Architecture tests (`scripts/test.sh --project architecture`): 368 passed, 0 failed.
