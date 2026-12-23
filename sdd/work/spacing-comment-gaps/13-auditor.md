Role: auditor
Commit: 37377133845228bb4682aa1742e313251b5e517b
Verdict: findings

## Scope

Full audit of head 37377133845228bb4682aa1742e313251b5e517b against base 1787428759e21d75d77a30710c2475bdc3072d56 (`git ls-remote` agrees, merged). The checkout moved to 7f17e2f during the audit; that commit only adds `12-spec-checker.md`. The diff is what the handovers describe. No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Core/AdjacentTokenSpacingUtilities.cs`, `IsCommentAt` (line 152) | FC-046, FC-015 | – | PR-introduced | The lookup calls Roslyn's `SyntaxNode.FindTrivia` from the root once per token that touches a comment. That method walks the children of every node one after another, so the cost now grows with the square of the number of siblings, in rules that were linear before. The repository already owns this lookup without that cost: `SyntaxTriviaUtilities.FindTrivia` (`SyntaxTriviaUtilities.cs`, line 257), whose summary names exactly this problem. No test guards the cost (05-test-implementer.md leaves it to the auditor). Measurements and members are below. | Owner implementer: call `SyntaxTriviaUtilities.FindTrivia`. Owner test implementer: one cost test with `LinearCostVerifier`, for example RH6003 over `a = 1 /* c */;` statements. |

**Measurement of finding 1.** One analyzer run over a file with N siblings, best of three, Release builds of both commits. *Repaired* is the head with the one call replaced by `SyntaxTriviaUtilities.FindTrivia`, in a scratch copy.

| Rule, repeated input | Base, N = 2,500 / 20,000 | Head, N = 2,500 / 20,000 | Repaired, N = 20,000 |
|---|---|---|---|
| RH6003 `a = 1 /* c */;` | 8 / 5 ms | 55 / 3221 ms | 10 ms |
| RH6003 `int f = 1 /* c */;` | 2 / 10 ms | 40 / 2689 ms | 14 ms |
| RH6006 `M( /* c */ a);` | 16 / 48 ms | 22 / 3386 ms | 13 ms |
| RH6009 `new int[]/* c */{ 1 },` | 13 / 64 ms | 70 / 5981 ms | 16 ms |
| RH6010 `new int[] { 1/* c */},` | 8 / 49 ms | 79 / 5949 ms | 15 ms |
| RH6016 `s. /* c */ Length` | 8 / 60 ms | 24 / 3554 ms | 23 ms |
| RH6016 `s /* c */ .Length` | 8 / 56 ms | 20 / 3586 ms | 24 ms |
| RH6001 `if/* c */(a) { }` | 6 / 51 ms | 23 / 4058 ms | 14 ms |
| RH6021 `class X :/* c */ B { }` | 30 / 417 ms | 66 / 1825 ms | 198 ms |
| RH6002 `1, /* c */` | 166 / 9927 ms | 200 / 11360 ms | 10244 ms |
| RH6002 `1 /* c */, 2,` | 635 / 42269 ms | 919 / 52758 ms | 41962 ms |

- **Failing members (length of a list, a block, or a type's members):** measured for RH6001, RH6003, RH6006, RH6009, RH6010, RH6016, and RH6021. By tracing, the same call is reached by RH6005, RH6007, RH6008, RH6011 to RH6015, RH6017 to RH6020, and RH6022, so they fail alike. All go through the one line.
- **RH6002** was quadratic before the change, for another reason (*Follow-up candidates*); the change adds to it.
- **Holding members:** tokens that touch no comment, because the check for `/` in front of the lookup skips it; and the nesting axis: a chain of 4,000 member accesses or indexers with a comment in each costs no more than on the base.
- **The replacement keeps the behavior:** all 68,856 cells of the differential run below are identical with it.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `TouchesCommentInFront`, `TouchesCommentBehind` | From the token over every character `SyntaxFacts.IsWhitespace` accepts, no line break, to the next character | SHARED-SPACING-001 (run of any whitespace on the token's line) | Yes; a form feed, vertical tab, no-break space, and a comment that spans lines are covered | holds |
| `GetWhitespaceBehind` | Reports spaces and tabs; asks `TouchesCommentBehind` over any whitespace | The seven loops it replaces | Same span without a comment | holds |
| `SameLinePrecedingWhitespaceAnalysis.GetSpan(SourceText, SyntaxToken)`, now also RH6008 and RH6017 | Bounded by the line start | `GetLeadingWhitespaceRunStart`, bounded by the previous token's end, used before | The own-line condition of both rules stays, so the bounds give the same run | holds |
| `RH6002…AnalyzeSpacing` | Line break per side, then comment per side | The RH6002 fix, which calls it | Same method and same text | holds |
| `DetermineSameLineAdjacentSpacing`, `DetermineLineBreakTolerantSpacing` | Each side on its own | The RH6016 and RH6021 fixes, which call them | A rewritten side never holds a comment, so the base class's guard does not withhold the fix | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The whitespace next to a token ends at a comment | `AdjacentTokenSpacingUtilities.TouchesCommentInFront`, `.TouchesCommentBehind` | one owner |
| Finding the trivia at a position without a walk over all siblings | `SyntaxTriviaUtilities.FindTrivia`; `AdjacentTokenSpacingUtilities.IsCommentAt` bypasses it | finding 1 |
| Run of spaces and tabs behind a token, for the spacing rules | `AdjacentTokenSpacingUtilities.GetWhitespaceBehind` | one owner |
| Run in front of a token, for the spacing rules | `SameLinePrecedingWhitespaceAnalysis.GetSpan` | one owner |
| Which kinds are comments | `SyntaxTriviaUtilities.IsCommentTrivia` | one owner, used |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpacingNextToCommentsTests`, gap in front of and behind the token | No rule reports a side that touches a comment | Any ID in a copy; a control gap without a comment must give the ID | own compilation, all spacing analyzers, both documentation modes, LF and CRLF, compile check | adequate |
| `SpacingNextToCommentsTests`, the other side; trailing whitespace in front of a comment line | The side without the comment stays reported once | A missing, extra, or doubled ID | same | adequate |
| RH6002, RH6016, RH6021 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsAComment…`, RH6002 alignment comma | The fix changes only the reported side | Any other output or line ending | `VerifyEachCodeFixWithEndOfLine`, raw text | adequate |
| RH6016 `VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments` | Overlapping edits of `? .` | A second Fix All iteration, or another text after a single fix | `Verify` with one iteration, `ApplyCodeFixAsync` | adequate |
| RH60xx `Verify…CommentIsNotReported`, form-feed tests | One rule's side of the boundary | A diagnostic, or its absence | `Verify` | adequate |
| RH6002 and RH6014 formatter tests | Input and formatter output raise nothing | A diagnostic or another output | `VerifyFormatter` | adequate |
| `AdjacentTokenSpacingUtilitiesTests`, new tests | Both answers of the three new methods, start and end of the text, a division sign | A flipped answer | parsed source | adequate |
| Cost of the shared lookup | Linear in the number of siblings | – | none | missing, finding 1 |

## Evidence

- **Differential run, base against head.** One source with 453 token gaps over the constructs of RH6001 to RH6022, 38 gap texts in each gap (none, spaces, tabs, form feed, `/* */`, `/** */`, `//`, `///`, comments that span lines, two comments, `#if` with disabled text, `#region`, `#pragma`), documentation modes `Parse` and `None`, LF and CRLF, all spacing analyzers: 68,856 cells. No diagnostic is added anywhere, and no cell without a comment differs. Only RH6001 to RH6003 and RH6005 to RH6022 lose reports.
- **Fixes.** `scripts/apply-fix.sh` for RH6002, RH6016, and RH6021 over the skeptic's two-sided inputs, LF and CRLF: every arm `fixed`, no unconverged or invalid result; each result changes only the side without the comment.
- **Issue.** Every input of the issue body and both comments is unreported and has a test in its own shape, the comment that starts its line included.
- **Visible output (check 10).** Every changed expected value follows from maintainer answers 1A, 2A, 3, 4A, or 5A in `00-lead.md`, or is unchanged formatter output. The alignment-comma and multi-line-comment results follow the answered pattern of 4A and 2A. Undecided visible output: none. No rule page changed.
- **Scope (check 9).** `scripts/lane-check.sh behavior-change`: confirmed. No path outside the run's scope. No `TODO`, commented-out code, or tracker number in the changed source.
- **Cost of special cases (check 11).** The fix-side cost is one shared condition per side; nothing serves a declared shape.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — *Guard scope* above; both sides of each boundary are tested.
- FC-016 — every rule of the skeptic's table reads the one decision; RH6004, RH6023, and RH6024 are unaffected in the differential run.
- FC-004, FC-005, FC-019, FC-020, FC-021 — no fix moves or removes a comment or directive; a directive always follows a line break. All members of *Trivia in a gap* were run.
- FC-044 — the check reads parsed trivia and models no computed result.
- FC-006, FC-018, FC-036, FC-045 — only whitespace changes; no name or type is read.
- FC-022 — the characters in front of the lookup are confirmed by the parsed trivia; `"a/"`, `'x'`, and interpolation text with `/` were in the differential source.
- FC-023, FC-024, FC-025, FC-029 — the decision reads whitespace and trivia next to a token, not the construct around it.
- FC-026 — the fixes resolve the token by position in the current tree, as before.
- FC-027 — nested generics, interpolation holes, attributes, and patterns were in the differential source.
- FC-007, FC-008, FC-009, FC-030 — the `apply-fix.sh` runs and the one-iteration Fix All test; a fix edits one gap side.
- FC-010, FC-011, FC-012, FC-014, FC-028 — no formatter code changes and no new rule.
- FC-013 — the change removes reports on formatter output (RH6002, RH6006, RH6007) and adds none.
- FC-031 — the changed summaries and comments describe the new code; the base-class summary of the whitespace fixes still holds for a comment on another line.
- FC-032 — the cleaner built and tested the last C# commit (e40913d); later commits change no C# file.
- FC-033, FC-034, FC-035 — raw line endings are checked, the issue's shapes are used, and the expected values come from the answers.
- FC-037 — no text-only claim. FC-038 to FC-043 — no unsupported shape is declared, and no precheck changes.

