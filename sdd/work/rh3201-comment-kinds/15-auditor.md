Role: auditor
Commit: c5fb100b5ccf45c4723e5cc3aaaebab7382de3fb
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta, round 1: `2732875..c5fb100`. The checkout is the head; `git ls-remote origin refs/heads/main` and the merge base are both `1787428`. The diff is what handovers 10 to 14 describe. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed". Finding 3 lies in code of the run that the repair did not change; the first audit missed it.

| Previous finding | Status | Evidence |
|---|---|---|
| #1 Fix All and the single fixes disagree | closed | Every member of its table now gives one result, `//` included. In 5,979 generated files that parse, each fixed with the real provider from the top, no starting diagnostic was silenced by an earlier fix |
| #2 Quadratic analysis | closed | All five inputs of its table are linear again (below) |

Harness outside the repository, with the analyzer assemblies of `main`, `2732875`, and the head; LF and CRLF, documentation modes `Parse` and `None`:

- RH3201 against an oracle written from RH3201-001 to RH3201-003 as they now read. 24,000 trees built from this change's shapes: no difference; 2,996 comments behind a joined multi-line comment were exempt. 50,000 trees with broken code: no difference. 24,000 more with directives behind other tokens on their line: 22 differences, all of finding 3.
- RH5033 to RH5049 and RH7501 against `main` on all of these trees: no difference, no analyzer threw. The case `12-implementer.md` names (a missing token that carries skipped text) did not occur; its new reading matches the compiler's, as stated there.
- Time in milliseconds for 250 / 500 / 1000 / 2000 comments:

| Input | `main` | `2732875` | Head |
|---|---|---|---|
| RH5038, `/** a */` in an argument list | 5 / 9 / 17 / 33 | 14 / 47 / 43 / 90 | 2 / 3 / 5 / 9 |
| RH5038, `///` in an argument list, `None` | 2 / 3 / 5 / 9 | 4 / 10 / 35 / 129 | 1 / 2 / 3 / 6 |
| RH5036, `///` in front of a statement, `None` | 2 / 2 / 4 / 6 | 3 / 9 / 33 / 131 | 1 / 2 / 3 / 5 |
| RH3201, `///` per call of a chain | 1 / 1 / 3 / 4 | 3 / 9 / 29 / 109 | 1 / 2 / 4 / 7 |
| RH3201, `/** a */` per `+` of a sum | 0.4 / 0.4 / 1 / 1 | 2 / 5 / 15 / 55 | 1 / 1 / 2 / 4 |

  Linear on the head as well: joined empty comments, one comment over many lines, many blocks, long argument lists, skipped tokens. RH5036 on the sum, quadratic on `main`, is now linear. `///` lines without a separator in front of a member, `None`, stay quadratic as on `main`; without tiered compilation the head takes about 1.25 times as long, the same as `2732875`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `CommentBlockLines.AddCode` and `AddTriviaList` (`_isBehindCode`); RH3201-002, *follows code* | FC-002 | – | PR-introduced | Below a line that ends with a misplaced directive, a comment line is taken for a comment behind code, so the empty line next to it is reported. Details below | Let code whose last character is a line break end the line in `AddCode`; add a test |

### 3 — A comment below a misplaced directive counts as behind code

```csharp
class C
{
    void M()
    {
    } #endregion
    // First.
    //
    // Second.
    int _a;
}
```

- The head and `2732875` report the `//`; `main` does not. RH3201-002 demands that it is not reported: a line break outside any comment stands between the code and `// First.`. The offered fix removes the paragraph break.
- Cause: a directive that is not the first thing on its line (CS1040) becomes skipped text that carries its own line break. `SyntaxTriviaUtilities.EndsLine` knows that line break for directives and disabled text, not for skipped text, so `_isBehindCode` stays set.
- Medium, not high: the code does not compile, and the diagnostic goes away once the directive is moved. It reaches the user while typing or in a build with that error. `scripts/apply-fix.sh` refuses such a fixture, so the result comes from the harness.

Class: what ends the line between code and the next comment.

| Member | Result |
|---|---|
| `} #endregion`, `M(); #endregion`, `int _a; #if true`, `/* a */ #region a`, a lone `#` behind code; comment on the next line | fails |
| the same in front of a joined block (`// First.`, `/*` break `*/ /* */`) | fails: the last comment is reported too |
| the same with a blank line below the directive | holds |
| directives at the start of a line, disabled text, `///` comments, other skipped tokens | hold |

