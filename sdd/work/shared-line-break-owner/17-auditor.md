Role: auditor
Commit: 0624ac0
Verdict: pass

## Scope

This audit covers only the repair delta against 9f6adf6 (the commit `10-auditor.md` audited). Head is 0624ac0faa9555ce360d4ea5a6f7f354e53b4115 on `claude/bold-euler-lxi185`, and the checkout is that commit. Base `origin/main` is 2e9d7afdbb64ab0aeb10f1073c9c1ab786c5ce45: `git ls-remote origin refs/heads/main` confirms it, and `git merge-base --is-ancestor` confirms it is merged. `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed`.

The repair diff `9f6adf6..HEAD` matches handovers 11–16:
- the RH5110-006 *Why* paragraph (11);
- five new test methods (12);
- five one-line `GetFixAllProvider` switches (13);
- the order of the raw single-fix step in `AnalyzerTestsBase<TAnalyzer, TCodeFix>.TryApplyCodeFixAsync` (14);
- handover files.

The scope did not grow. No other surface changed, no normative spec text changed, and the change doc was not touched. So this is a delta audit. Evidence that is byte-identical to the first audit is reused: the helper, the bases, RH2001, and the FC dismissals of `10-auditor.md`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the worklist and decision 17, and I judged both independently. I ran no probe tests. The tests named in 12–14 were reported green by their roles (filter 6/6 in a row, analyzer project 14526/0 twice), and no finding turns on them.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | All five members the enumeration listed now return `DocumentOrderFixAllProvider.Create(new …Analyzer())`: RH5111, RH5113, RH5401, RH5408, RH5419. The class is closed as a whole. `rg "FormatMemberOnLinesOfItsOwnAsync\|SeparateMemberAsync\|BreakGaps\(" src` lists the helper's callers: four bases plus RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419. Each of their `GetFixAllProvider` overrides is `sealed` and returns `DocumentOrderFixAllProvider` (RH2001 the solution-scoped variant). Crossing that list with `rg -l BatchFixer src` leaves no caller. The change doc's list of separating fixes (line 168) is a subset of these callers. That provider registers every fix again on the code the fixes in front of it produced. So the *line begins with a member* decision (SHARED-FIX-007) is now taken on the current document, as the single fixes in document order take it (SHARED-FIX-002). Each of the five has a three-member chained test under LF and CRLF |
| 2 | closed | The RH5110-006 *Why* now names the cells where the fix keeps the declaration behind the comment: the first token owns the comment; the comment starts the line; or the token in front owns it, but the declaration is not a member, that token ends no sibling, or the line does not begin with a member. It also names the remaining cell, `int _b; /* e */ void P<U>()`, which the fix would separate. I traced every cell against `FormatMemberOnLinesOfItsOwnAsync`. A line that begins with the tail of a multi-line comment does not begin with a member, because `StartsLineBehindComments` accepts only comments whose text starts on that line, and the summary at lines 140–148 says the same. A local function is not routed to the helper (RH5110 provider line 60). `IsGapToSiblingMember` is false behind a token that ends no sibling. The text is accurate |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None. | – |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which fixes one Fix All application applies (RH5111, RH5113, RH5401, RH5408, RH5419) | `GetDiagnosticsWithOfferedFixAsync`: each diagnostic's registration on the starting document; then each registration again on the current document, at the span mapped through the earlier changes (`MapSpan`) | SHARED-FIX-002: fixes offered on the starting code, each guard decided on the code the fixes in front produced, in document order | Same set and same order (`OrderBy(Start).ThenBy(End)`). A span that a change overlaps is re-found by the rule's analyzer in a further pass, bounded by the diagnostic count | holds |
| Which diagnostic the raw single-fix step fixes first (test base) | every fixable analyzer diagnostic, by `SourceSpan.Start`, then `End`, then `Id` (ordinal) | `DocumentOrderFixAllProvider.ApplyPassAsync` (`Start`, then `End`); `RegisterActionsForEveryDiagnosticAsync` in the same file (`Start`); SHARED-FIX-002's "in document order" | Same order. The `Id` tie-break only orders two diagnostics at one span, which no single-ID provider of the five produces | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Sequential Fix All in document order | `DocumentOrderFixAllProvider` (`rg -n "DocumentOrderFixAllProvider\.(Create\|CreateSolutionScoped)" src`), reused. No new provider or private loop | one owner |
| Document order of the raw single-fix step | `TryApplyCodeFixAsync` (test base). It is the same ordering rule as the provider's, applied in test infrastructure as a reference, not as a second production owner | holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5111…FixAllOfTwoPropertyInitializersChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | One Fix All application at document, project, and solution scope equals the single fixes in document order: all three members on lines of their own, line ending kept | Third member left on the second one's line in the Fix All leg; a second Fix All iteration; LF in a CRLF document | `VerifyFixAllInOneIterationWithEndOfLine`: verifier with `NumberOfFixAllIterations = 1`, plus the raw single-fix sequence and exact raw-text comparison | adequate. 12 shows it failing on the previous provider for the reported reason |
| `RH5113…FixAllOfTwoFieldsChainedAcrossLinesBeforeAThirdFieldEqualsTheSingleFixesInOneIteration` (LF, CRLF) | same | `int _b; int _c;` | same | adequate |
| `RH5401…FixAllOfTwoPropertiesChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | same | `int Q => 2; int R => 3;` | same | adequate |
| `RH5408…FixAllOfTwoPropertiesChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | same | `int Q { get; } int R { get; }` | same | adequate |
| `RH5419…FixAllOfTwoIndexersChainedAcrossLinesBeforeAThirdMemberEqualsTheSingleFixesInOneIteration` (LF, CRLF) | same | `int this[long a] => 2; int this[short a] => 3;` | same | adequate |
| `TryApplyCodeFixAsync` order (infrastructure) | The raw reference sequence is document order, as SHARED-FIX-002 defines it | An order-dependent input passes or fails depending on the analyzer's concurrent reporting order | 14's negative control: reversed order gives 10/10 failures in the raw leg | adequate. Determinism makes the assertion stronger and weakens none |