Matrices: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor token*, *A directive in the span*, and *Tab width* do not apply. *Trivia in a gap* holds in every cell. *Cost on the analyzer path* fails on the length axis (finding 1).

## Architecture findings

_None._ Finding 1 is a call that bypasses an existing owner; the repair is one line and changes no structure.

## Hints

- `squad/deferred/horizontal-whitespace-skip-copies.md` says the forward skip has no owner in `Reihitsu.Core` and names `GetSpan` at line 18. `GetWhitespaceBehind` now holds such a loop there, and `GetSpan` with the loop moved to line 35. The lead can correct the entry in the note commit, next to decision 5.

## Follow-up candidates

- **RH6002 costs time quadratic in the length of a list, also without comments** (pre-existing, FC-046, on the base: 9.9 s and 42.3 s for the two RH6002 inputs above at N = 20,000). `RH6002…AnalyzeSpacing` calls `token.GetPreviousToken()` and `token.GetNextToken()`, which walk the parent's children, instead of `SyntaxTokenNavigationUtilities`, the owner written for this. With both calls replaced and finding 1 repaired in a scratch copy, the two inputs take 7 ms and 41 ms. It damages no user code; `no corpus hit`. It meets the shape of an adjacent fix (`squad/findings.md`, *Scope*): two calls in a method the run changes, no visible output. The lead decides whether it joins the repair of finding 1 or goes to the deferred register.
