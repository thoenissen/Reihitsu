Role: auditor
Commit: 1ae4829ace71be0787360efdcaf76a2e11733a17
Verdict: pass

No prompt text pointed at an intended fix, a suspected cause, or a hoped-for verdict.

## Scope

Full audit of head `1ae4829a` against `origin/main` `1facd33a` (confirmed with `git ls-remote`, and the merge base of the head). The diff is what the handovers describe.

Run by this audit: seven switch groups in five fixtures plus one fixture with both inputs of the issue (LF and CRLF, two passes each; the last one LF only), formatted with `scripts/format.sh` and compiled as written and with `#define X` through `scripts/compile-fixture.sh`:

- every output is stable, and the CRLF outputs equal the LF ones; every output compiles in both builds, apart from a switch of my own whose input already uses a local before its declaration with `X`;
- covered beyond the tests: an `else if` chain without `else` in front of `#if`, an outer `if` without `else` around an inner one with it, a `foreach` whose `if` has an `else`, a group with only comments in front of it and nothing in it, a label used by a `goto` in a section only `X` compiles, a nested switch in a lambda, a group that holds the opening or the closing brace of the switch, a discard, an interpolation, `is` patterns, a local function, several statements on one line, comments around the inserted braces.

## Findings

_N/A — no confirmed finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A directive in the carried trivia (`SectionCarriesDirectives`) | leading and trailing trivia of the labels and directly owned statements | what `GetCarriedLeadingTrivia`/`GetCarriedTrailingTrivia` move | unchanged | ok |
| A conditional directive inside the section | `section.Span`: first token of the first label to the last token | the first condition covers the trivia in front of it; what stands behind it is the third condition | no gap: every gap of the section belongs to one of the two; the edges match the text of FMT-SWITCH-010 | ok |
| An `#if` that continues the last statement (`CanBeContinuedBehindIfDirective`) | gap between the section's last token and the next token, zero-width included; ancestors of the last token up to the statement | the same method for bodies (FMT-STRUCT-003) | one method, so both phases agree; a terminal `break` never qualifies, and a directive in front of it is the first condition | ok |
| A name another build can use (`DeclaresLocalOrLabel` with `HasConditionalDirectiveBetweenBraces`) | the span between the braces of the switch, the leading trivia of `}` included | FMT-SWITCH-014 (`GetDirectlyDeclaredLocalNames`) and FMT-SWITCH-011 | same definition of a local. FMT-SWITCH-011 also collects labels in nested blocks; the difference is right, since such a label is not visible outside its block with or without the braces | ok |
| Gate `hasConditionalDirectiveInSwitch` | same span | conditions 2 and 3 | both read only places between the braces of the switch, so the gate withholds neither | ok |
| `ControlFlowBraceTransform.CanWrap` after the move | unchanged spans | – | the condition is the old one, with the same evaluation on the original tree | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| An `#if` can continue the code in front of a new brace | `BlockWrapTriviaUtilities.CanBeContinuedBehindIfDirective`; no private copy left | one owner |
| A conditional directive stands in a span | `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary`, through `BlockWrapTriviaUtilities.ContainsConditionalDirective`; the two trailing-comma transforms call the Core method directly | one owner |
| `#if` directly in front of a token | `ReihitsuFormatterHelpers.StartsConditionalGroup` | one owner |
| What a section declares directly | `SwitchCaseBraceRewriter.GetDirectlyDeclaredLocalNames` | one owner |

## Assertion adequacy

`AssertRuleResult` compares the exact text, under LF and CRLF, with two passes each and the phase-stability check.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 9 spec examples (`ConditionalDirectiveInsideAStatement…` to `PragmaInTheSwitch…`) | each condition of FMT-SWITCH-010, with its other side | braces around a refused section, or none around a neighbour | `AssertRuleResult` | adequate |
| Conditional directive in a lambda, an initializer, a `when` clause; nested switches (4 tests) | any depth; each section and each switch is decided on its own | the outer section braced, or an inner neighbour unbraced | `AssertRuleResult` | adequate |
| `#if` behind a `finally`, a comment, in front of `}`; `#else` and nested groups; `#pragma` (4 tests) | "directly behind" of FMT-STRUCT-003, both sides | a later branch counted, or a real `#if` missed | `AssertRuleResult` | adequate |
| Declaring statement kinds, and inner scopes (6 tests with the `yield return` and `return` ones) | the list of FMT-SWITCH-014, both sides | a kind missed, or an inner scope counted | `AssertRuleResult` | adequate |
| Place of the directive in the switch (5 tests, header side included) | "anywhere between the braces" | the directive of another section, a nested switch, or the `}` missed, or the header's counted | `AssertRuleResult` | adequate |
| `BracedSectionKeepsItsBracesNextToAConditionalDirective` | braces are never removed | a changed input | `AssertRuleResult` | adequate |
| 3 tests parsed with symbols defined | the outcome does not depend on the build where the requirement says so | a compiled group no longer counted | `AssertRuleResult` with parse options | adequate |
| `VerifyFixLeavesASwitchSectionWithAConditionalDirectiveInTheLambdaBlockUnbraced` | the same result through a code fix | braces around section 1 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |

Visible output (check 10): the changed expected values follow the maintainer's decision recorded in `brace-embedded-statements.md`, *What cannot be formatted safely is not formatted*, recorded again in the *Decisions* of this run's change doc. Its reason gives one output for the fourth condition too: only the declaring section's braces can break the other build.

Special cases (check 11): the guards are cheap checks on the cause, with no new type and no model of the other build.

## Failure classes dismissed

- FC-001 to FC-003, FC-015, FC-016, FC-017, FC-031 — traced, see the tables above; the changed summaries describe the new code.
- FC-004, FC-005, FC-019 to FC-021 (*Trivia in a gap*) — the change only withholds an edit; a comment alone in an inspected gap does not count, and the carry code is unchanged.
- FC-006 — the change removes such rewrites; outputs compiled in both builds.
- FC-010 to FC-012 — two passes stable; a refusal inserts nothing, and the body phase reads the same condition, so shape 2 no longer changes on the second pass.
- FC-013, FC-014 — no rule reports section braces.
- FC-022 to FC-026, FC-029, FC-036, FC-045, FC-018 — no literal, identifier, member kind, key/value layout, type, or rename is read.
- FC-027 — nested switches, lambdas, single-line sections, and `else if` run.
- FC-028, FC-041 — every token a condition reads lies in the switch, so the entry point makes no difference; bodies still use the context fact for the end of the root.
- FC-007 to FC-009, FC-030, FC-043 — no code fix changes; the one covered result converges.
- FC-032 — the last compiled change is 6704036; the cleaner's build and tests ran after it.
- FC-033 to FC-035 — both inputs of the issue are pinned in their own shape; the expected values were derived without patched code.
- FC-037 — no text-only claim. FC-038 to FC-042 — no shape is declared unsupported.
- FC-044 — nothing about the other build is modelled; the conditions refuse by the cause.
- FC-046 — `--dry-run` over one switch with 8,000 and 16,000 sections, without and with a conditional group in it: 10.8 s and 11.5 s, 23.2 s and 24.5 s (second of two rounds, on a busy machine). No quadratic growth.

## Architecture findings

_None._ The skeptic's finding is resolved: both phases share one check.

## Hints

- `CanBeContinuedBehindIfDirective` looks up the next token before it checks how the statement ends. Roslyn's `GetNextToken` walks the siblings, so checking the ancestors first would skip that walk for every section that ends in `break`. Not measurable at realistic sizes; the order is the one the body phase had.

## Follow-up candidates

_None._
