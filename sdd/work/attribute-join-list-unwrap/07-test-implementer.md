Role: test implementer
Commit: b072a84
Verdict: tests written

This is the repair pass for decisions 11–13 in 00-lead.md. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected values come from FMT-STRUCT-029 (a line break in front of the first list's `]` becomes one line break behind the merged list), FMT-BREAK-062 (that line break is joined and does not wrap the list), FMT-SPACE-004 (no whitespace in front of `]`), and answers 1A/2A. Every test uses `AssertRuleResult`, which checks LF and CRLF, asserts the output of the **first** pass, then checks the second pass and phase stability.

All changes are in `tests/Reihitsu.Formatter.Test/Regression/Structural/AttributeListStructuralFinalOutputTests.cs`.

## Tests
| Test | Requirement / failure class | Helper | Expected now (head 5c6762b + this commit) |
|---|---|---|---|
| LineBreakInsideTheFirstMergedListLeavesTheParameterListOnOneLine (was `...StillWrapsTheParameterList`; decision 11) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | pass |
| LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine (was `...StillWrapsTheParameterList`; decision 12; now asserts `void U([A, B] int x, int y)` after one pass, no longer checks the wrap only) | FMT-STRUCT-029, FMT-BREAK-062, FMT-SPACE-004 | AssertRuleResult | **fail**: first pass `[A, B           ]` |
| LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListLeavesEveryParameterListKindOnOneLine (decision 13 class) | FMT-STRUCT-029, FMT-BREAK-062, FMT-SPACE-004 | AssertRuleResult | **fail**: same whitespace in front of `]` in every member; every list is already on one line |
| BlankLineInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine (decision 13 class) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | **fail**: different defect, see below |
| LineBreakWithoutIndentationOrInFrontOfALaterClosingBracketLeavesTheParameterListOnOneLine (decision 13 class) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | pass |
| WhitespaceInFrontOfTheClosingBracketOfAParameterAttributeListIsRemovedInOnePass (decision 13 class) | FMT-STRUCT-029, FMT-SPACE-004 | AssertRuleResult | pass |
| LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListOfAnIndexerParameterOrTypeParameterIsJoined (decision 13 class) | FMT-STRUCT-029, FMT-SPACE-004 | AssertRuleResult | **fail**: first pass `[A, B         ]` (unchanged from `main`) |

## Decision 13: members of the class and their results on the current head

Class: whitespace or a line break in front of the `]` of a parameter's attribute list, merged or single. I ran each member through whole-document formatting (`scripts/format.sh`, twice) on 5c6762b and on `origin/main`.

| Member | Head, pass 1 | Two passes needed? | Output changed by this run? | Test |
|---|---|---|---|---|
| First merged list, `[A⏎    ] [B]`, method | `[A, B           ] int x, int y` | yes | yes (`main` also wraps the list) | ...FirstMergedListLeavesTheParameterListOnOneLine |
| The same with `[A(1)⏎ ]`, `[A, C⏎ ]`, `[param: A⏎ ]`, a later parameter, a local function, a lambda, a delegate, a record (`property:`), a class primary constructor | whitespace kept in front of `]` in each | yes | yes (`main` wraps the method, record, lambda, and later-parameter cases; the others were checked on head only) | ...EveryParameterListKindOnOneLine |
| First merged list, blank line: `[A⏎⏎    ] [B]` | `[A, B⏎            ] int x,⏎           int y` | no (stable) | no: same output on `main` | BlankLine... |
| First merged list, `]` at column 0: `[A⏎] [B]` | `[A, B] int x, int y` | no | yes | LineBreakWithoutIndentation... (holds) |
| `]` of a removed list: `[A] [B⏎    ]`, `[A] [B⏎    ] [C]` | one line, merged | no | yes | LineBreakWithoutIndentation... (holds) |
| Whitespace only, no line break: single `[A    ]`, first `[A    ] [B]`, last `[A] [B    ]`, across another target `[A    ] [property: P] [B]` | removed | no | no | WhitespaceInFrontOfTheClosingBracket... (holds) |
| Single list, line break: `[A⏎    ] int a, int b` | kept, one parameter per line | no | no | already covered by `ParameterAttributeJoinInsideListTests.LineBreakKeptInFrontOfTheClosingBracketKeepsOneParameterPerLine` (passes) |
| Indexer parameter `this[[A⏎   ] [B] int i, int j]`, type parameter `C<[A⏎   ] [B] T, U>` | `[A, B              ]` / `[A, B         ]` | yes | no: same output on `main` | ...IndexerParameterOrTypeParameterIsJoined |

What fails:

1. **Whitespace in front of the first merged list's `]` survives the first pass.** This happens wherever a line break with indentation stands in front of that `]`. It covers every parameter-list owner, indexer parameters, and type parameters. Pass 1 always has the right line layout; only the spaces in front of `]` are wrong, and pass 2 removes them. With `]` at column 0 there are no spaces to keep, so that case passes.
2. **A blank line in front of the first merged list's `]`** leaves a line break inside the merged list, and the parameter list wraps. The output is stable and the same on `main`. FMT-STRUCT-029 says a line break in front of the first list's `]` becomes one line break between the merged list and the token behind it (blank lines MAY be dropped). FMT-BREAK-062 then joins it. So the decided layout is `void U([A, B] int x, int y)`. This is a wrong output, not an idempotency failure. 2A decides its expected value.

Two of the failing tests assert outputs this run does not change: the blank-line test and the indexer/type-parameter test. The lead decides whether they stay in the run (same merge, same requirement) or become follow-ups. Each is a separate test method, so either one can be dropped without touching the others.

## Scenarios (bug fix)
_N/A (repair pass)._

## Not covered, and why
- Single-list line break in front of `]`: pinned by `ParameterAttributeJoinInsideListTests.LineBreakKeptInFrontOfTheClosingBracketKeepsOneParameterPerLine`.
- Single-list whitespace in front of `]` on an indexer or a type parameter: not probed. Whitespace-only cases on a method already hold, and FMT-SPACE-004 owns them; no change in this run reaches them.
- Operator, constructor, and struct primary constructor owners: FMT-STRUCT-029's merge is one rewrite for every parameter (`AttributeListStructuralFinalOutputTests` already exercises it across owners). The owners in the class test (method, local function, lambda, delegate, record, class primary constructor) cover the parameter-list kinds whose output differed in the probes. I did not write a one-call-site proof, so this is a judgment.
- A comment or directive in front of `]`: it blocks the merge (FMT-STRUCT-029), so it is outside this class.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AttributeListStructuralFinalOutputTests"
scripts/test.sh --project architecture
```
On b072a84: formatter filter 4 failed (the four **fail** rows) and 38 passed. Architecture 282 passed.

## Follow-up candidates
- If the lead drops the blank-line test or the indexer/type-parameter test from the run, each becomes a follow-up. Both outputs exist on `main`: the blank line in front of a merged list's `]` wraps the list against FMT-STRUCT-029, and whitespace in front of `]` on an indexer parameter or type parameter needs two passes (FMT-PIPE-004).

## Amendment (lead decisions 14 and 15)
- Removed `BlankLineInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine` from the run (decision 14). Its input class is rare, and its output is stable and the same as on `main`. It is dropped, not filed as a follow-up, so the blank-line follow-up candidate above no longer applies.
- Kept `LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListOfAnIndexerParameterOrTypeParameterIsJoined` as it is (decision 15).
- Formatter filter `AttributeListStructuralFinalOutputTests` now: 3 failed (the first-merged-list test, the every-kind test, and the indexer/type-parameter test) and 38 passed.
