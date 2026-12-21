Role: spec author
Commit: 919578a (statements checked against this commit's code)
Verdict: #1659: nothing to write; #1538: text written

Follow-up pass on lead decision 6 (02-skeptic.md, Internal choices 1–3). The prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing to ignore. Each claim was checked against `BlockWrapTriviaUtilities`, `SwitchCaseBraceRewriter`, and `ControlFlowBraceTransform`; the skeptic's wording was used where it held and made more precise where it did not.

## thoenissen/Reihitsu#1659

No change in this pass. Nothing of decision 6 concerns it.

### Changed requirements
_None._

### Examples for the tests
Unchanged from 01-spec-author.md.

### Examples checked
_None changed._

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1538

### Changed requirements
- FMT-STRUCT-003 — A body with directives is not braced — clarified (`Why:` text only), `sdd/specs/formatter/structural-transforms.md`. The first sentence now names the leading trivia: "Bracing carries the body's leading trivia across the new braces only from its first comment's line on (FMT-PIPE-013): what stands in front of that line, and a leading trivia that holds no comment, is dropped; the body's trailing trivia is kept as written." The next sentence says "that leading trivia". Checked: `ControlFlowBraceTransform.WrapWithBraces` calls `GetCarriedLeadingTrivia(..., keepBlankLinesAboveFirstComment: false)`, which returns nothing when there is no comment and otherwise the trivia from the first comment's line start on. It also calls `GetCarriedTrailingTrivia(..., endsLine: false)`, which keeps the trailing trivia as written and adds a line break only behind a closing `//` comment. FMT-PIPE-013 now stands behind "carries", as the skeptic suggested.
- FMT-SWITCH-010 — A section with a directive is left unbraced — clarified (`Why:` text only, adjacent fix, decisions 3 and 6), `sdd/specs/formatter/switch-case-braces.md`. The first clause now reads: "Brace insertion carries the leading trivia of the section's first statement and of its trailing `break` across the new braces as written when it holds a comment, and drops it when it holds none (FMT-PIPE-013), so a directive there would be dropped (FMT-PIPE-002) or end up on the other side of a new brace". Checked: both `GetCarriedLeadingTrivia` call sites in `SwitchCaseBraceRewriter` (`GetBlockStatements` for statement 0, and the trailing `break`) pass `keepBlankLinesAboveFirstComment: true`, and that flag returns the trivia whole when it holds a comment. I named the two positions instead of the skeptic's "a statement's leading trivia", because no other statement's leading trivia is carried. The `#if`-region clause is kept as it was.
- Same requirement, the optional sentence (skeptic item 2, option a): "The requirement refuses a directive anywhere in the trivia of the section's labels and directly owned statements, also one whose group lies wholly between two statements inside the new block: one check on the directive's presence covers every position, and the case is rare." Checked: `SectionCarriesDirectives` tests the leading and trailing trivia of every label and every directly owned statement for `IsDirectiveOrDisabledTextTrivia`. It does not look at where the directive sits or what its group spans. The statement and the examples are unchanged.

### Examples for the tests
_None._ No example changed; no test needed.

### Examples checked
_None changed._ Proofs:
- `scripts/verify-text-only.sh --head worktree`: `TEXT-ONLY PROOF: PASS — base=a3b5b25 head=worktree — 5 changed file(s) (5 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh tests --head worktree`: `LANE CHECK: confirmed — claimed tests, diff needs only docs`
- `scripts/test.sh --project architecture`: passed, 331 of 331.

### Output questions
_None._

### Internal choices
- FMT-SWITCH-010: I name the carried positions (the first statement and the trailing `break`) instead of the skeptic's general "a statement's leading trivia". Alternative: the skeptic's wording, which suggests that every statement is carried.
- FMT-SWITCH-010: I took the optional sentence (option a), as the prompt asked, because the clause was being edited anyway. Alternative: leave it out (option b).
- The trailing-trivia carries (the last label, the last block statement, and the `break` with `endsLine: true`) are not named in FMT-SWITCH-010's `Why:`. Roslyn puts a directive or disabled text only in leading trivia, so those carries cannot drop one. Alternative: list them, which would add length and no cause.

### Follow-up candidates
_None_ beyond the skeptic's register candidate in 00-lead.md. The new sentence states today's refusal; it does not decide that candidate.

## Whole run
No memory was used.
