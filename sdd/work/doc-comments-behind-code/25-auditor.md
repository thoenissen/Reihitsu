Role: auditor
Commit: 7252c77372ebf0e4b19a696a161fe1bf1434a63e
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Whole run

The three issues share one mechanism, so the sections below cover the whole tree.

- thoenissen/Reihitsu#962: addressed. Its positions behaved as specified in the checks below; finding 1 is one position that does not converge.
- thoenissen/Reihitsu#1533: addressed; no finding of its own.
- thoenissen/Reihitsu#2111: addressed; no finding of its own.
- Findings 2, 3, and 5 come from FMT-USING-006; finding 4 concerns every position.

## Scope

Head `7252c77372ebf0e4b19a696a161fe1bf1434a63e`, base `origin/main` `59db1c6e98c9731537eb5e6e420be1e1dc5109d3`, which is an ancestor of the head. Full audit. `scripts/lane-check.sh behavior-change`: confirmed.

- Read: the whole `src` diff, the unchanged code it calls, the change doc, the three issues, and the handovers 00, 03 (first part), 11, 15 to 19, 21 to 24. Not read: 01, 02, 04 to 10, 12 to 14, and 20.
- Taken from others: the green Release build and the project results are those of `23-cleaner.md`. No `scripts/build.sh` or `scripts/test.sh` run of my own, so `timing.log` has no line of mine.
- Own inputs, one shape per file, outside the repository:
  - About 40,000 generated documents: 20 or more comment variants in every token gap of statement, member, type, initializer, query, and long-line templates; LF and CRLF; second pass; comments, directives, and tree compared; output compared with the same comment written as an ordinary one.
  - About 10,000 node-level calls (`FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`): no exception, no syntax error, no lost comment.
  - 2,590 generated using blocks; the same inputs on a build of `main`; `scripts/apply-fix.sh` for RH3202, RH5205, RH5404, RH5405, RH5417, RH7101, RH7201, RH7203, RH7207 (RH5205 and RH5405 did not report on my fixtures, so their fixes were not exercised).
- Result besides the findings: no exception, no syntax error, no lost comment or directive, no LF/CRLF difference.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `EndOfLineWhitespace.StripBeforeFollowingLineBreak` with `TrailingCommaRemovalUtilities.PreserveSeparatorTrivia` | FC-010 | – | PR-introduced | Not idempotent (FMT-PIPE-004, FMT-CLEAN-010). See *Finding 1* | Strip every trailing whitespace trivia, not only the last one; add tests |
| 2 | high | `UsingTrailingTriviaBuilder.CreateTrailingTrivia` with the trivia the documentation-comment phase leaves | FC-010 | – | PR-introduced | Not idempotent (FMT-PIPE-004, FMT-CLEAN-010). See *Finding 2* | Do not carry whitespace-only trivia behind the inserted line break; add tests |
| 3 | high | `UsingLeadingTriviaBuilder.InsertDocumentationLines` | FC-010 | – | PR-introduced | The using phase returns a tree its text does not parse back to (FMT-PIPE-021); one member is not idempotent. See *Finding 3* | Build the joined `///` run by parsing its text; or refuse the class, which the owner decides; add a test with a `///` lead |
| 4 | medium | `KeptDocumentationComments.ReplaceTrivia` | FC-046 | – | PR-introduced | Time grows with the square of the number of kept comments. See *Finding 4* | Use the existing `TokenRewriter.RewriteTokens`; add a cost test |
| 5 | low | `UsingDirectiveOrderingRewriter.CreateLeadingTriviaOfLaterDirective`, inline comment above the last `if` | FC-031 | – | PR-introduced | The comment says the documentation-comment phase writes a line break when it moves a `/** */` comment behind a directive. That phase no longer moves it. The branch also changed nothing in 2,600 generated using blocks when switched off, so it may be dead | Delete the branch if the tests stay green, otherwise correct the comment |

### Finding 1

```csharp
enum E { A, B /** d */ , }
```

The first pass writes `    B /** d */ ` with a trailing space; the second pass removes it. `main` wrote the clean line at once. The comma's trailing space lands beside the space in front of the comma, and the cleanup strips only one of the two.

