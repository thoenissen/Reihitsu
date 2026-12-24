Role: auditor
Commit: da6dff3f9a5e6e6a3bc4ffbbde2df9e91930bb56
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Head `da6dff3f9a5e6e6a3bc4ffbbde2df9e91930bb56`; base `origin/main` = `git ls-remote origin refs/heads/main` = `2ad336e23ba83049e94fafbe83ddb0c38e549046`, merged. Repair delta against `76c629a3bd1ac8232f49298fee1ee14f5422d596`. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

The repair is one new clause in `EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace`, an extracted private helper, comments, tests, and the specs decision 26 names. The specs it changes describe this one clause, so the scope did not grow into an unrelated surface, and I ran no second full audit.

"Sweep" below is a set of fixtures outside the repository, deleted after the audit: 444 files (class, struct, interface, record; a body with a tab-indented raw string, with a wrapped line, empty, or that can keep its lines; 20 gaps behind the closing brace; the type followed by a member, last in its scope, or sharing its line), each through `scripts/apply-fix.sh RH5110` under LF and CRLF.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Sweep: 888 of 888 runs `fixed` in one iteration, none `invalid-result`. No comment and no directive is lost, added, or reordered, and LF and CRLF agree. The `;` goes only with whitespace alone in front of it. The members of finding 1 hold, and so do the ones the test implementer added (`#if X`/`#endif` without disabled text, `#if !X` around the `;`). Extension block, type in column 0, file-scoped namespace, and nested types with their own clauses: run separately, hold |

Formatting the document after the fix gives the same text as formatting the input in 440 of the 444 files. In the other 4, a two-line comment stands in front of the `;` and a member shares the `;`'s line: the fix gives that member a line of its own (SHARED-FIX-007), and formatting then keeps the line. No text is lost.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether the formatted declaration keeps its own `;`: the new clause of `KeepsSemicolonBehindClosingBrace` | The closing brace's trailing and the `;`'s leading trivia, where no token follows the `;` in its tree | `ReihitsuFormatter.WriteBackTrailingTrivia`, which writes back only the trivia behind the target's last token | Agree: what the write-back cannot see is no longer moved there, since the `;` stays the last token | ok |
| Whether an empty type keeps its braces: `KeepsBracesForSemicolon` | The same method | The removal transform, `IsRemovedSemicolon` | Same method; the transform runs first and leaves the `;`, so both see it | ok |
| Whether the tree is a document | `GetNextToken(includeZeroWidth: true)` | A compilation unit ends in an end-of-file token | The clause never holds in a document, so formatting a document, the empty-type analyzers, and their fixes do not change | ok |
| RH5404's refusal and the empty-type fixes: `HasMeaningfulTriviaInFrontOfSemicolon` | The same gap, through the extracted `HasMeaningfulTriviaInGap` | The new clause | Same spans, same result as before the extraction | ok |
| A type as the context of a target: RH7101, RH5111 (enum), and the chain fixes where the type starts the chain's line | The last token of the context | Only the target is written back | The kept `;` of the context reaches no output; RH7101 and RH5111 run on such types keep the text and the `;` | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `;` behind a closing brace stays | `KeepsSemicolonBehindClosingBrace`; users: the removal transform and `KeepsBracesForSemicolon` | one owner |
| Whether text lies in the gap | `HasMeaningfulTriviaInGap`; users: the method above and `HasMeaningfulTriviaInFrontOfSemicolon` | one owner |
| Where a kept `;` starts its line | `ContinuationLineContributor.IsScopeToken` | one owner, unchanged |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5110…TextAroundTheSemicolonTests`, bodies that are laid out | The text in the gap and the `;` stay, in the specified layout | A lost comment, directive, or `;`; another column or blank line | exact output, LF and CRLF | ok |
| The same class, `SemicolonWithOnlyWhitespaceInFrontOfItGoes…`, `EmptyTypeBecomesASemicolonDeclaration…`, `TextAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines`, second specification example | The other side of each condition | A kept `;` with nothing in front of it; a body laid out that keeps its lines | exact output, LF and CRLF | ok |
| `FixAllCorrectsEveryDiagnostic` | Fix All gives the same result for two types | A lost text or `;` | `GetFixAllScenario` | ok |
| `ReihitsuFormatterNodeClosingBraceSemicolonTests`, new tests | The node-level result, for the target's own and a nested type's `;` | The `;` removed, or kept for the nested type | exact output, LF and CRLF, second pass for the target; `FormatNode` as well | ok |

The side "a document does not change" is held by the existing document tests that `22-test-implementer.md` lists.

Visible output is decided: keeping the construct is the lead's decision 26 for a rare class, which `squad/maintainer.md` does not make an output question; the column and the blank line follow FMT-INDENT-040 and FMT-BLANK-011.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-015, FC-016 — the tables above; both sides are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the sweep covers the matrices *Trivia in a gap* and *Both sides of a removed token*, and also `#if`/`#else` and `#if`/`#elif`/`#else` around the `;`, `#nullable`, and comments over two lines. `#region`: no fix offered.
- FC-006 — no run gave an invalid result; no `#endif` is left alone.
- FC-007, FC-009, FC-010, FC-012 — each sweep run ends in one iteration; the node-level tests run a second pass; the new clause only keeps a token.
- FC-008 — Fix All goes in document order. Two nested types with text in both gaps: the outer fix lays out the inner type, or runs after its fix; the text stays either way.
- FC-011, FC-046 — no loop is added; one more look at two trivia lists per `;`.
- FC-013, FC-014, FC-018, FC-023, FC-024, FC-026, FC-029, FC-036, FC-045 — the repair touches no rule's reporting, rename, identifier, or type.
- FC-022, FC-025, FC-027 — raw strings, wrapped lines, methods with and without an expression body, and nesting run; hold.
- FC-028 — `FormatNode` and `FormatNodeInDocumentAsync` take the same clause and are both tested.
- FC-030 — the target does not grow.
- FC-031 — the changed summaries and the RH5404 comment describe the code.
- FC-032 — nothing compiled changed since the cleaner's build (3fe6905).
- FC-017, FC-033, FC-034, FC-035 — assertion table; finding 1's own inputs are rows of the tests, and I checked the results against the specs and the input's text.
- FC-037 — the diff is not text-only.
- FC-038 to FC-043 — the precheck and its callers are unchanged.
- FC-044 — the clause reads where trivia and the last token stand; it predicts no later phase.

Checks 8, 9, and 11: no `TODO` and no tracker number in the repair; no edit outside its scope; the clause is itself the refusal of the rare class and adds 6 lines of code on balance.

## Architecture findings
_None._

## Hints
_None._ The hint of `19-auditor.md` (RH5104 and RH8401) is decided as decision 25.

## Follow-up candidates
_None new._ The first candidate of `19-auditor.md` (the same loss on `main` with a space-indented raw string or a wrapped line) is closed by the repair. The three candidates in `00-lead.md` stand.
