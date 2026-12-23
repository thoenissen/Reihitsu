Role: auditor
Commit: 8f20259
Verdict: pass

No intended fix, suspected cause, or hoped-for verdict was received.

## Scope

Full audit of `dedcf31..8f20259`. `HEAD` is 8f202593, `origin/main` and `git ls-remote origin refs/heads/main` are dedcf313, and the merge base is dedcf313, so `main` is merged. The diff is what the handovers describe: two production files, three test files of the rule, `CostTestCategoryTests.cs`, the spec, the ledger, the change doc, and `sdd/work/`. `scripts/lane-check.sh behavior-change`: confirmed.

Read beside the diff: `CommentPositionUtilities`, `DocumentationCommentUtilities` (`HasOwnEndTag`, `IsWrittenBehindSource`), `DirectDocumentationSyntaxChecker`, `XmlDocumentationElementOrderingUtilities`, `AnalysisContextExtensions`, SHARED-COMMENT-001, SHARED-DOC-004, -008, -017, and the rule page.

Executed, with fixtures outside the repository, LF and CRLF alike:

- `scripts/apply-fix.sh RH8309` over three files with 18 reported comments: 0 `not-converged`, `no-progress`, `analyzer-failure`, `parse-error`, `invalid-result`, `line-ending-drift`. The comments still reported at the end are exactly those RH8309-006 and RH8309-007 leave without a fix.
- `scripts/apply-fix.sh --diagnostics-only RH8309` over the same files and over two files with suppressions.
- No `scripts/build.sh` or `scripts/test.sh` run: no finding turned on one, and `05` to `07` hold the results for this production code.

Requirements against the code:

| Requirement | Result |
|---|---|
| RH8309-001, -003 | Hold on a type, a type with a primary constructor, a `file` type, an enum, an enum member, an extension block, a property, a static constructor, an event with accessors, an `#else` branch, behind code, and at the start of a file with a byte order mark; one report each |
| RH8309-002 | Holds; an unknown name leaves the highest rank unchanged |
| RH8309-004 | Holds with elements that touch each other, tabs behind the `*`, trailing spaces, `/*` and `//` inside an element, lines with and without `*` in one comment, and an element that spans lines moved between a `/**` line and a later line |
| RH8309-005, SHARED-DOC-017 | Hold; the checks read every top-level node, custom elements included |
| RH8309-006 | Holds; a comment behind the end of a multi-line `/* */` on its line gets no fix |
| RH8309-007 | Holds, also for two `/** */` comments on one line: the first is sorted, the second stays reported |
| RH8309-008, SHARED-DOC-008 | Hold; the position comes from `GetDocumentingCommentsStart`, and the action is skipped with `DocumentationMode.None` |
| RH8309-009 | Holds; the block runs from the sorted element to its last custom element, and leading custom elements belong to no block |

