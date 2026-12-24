Role: spec checker
Commit: 2b1a23b
Verdict: findings

The prompt carried no intended fix, suspected cause, or verdict. It named two known test gaps (both confirmed, findings 1 and 2) and the places to compare.

## Findings

All findings are missing tests (check 7). No spec, change doc, or user documentation text was found to disagree with another or with the output. For findings 1, 3 to 6, 8, and 9, the formatter of this tree gave the output the spec states on a fixture outside the repository, so each is a coverage gap only; findings 2 and 7 were not run as a fix or an assertion (see the rows).

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 7 | FMT-BREAK-044, *A missing space* | `{a,  /** d */5}` to `{a,  /** d */ 5}` in a C# 10 interpolation has no test (known gap). The rows of `SpacesNextToDocumentationCommentInInterpolationDependOnTheLanguageVersion` hold the two halves separately, none this shape | test implementer |
| 2 | 7 | FMT-USING-006, *The spaces* | "The code fixes ... leave that `// b` touching the directive" (`using System.Text;/** a */// b`) has no test (known gap). `SpacesInFrontOfACommentThatMovesAwayGoWithIt`, row `No space`, covers whole-document formatting only. Not run here as a fix; 17-spec-author.md reports the output | test implementer |
| 3 | 7 | FMT-BREAK-044, *In front of the comments* | "also behind a comma that takes no space next to code" has no test: `$"{typeof(int[,    /** d */])}"` under C# 10 stays | test implementer |
| 4 | 7 | FMT-BREAK-044, last bullet paragraph | "The gap behind a label's colon is the exception; FMT-SPACE-042 decides it there too" has no test: `L:    /** d */    ;` in an interpolation under C# 10 | test implementer |
| 5 | 7 | FMT-SPACE-008, second paragraph | "A comment the next token carries, as a `/** */` comment is, is no exception" has no test for a comma that takes no space next to code: `typeof(int[,/** c */])` to `typeof(int[, /** c */])`, replacing the old exception | test implementer |
| 6 | 7 | FMT-SPACE-042, *A comment in the gap* | "and so does a `///` comment there": `H:/// c` to `H: /// c` has no test | test implementer |
| 7 | 7 | FMT-DOC-001 second paragraph, FMT-DOC-003 | A comment behind code that a **directive** (not an ordinary comment) detaches from a later documentation comment has no formatter test: `int _a; /// a`, `#pragma warning disable CS0618`, `/// b`, `int _b;` stays. Only the ordinary-comment half is tested (`CommentDetachedByAnOrdinaryCommentAndCommentInFrontOfANamespaceStay`) | test implementer |
| 8 | 7 | FMT-DOC-013, last paragraph | "one that FMT-USING-006 puts on a line of its own is moved with its text as written when this requirement covers it" has no test: `using System.Text; /// <summary>a` sorted to the end in front of a type. FMT-DOC-013 carries no new test at all | test implementer |
| 9 | 7 | FMT-DOC-015 bullet 2, FMT-DOC-014 | Both say "property or indexer". Only the property is tested (`GetOnlyPropertyWithTheCommentInFrontOfItsClosingBraceIsKept`); an indexer with `/** s */` in front of its accessor list's closing brace has no test | test implementer |

Requirements of the diff with no newly tagged test, for which no further finding follows: FMT-BLANK-018, FMT-USING-010, SHARED-USING-011 (their new sentences are exercised by the tests tagged FMT-DOC-014, FMT-USING-006, and SHARED-USING-008), FMT-DOC-012 and FMT-PIPE-029 (wording of behavior that existing tests hold), FMT-PIPE-026 (`Why` only), FMT-STRUCT-006 (held by the tagged tests of `ExpressionBodySemicolonCommentTests`).

## Checked

1. ok. Change doc present, `Accepted`, has `Visible output changes`; its `Decisions` hold answers 1 to 18, matching the five batches in 00-lead.md; entries 16 and 14, which rest on lead decisions 4, 5, and 16, have their own subsections. Its `Affected requirements` row equals the set of requirements the diff changes. The input, *Before*, and *After* blocks were compared with the CLI formatter of `origin/main` and of this tree; code-fix *Before* blocks and analyzer report claims were not run.
2. ok. The example blocks of the changed requirements match the formatter (FMT-BREAK-044 under C# 10 too); the blocks that differ are violation examples of analyzer and diagnostic requirements.
3. ok. FMT-DOC-014 and FMT-DOC-015 are new, in the ledger at their sorted position.
4. ok. `KeptDocumentationComments` is in the FMT-DOC header and in `sdd/specs/README.md`; `SpecConsistencyTests` pass with the architecture project.
5. ok. No rule page needed a change; the pages of RH7207 and RH8301 to RH8307 do not contradict the new behavior.
6. ok. Both output questions of 17-spec-author.md are decision 16; every other follow-up is under `Follow-up candidates`.
7. Findings 1 to 9. `scripts/test.sh --project architecture -p:RunAnalyzers=false`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367, Duration: 1 m 4 s - Reihitsu.ArchitectureTests.dll (net11.0)`. Without that property the build fails, see *Note for the lead*.
8. ok. The table rows whose listed tags are not all on the method are tests whose input later moved to `/* a */` or whose expectation changed, so they no longer verify the missing ID.
9. ok. Only `sdd/work/doc-comments-behind-code/`.

## Note for the lead

Not a finding of this run. `scripts/test.sh --project architecture` on this tree fails while building: `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs(202,82): error S1172: Remove this unused method parameter 'syntaxTree'`. The file is identical to `origin/main` (last changed in 31e55b9, merged behind the cleaner pass). Whether `origin/main` alone fails the same way was not built here.