Visible output is decided (check 10). The expected values are the single fixes in document order. Unchanged SHARED-FIX-002 demands that Fix All equal them. The per-member result is SHARED-FIX-007 (*The line begins with a member*), as the change doc states and answers 1B/2A of `00-lead.md` record. The Fix All results of the five providers move toward that unchanged requirement. No rule page changed.

## Failure classes dismissed
Unchanged from `10-auditor.md` for the code the repair did not touch. For the delta:
- FC-008: now handled by construction for the five. The provider maps later spans through every change, and when a change overlaps a later span it re-analyzes.
- FC-016: the sibling shapes are exactly the five; see *Previous findings*, #1.
- FC-017: see *Assertion adequacy*.
- FC-031: the five `GetFixAllProvider` methods carry `<inheritdoc/>`. No comment in the five providers mentions the batch fixer (`rg -i "batch|fix all|one after another"`). The two changed test-base summaries describe the new order.
- FC-033: the raw leg runs on unnormalized text under both line endings. The new order matches the one SHARED-FIX-002 names, so it does not normalize away a shape the spec covers.
- FC-034, FC-035: the inputs are the first audit's reported shapes, verbatim. The expected values derive from SHARED-FIX-002/007, not from patched code.
- FC-046: the fix paths of the five use no semantic model (`rg GetSemanticModel|GetCompilation` finds none on the formatter path or in the five providers). So the provider costs one incremental reparse and one text diff per fix, the same order as the batch fixer's per-fix diff against the starting document. Its extra passes run only on lost spans, are bounded by the number of diagnostics, and in practice by how deeply reported constructs nest. RH5111, the most frequent of the five, has that cost on its statement-level path as well.
- FC-001–FC-007, FC-009–FC-015, FC-018–FC-030, FC-036–FC-045: the repair changes no guard, trivia handling, rewrite, formatter phase, precheck, rename, or rule metadata; it changes only the Fix All provider choice and the test-base order.

## Architecture findings
_None._ The repair adds no owner. It routes five providers through the existing sequential provider, so every caller of the shared-line helper now takes the line-start decision on the code its earlier fixes produced.

## Hints
- The change doc's header row still lists `RH5110-006 (reference only)`, while the run has also rewritten that requirement's *Why* paragraph. The spec checker (16, check 2) recorded this as a wording nit. It is change-doc text and reaches no visible output.

## Follow-up candidates
_None new._ The candidates in `00-lead.md` stand. They include the order dependence of single fixes on chained members applied out of document order (13), which this repair makes visible but does not cause.