- Fails: an enum, also with one member, and with `/** d */ /* c */`; collection, dictionary, and nested object initializers whose brace gets its own line; an array initializer laid out on several lines.
- Holds: an array initializer on one line; no space in front of the comma; a line break behind the comma; another comment behind the comma.
- Fails on `main` too: the same with `/* d */` or with no comment (`enum E { A, B , }`). The suggested change covers these.

### Finding 2

```csharp
using System.Text; // l
using System.Linq; /// s
class C { int _a; }
```

The first pass leaves a line that holds one space between `using System.Text; // l` and `/// s`; the second pass empties it. `main` was clean at once.

- Fails on `main` too: `/** s */` in place of `/// s`; `using System.Linq; class C`; `using System.Linq; /* s */ class C`; the same in front of a namespace.
- Holds: `/* l */`, `/// l`, or no comment behind the directive that becomes the last; no space in front of `/// s`; a namespace behind `/// s`.
- `DelimitedDocumentationRelocationPhaseTests` pins that the documentation-comment phase leaves the whitespace for the cleanup phase, so a repair in the using phase touches less.
- The RH7203 fix writes the same one-space indentation of `/// s` as on `main`; that is not part of the finding.

### Finding 3

```csharp
using System;
/// v9
using System.Text; /// a9
using System.Linq;
class C { int _a; }
```

The text is right and stable: `/// v9` and `/// a9` above `using System.Text;`. The tree holds two documentation comments where the text parses as one. `main` did not have this for this input.

The member that shows in the output is an element split over both comments, `/// <summary>x` above and `/// y</summary>` behind the directive: the first pass leaves the two lines, the second writes the four-line summary. `main` is stable there. That member is far-fetched; it alone would not justify source growth.

Holds: a `//` lead, a `/** */` comment on either side, no lead. `CommentPlacedAboveItsDirectiveGoesBelowTheCommentThatLeadsTheDirective` covers only a `//` lead.

### Finding 4

A method with N lines `a++; /// x`, wall time in seconds, one run each, start-up included:

| N | Head | `main` | Same with `// xx`, head |
|---|---|---|---|
| 2,000 | 4.3 | 1.7 | 1.0 |
| 4,000 | 18.1 | 2.6 | not measured |
| 8,000 | 91.4 | 5.1 | 2.4 |

`/** x */` behaves alike (8,000: 74.5 against 5.3). Comments that document a declaration are not affected (8,000 fields with `/// x`: 6.3 against 6.9). `ReplaceTrivia` calls `ReplaceTokens` with one entry per comment, twice per phase that settles. The summary of `TokenRewriter` names this cost and exists to avoid it. With `TokenRewriter.RewriteTokens` in a scratch copy, 8,000 took 5.2 s and the output for 2,000 was byte-identical. The scratch copy also used `SyntaxTokenNavigationUtilities` for the neighbour lookups in the same class; that change alone did not help.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Comment documents a declaration | the leading trivia of the token that carries it, and the token's place in its declaration (`DocumentingCommentUtilities`) | `DocumentationCommentUtilities.IsKeptBehindSource`, `IsLeftAsWritten`, RH8301 to RH8307 | They read the same owner | ok |
| Comment stands behind code | the comment and the source text in front of it on its line | `KeptDocumentationComments.Settle` | Same predicate | ok |
| Comment belongs to the directive in front (FMT-USING-006) | the trivia between two directives (`CountTriviaTrailingPredecessor`) | RH7207, `HasBlankLineAbove`, `IsLedByComment` | Agree: no RH7207 report on formatter output in the generated set | ok |
| Whitespace in front of a line break is removed | one trailing whitespace trivia (`StripBeforeFollowingLineBreak`) | the phases that leave whitespace for the cleanup | Disagree when two whitespace trivia, or a comment and an inserted line break, meet | findings 1 and 2 |
| Blank line below comments behind `{` | the trivia run behind the opening token | SHARED-BLANK-011, RH5020 | Agree | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What documents a declaration | `Reihitsu.Core/DocumentingCommentUtilities.cs` | one owner |
| Which comment is treated as ordinary | `DocumentationCommentUtilities.IsKeptBehindSource`, read by `KeptDocumentationComments` and the RH83xx analyzers | one owner |
| Which directive a trailing comment belongs to | `Reihitsu.Core/UsingDirectiveOrderingUtilities.cs`, read by the using phase and the RH72xx rules | one owner |
| Rewriting many tokens in one walk | `TokenRewriter`; `KeptDocumentationComments.ReplaceTrivia` does not use it | finding 4 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The five new classes under `Regression/DocumentationComments/` and `UsingDirectiveDocumentationCommentTests` | exact output, LF and CRLF, second pass, each phase alone | any differing character or an unstable phase | `AssertRuleResult`; `DocumentationCommentOrdinaryTwinTests` also requires a supported input | as strong as the guarantee; the members of findings 1 to 3 are missing |
| `DelimitedDocumentationRelocationPhaseTests` | which comment the phase moves | a line break added or missing | `AssertMoves`, `AssertUnchanged` | adequate; changed expectations follow FMT-DOC-001 to FMT-DOC-003 |
| `DelimitedDocumentationBlankLineConvergenceTests`, `DelimitedDocumentationBeforeBlockStatementTests` | the comment stays behind the code | the comment moves | `AssertRuleResult` | adequate; renamed, none dropped without a replacement |
| `UsingDirectiveOrderingRewriterTests` | the split stands behind the comment | the comment changes its directive | `Assert.AreEqual` on one phase | adequate |
| Tests of RH3202, RH5403, RH5404, RH5417, RH6025, RH7201, RH7207, RH8301 to RH8305, RH8307 | reported or not, exact fix output | an extra or missing diagnostic | the repository's `Verify` | adequate |
| Cost of many kept comments | time no worse than the replaced code | quadratic growth | none exists | finding 4 |