The issue: both instances have a regression test, and the change doc is written. "No fix" for `/** */` and the rule page's two cases are replaced by the maintainer's answers 1 and 5 in `00-lead.md`; the pull request has to state both departures.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which comments are judged (`OnSyntaxTree`) | Every documentation comment in a token's leading trivia from `GetDocumentingCommentsStart` on | SHARED-COMMENT-001; the fix takes the first documentation comment of the declaration (`GetDocumentationComment`) | The fix's span is narrower on purpose (RH8309-007); it compares the reported comment itself, so it never sorts another one | ok |
| Which element counts (`GetFirstElementOutOfOrder`) | Direct children of the comment that are elements, by rank | `GetBlocks` reads the same nodes and the same rank | Same nodes, same names; a comment in block order has no element out of order, so one application clears the diagnostic | ok |
| What moves (`GetBlocks`) | From a sorted element to the end of its last custom element, the white space between them included | `CanReorderElements`: every top-level node is an element with its own end tag, an empty element, or white space | The guard covers the whole comment, so nothing but white space can be inside a block | ok |
| Comment starts its line (`IsWrittenBehindSource`, unchanged, now reached by `/** */`) | The line in front of the opening delimiter | RH8309-006 | Tokens and ordinary comments both withhold the fix; code behind the `*/` does not | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Order and tag names | `XmlDocumentationElementOrderingUtilities`; used by the analyzer and the fix only | one owner |
| Which comments document a declaration | `CommentPositionUtilities`; the analyzer calls it, no private copy | one owner |
| An element's own end tag; a comment behind source | `DocumentationCommentUtilities` | one owner each |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Spec examples of RH8309-001, -003, -008 and the declaration kinds | Exact spans reported, nothing else | A missing, extra, doubled, or shifted diagnostic | `Verify` | adequate |
| Fix tests for RH8309-004, -005, -006, -009 (LF, CRLF) | Exact output, no diagnostic left | A changed character, a second pass, a line-ending change | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| Withheld-fix tests for RH8309-005, -006, -007, SHARED-DOC-017 (LF, CRLF) | Reported, no action registered | An offered action | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyFixAllSortsTheFirstOfTwoReportedCommentsAndLeavesTheLaterOne` | Only the first comment changes | A changed later comment, or its diagnostic gone | `Verify` with markup in the fixed state | adequate |
| `VerifyDirectiveDetachesACommentOnlyInFrontOfALaterDocumentationComment` | Both sides of the boundary | A report above, or none below | `Verify` | adequate |
| `FixAllCorrectsEveryDiagnostic` | Three comments, both forms, one pass | A comment left unsorted | `BatchCodeFixTestsBase` | adequate |
| The two cost classes | Linear growth; output and count checked too | Ratio above 20 at eight times the size, parsing excluded; `04` measured 55 to 63 for a scan per comment | `LinearCostVerifier` | adequate |

Check 10: every changed or new expected value is decided by answers 1 to 4, 6, and 7 in `00-lead.md`, by SHARED-COMMENT-001, or by SHARED-DOC-017. The rule page is unchanged (answer 5).

## Failure classes dismissed

- FC-001, FC-002, FC-003 — see *Guard scope*; both sides of each boundary have a test.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the fix edits only spans inside one comment, so no ordinary comment, directive, or disabled text can be in them; a directive in front of the comment and an `#if` around it were run.
- FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 — no code token, literal, declaration, name, or type is read for the rewrite or written.
- FC-007, FC-008, FC-009, FC-026 — run and tested: one application per comment, disjoint spans, identical custom elements; an action is registered only when a block is out of order.
- FC-010 to FC-014, FC-028, FC-030, FC-038 to FC-043 — the fix calls no formatter, no formatter phase changes, and the order is content the formatter keeps (SHARED-DIAG-010).
- FC-015, FC-016, FC-044 — see *Policy ownership*; the documenting comments come from the existing owner. The rules that keep to `///` judge layout.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the issue's inputs are tested as written, and expected values come from the spec.
- FC-027 — elements over one and several lines, and nested elements, are covered.
- FC-031 — the summaries of `CanReorderElements`, `CreateReorderChanges`, `GetBlocks`, `GetFirstElementOutOfOrder`, and `OnSyntaxTree` describe the new code.
- FC-032 — the project results in `05` to `07` were gathered on the production code of this head.
- FC-037 — not a text-only change; no such claim is made.
- FC-046 — the analyzer visits each token once, reads the documentation start once per token, and walks up only while a node starts at the token, so each node is visited once. The fix is linear apart from a stable sort.
- Matrices: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Converted type*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, and *Tab width* do not apply. *Picking the last element*, *Parents of the handled node*, and *Cost on the analyzer path* hold as above.
- The switch from a node action to a tree action keeps suppression: `[SuppressMessage]` on a type, a type with a primary constructor, a field, a method, and an enum member, and `#pragma warning disable`, all silence the rule.

Check 11: no special case for a rare class was added; `/** */` runs through the conditions that exist for `///`.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