With `_isBehindCode` set in `AddCode` only when the span does not end with a line break, in a copy, the 22 differences are gone and no new one appears.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Joined lines hold only empty comments (`JoinLines`, `_isNoParagraphBreak`) | from the first joined line to the comment's line, carried on in document order | RH3201-002, *lines that empty comments join* | agrees; at most one multi-line comment starts and one ends on a line, so the order of the pass is enough | ok |
| Line above the joined lines (`_joinedLinesAbove`) | the line in front of the first joined line | RH3201-002 | agrees, also on the first line of the file and with blank lines inside the comment | ok |
| Token starts a declaration (`GetDeclarationStartingWith`) | start position of each parent | `main`'s lookup of the first token | agrees on all trees above | ok |
| Comment follows code (`_isBehindCode`) | from the last code to the comment | RH3201-002, *follows code* | differs behind a misplaced directive; `09-auditor.md` called this row ok | finding 3 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which empty comment is a paragraph break, joined lines included | `CommentBlockLines` | one owner |
| Which comment documents a declaration | `CommentPositionUtilities`; used by `CommentBlockLines`, `CommentPositionAnalyzerBase`, RH5034, RH5048 | one owner |
| How analysis cost is measured in the two cost classes | `AnalysisCostVerifier` on `LinearCostVerifier` | one owner; the former private copy is gone |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmptyCommentsBehindAnEmptyCommentOnSeveralLinesAreLeftAsTheParagraphBreak`, `FixesOfSeveralBlocks...` | RH3201-002, SHARED-FIX-002 | another diagnostic, or another text after the single fixes or one Fix All application | `VerifySingleFixesAndFixAll`: exact markup, exact text, one application in document, project, and solution, LF and CRLF | adequate |
| `EmptyCommentsOnTheLinesOfAnEmptyCommentOnTwoLinesAreReportedAndRemoved` | RH3201-001, SHARED-FIX-002 | the same | same helper | adequate; the shape `14-spec-checker.md` notes as not covered takes the same branch as "Text in front", and the oracle covers it |
| `EmptyCommentBehind...IsNotReportedNextToACommentLine`, `...IsReportedAtAnEdgeOfTheFile` | RH3201-002, RH3201-001 | a missing or an extra diagnostic | `VerifyDiagnostics` | adequate |
| six cost tests in two classes | FC-046 | ratio above 20 at eight times the size | `AnalysisCostVerifier`; `11-test-implementer.md` records ratios of 61 to 63 before the repair and at most 7.8 after, and the harness confirms both sides | adequate |
| the row removed from `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines` | third answer | – | its new value is a row of the first test | adequate |

Every changed expected value is decided: `_a` to `_c` by the third answer, `_d` by decision 14, `_e` by decision 13, taken as the maintainer asked. Finding 3 has no test.

## Failure classes dismissed

- FC-001, FC-003, FC-005, FC-019, FC-020, FC-021, FC-022, FC-027 — each new guard compared with the oracle on both sides of its boundary; the one difference is finding 3.
- FC-007 — a comment left over at an edge of a block needs a second application, settled by decision 6; the repair adds no other case.
- FC-008 — finding 1, closed.
- FC-015, FC-016 — one owner per policy (above).
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the expected values follow from the spec.
- FC-031 — every changed summary describes the new code, except that finding 3 contradicts the one of `_isBehindCode`; no `TODO`, no tracker number.
- FC-046 — finding 2, closed; no new walk grows faster than its input.
- FC-044 — no computed result is modelled.
- FC-004, FC-006, FC-009, FC-018, FC-023 to FC-026, FC-028 to FC-030, FC-036, FC-045 — the code fix is unchanged; nothing is rewritten, renamed, or typed.
- FC-010 to FC-014, FC-032, FC-038, FC-039, FC-041 to FC-043 — no formatter phase or precheck shape is involved.
- FC-037 — the lane needs no text-only proof.
- FC-040 — retired.

The repair adds no type and stays inside its two findings.

## Architecture findings

_None._ Finding 3 is local: one owner, one missed line break.

## Hints

- RH5034 asks `IsDocumentingComment` for every earlier comment of the gap. With many `///` lines separated by `//` in front of one member, that is quadratic on the head and was cubic on `main` (2,000 pairs: 0.5 s against 24 s). Older than this run, which improved it.

## Follow-up candidates

_None new._ The one in `00-lead.md` stands.