I read the changed tests by name, expectation, and helper, not every line. No test method was lost: no changed test class has fewer test methods than on `main`. For the visible outputs I compared head with `main` on 4,094 generated inputs; every kind of difference matches a maintainer answer or a change-doc entry, so there is no `undecided output` finding.

## Failure classes dismissed

- FC-001, FC-002, FC-003: guard scope above; both sides of each boundary were generated.
- FC-004, FC-005, FC-019, FC-020, FC-021: comments and directives compared on every generated input; none lost.
- FC-006, FC-022, FC-027, FC-029: no syntax error in any output; interpolations, nested and multi-line forms were in the templates.
- FC-007, FC-008, FC-009, FC-030: the fixes run converged in LF and CRLF; the change adds no code action.
- FC-011: no new loop.
- FC-012: covered by the second pass; findings 1 and 2 are leftovers, not two phases undoing each other.
- FC-013, FC-014: RH5xxx to RH7xxx and RH8301 to RH8307 compared on 280 outputs; no conflict caused by the change.
- FC-015, FC-016, FC-042: policy ownership above; no private copy found. The branch in finding 5 is the only leftover guard found.
- FC-017, FC-034: assertion adequacy above.
- FC-028: node-level calls differ from the ordinary twin only where decided, or by whitespace at the end of the target's last line.
- FC-032: `23-cleaner.md` measured on this tree.
- FC-033: fixtures ran through the shipped entry points in both line endings.
- FC-035: expected values were checked against the requirements by the spec checker (24).
- FC-038, FC-039, FC-040, FC-041, FC-043: the change declares no shape, and inputs were refused exactly when their ordinary twin was.
- FC-018, FC-023, FC-024, FC-025, FC-026, FC-036, FC-037, FC-044, FC-045: the change renames nothing, reads no types, resolves no token by text, and is not text-only.

## Architecture findings

_None._ Findings 1 and 2 share the decision of who removes the whitespace a moved line break leaves. FMT-CLEAN-010 already gives it to the cleanup phase; its implementation is short of that in two shapes.

## Hints

- `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs` is the only file outside the run's subject; decision 20 covers it.
- Deferred entries whose *Output today* is no longer true on this head: `doc-comment-in-front-of-embedded-statement-moved`, `doc-comment-behind-goto-label-colon-moved`, `doc-comment-before-interpolation-alignment-comma`, `blank-line-below-comment-behind-doc-comment-before-closing-brace`. In `doc-comment-between-case-label-and-section-block`, the output still holds, but its statement that the comment moves with any other first statement does not. The register's README lets only the maintainer drop an entry.
- `doc-comments-separated-by-blank-line-at-end-of-file` has the same symptom as finding 3 in another phase.

## Follow-up candidates

- The members of findings 1 and 2 that already fail on `main` with an ordinary comment or none. A repair at the suggested places closes those of finding 1 and, if made in the using phase, probably those of finding 2. Facts for the filter: idempotency only, no code damaged, corpus not searched.
