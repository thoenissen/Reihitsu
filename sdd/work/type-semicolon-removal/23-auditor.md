Role: auditor
Commit: 713289a930b6b8431b7e5c7d70043c7715fdddb7
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: 713289a930b6b8431b7e5c7d70043c7715fdddb7. The checkout is at this commit and the tree is clean.
- Base: `origin/main` 708a1042baddd120bd0c4789c3b758218ed9c9e3. `git ls-remote` gives the same SHA as the prompt, and it is an ancestor of the head (merge 5d51201).
- The merge brought only main's accessor-list work. `git diff 708a104 713289a -- sdd/specs/requirement-ids.txt` shows only this run's IDs, so the ledger was merged without loss.
- Repair delta against d40b0e2f280492ad68dc170c4901a136f72cebe1 (audit `17-auditor.md`), the main merge excluded: `git diff d40b0e2 6e85592`. It matches handovers 18–22:
  - spec: the FMT-STRUCT-031 bullet *A comment or directive that ends its line*, one `Why:` sentence, class `E`, and two new examples;
  - change doc: *What*, *Why*, the visible-output example, the *Decisions* entry for question 12, and one rejected alternative;
  - production: `BuildRemainingTrivia` in `DeclarationClosingBraceSemicolonRemovalTransform.cs`. The condition `IsKind(SingleLineCommentTrivia)` becomes `endsAtLineBreak == false`, and the summary and inline comment are rewritten;
  - tests: `DeclarationClosingBraceSemicolonRemovalTests.cs`, one value changed and six methods added.
- The scope did not grow. The spec change is the repair of #4 on answer 12, and no other surface was touched.
- `scripts/lane-check.sh behavior-change`: confirmed.

Evidence:
- 23 whole-document fixtures, LF and CRLF, each paired with the same input without the `;` as an oracle (92 files). All were formatted with `scripts/format.sh --force`, then formatted a second time: 0 of 92 files changed.
- Every fixture equals its oracle except `c14`, an artifact of the oracle (see Hints).
- The fixtures:
  - a multi-line comment and a `/** */` behind the brace with the `;` on the next line;
  - whitespace behind the comment;
  - `/* h */`, `///`, or `//` behind the `;`;
  - an indented `;`;
  - a directive above or below the comment;
  - enum, record, struct, and block-scoped and file-scoped namespace parents;
  - a nested type with a field behind the `;`;
  - a `;` followed by an enclosing `}`;
  - the end of the file;
  - a `/*⏎*/` comment;
  - blank lines around the `;`.
- They are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/a23/` (`gen.py`, `semi*/`, `nosemi*/`, `p1/`, `p2/`).

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 4 | closed | Answer 12 (B) decided the output. Each member #4 listed now equals the oracle under LF and CRLF:<br>• `/* g */⏎; class E`: spec example, class `E`;<br>• `/* g */⏎; // h`: row 1 of `DelimitedCommentThatEndsItsLineKeepsOneLineBreakInFrontOfTheSemicolon`;<br>• the multi-line comment: both-sides example, class `B`;<br>• `/** g */`: class `C`, and in all three documentation modes;<br>• the answer-10 shape and its namespace form: `SpecificationExampleOfEmptyTypeBehindADelimitedCommentThatEndsItsLine`.<br>The members #4 listed as holding still hold and are pinned: class `D`, class `F`, `BlockCommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes`, and the round-1 tests. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Keep one line break behind the nearest comment in front of the `;` (`endsAtLineBreak == false` plus `FindIndex(EndOfLineTrivia)`) | The brace's trailing trivia plus the `;`'s leading trivia. The span runs from the last trivia that is neither whitespace nor a line break up to the `;`. By construction it holds only whitespace and line breaks, so a line break found there lies between the comment and the `;` | `SyntaxTriviaUtilities.EndsWithLineBreak` (Core) for `///` under Parse and Diagnose, directives, and disabled text, which carry their line break inside the trivia. The spec bullet: "a line break lies between it and the semicolon" | Agree. The two branches now split by the cause (where the line break sits), not by comment kind. The last trivia in front of the `;` can be:<br>• `//`, or `///` under None: the new branch, as before;<br>• `/* */` or `/** */` in any mode: the new branch (the #4 change);<br>• a directive: it always ends with its line break, because the `;` follows it on a later line;<br>• disabled text: never last, because a directive follows it.<br>Both sides are tested: the comment ends before the `;`'s line, or on it (class `F`, `DelimitedCommentThatEndsOnTheSemicolonsLine…`) | ok |
| Drop whitespace and the line break behind the `;` once a line break stays in front | The `;`'s trailing trivia up to the first trivia that is not whitespace | Lexer (trailing trivia ends at the first line break); `CleanupPhase` for whitespace at the end of the file | Unchanged from d40b0e2; it now also runs behind a delimited comment that ends its line. End-of-file rows with and without a final line break pass | ok |
| Which trivia trails the brace and which leads the next token (`CountTrailingTrivia`) | The remaining trivia up to the first line break | The parser's split for the text without the `;` | Unchanged. A comment behind the brace (`} /* a⏎ b */⏎;`) and its line break now trail the brace, as in the oracle. `/** */` never trails (`c02`) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A trivia ends its line | `rg -n "EndsWithLineBreak\|EndsLine\b" src` finds Core `SyntaxTriviaUtilities.EndsWithLineBreak` and `EndsLine`. Their users are the transform, `SyntaxTokenPositionUtilities`, and `HasCommentDirectlyAbove`, which applies the same split: no inner line break means one sibling line break. `UnifiedDiffWriter.EndsWithLineBreak` is a string helper for another decision. The transform's sibling-line-break search is local to the gap it rebuilds, and no Core helper answers "a line break follows this trivia within this list" | one owner per case |
| The declaration's own `;` behind its closing brace; trivia in the gap | `IsSemicolonBehindClosingBrace` and `HasMeaningfulTriviaInFrontOfSemicolon` (Core). The repair does not touch them | one owner (unchanged since `17-auditor.md`) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective` (class `E` value) | Code behind the `;` follows an own-line `/* */` on the next line, with FMT-BLANK-011's blank line above it | The #4 join `/* g */ class E`; a missing blank line | `AssertRuleResult`: exact output, LF and CRLF, a second pass, phase stability, and the FMT-PIPE-021 round trip | adequate |
| `SpecificationExampleOfBothSidesOfADelimitedCommentThatEndsItsLine` | Both sides of the boundary in one example:<br>• it holds for a multi-line comment, for `/** */`, behind the brace, and with `//` behind the `;`;<br>• it does not hold for a comment on the `;`'s line | A join on the comment's line (`B`, `C`, `E`); a line break invented behind a comment on the `;`'s line (`F`) | `AssertRuleResult` | adequate (FC-003, both sides) |
| `SpecificationExampleOfEmptyTypeBehindADelimitedCommentThatEndsItsLine` | Answer 10 with answer 12: FMT-STRUCT-017 converts both types, and the comment keeps its line, at top level and in a namespace | `/* g */ class B;` joined; wrong indentation | `AssertRuleResult` | adequate |
| `DelimitedCommentThatEndsItsLineKeepsOneLineBreakInFrontOfTheSemicolon` (10 rows) | Exactly one line break behind the comment. A blank line in front of the `;` goes; a blank line behind the `;`'s line stays; FMT-CLEAN at the end of the file | A join, an extra or missing blank line, a round-trip failure, the end of the file differing with and without a final line break | `AssertRuleResult` | adequate |
| `DelimitedCommentThatEndsOnTheSemicolonsLineKeepsWhatFollowsTheSemicolonOnItsLine` (2 rows) | The other side: no line break is invented | A line break inserted behind `b */` or `/* g */` | `AssertRuleResult` | adequate |
| `ClassBehindTheSemicolonFollowsADelimitedDocumentationCommentOnItsOwnLineOnTheNextLine` (None, Parse, Diagnose) | `/** */` keeps its line in every documentation mode (FC-040) | A join in any mode | `AssertRuleResult` with parse options | adequate |
| `ClassBehindTheSemicolonFollowsADelimitedCommentOnTheNextLineInsideANamespace` | The same cell one level deeper | Wrong indentation or a join | `AssertRuleResult` | adequate |

Check 10 for the values the repair adds or changes:
- Class `E`, classes `B`, `C`, and `E` of the both-sides example, the empty-type example, the namespace and documentation-mode tests, and rows 1, 5, 6, 7, and 8 are answer 12 (B): the output of the same code without the `;`.
- Row 2 (a blank line in front of the `;` goes) is answer 4, as for `//` in round 1.
- The end-of-file rows are FMT-CLEAN-005 and FMT-CLEAN-006, unchanged requirements.
- Class `D` (`} /* d */⏎class D`) matches `}; /* a */ class D` → `} /* a */⏎class D`, pinned since round 1 under answer 5.
- Class `F` (`/* g */ class F`) and the two other-side rows did not change from d40b0e2, and each equals the oracle that answers 10 and 12 chose. The change doc shows them under the new visible-output example. Nothing is undecided.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-015: see *Guard scope* and *Policy ownership*. The qualifier "a line break lies between it and the semicolon" is the explicit `FindIndex` over exactly that span, and both sides are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: re-walked the matrices *Both sides of a removed token* and *Trivia in a gap* on the changed branch:
  - in front of the `;`: `/* */` on one line and on several, `/** */`, `/*⏎*/`, and a comment behind the brace or on its own line, with a directive above or below it;
  - behind the `;`: nothing, whitespace, a line break, code, `/* */`, `//`, `///`, and an enclosing `}`;
  - at top level, nested, in a block-scoped or file-scoped namespace, and at the end of the file.

  No comment, directive, or disabled text is lost or reordered.
- FC-006, FC-022–FC-025, FC-029, FC-036: the repair rewrites no token, literal, identifier, or modifier.
- FC-007, FC-008, FC-009, FC-030, FC-043: no code-fix condition changed. Targets with trivia between their own `}` and `;` stay withheld (RH5110-005, RH5404-004, SHARED-EMPTY-005).
- FC-010, FC-033: every fixture ran under LF and CRLF, and a second pass changed 0 of 92 files. The tests check CRLF through `AssertRuleResult`.
- FC-011, FC-012: single-pass rewriter. The kept line break is not removed by a later phase (stable outputs), and the transform writes no blank line (FMT-STRUCT-026); FMT-BLANK-011 adds it.
- FC-013, FC-014: no rule reports the new output.
- FC-016, FC-027: parents re-walked: compilation unit, block-scoped and file-scoped namespace, a nested type in a class, enum, record, and struct (fixtures `c09`–`c12`, `c17`, `c18`, `c22`, `c25`).
- FC-017: see *Assertion adequacy*.
- FC-028, FC-041: the branch is shared by every entry point. At a node-level entry point the token behind an inner `;` lies inside the node, and the repair adds a line break only inside the gap it rebuilds. The withheld node-level case is unchanged.
- FC-031, FC-037: the method summary and the inline comment describe the new condition and the end-of-file whitespace, which addresses the wording hint of `17-auditor.md`. The test summaries match their bodies. No `TODO` and no tracker number.
- FC-032: the implementer's full project runs (formatter, analyzer, core, architecture) were made on the compiled change 6c7f351. Later branch commits are text only. The merged main commits touch accessor-list layout, which does not meet this transform. The lead's post-merge build and architecture run are green, and the validator runs the default set.
- FC-034, FC-035: the expected values come from the spec and from the oracle without the `;`, which `19-test-implementer.md` formatted at a head the branch does not reach. They were not taken from the patched code.
- FC-038, FC-039, FC-042: no shape is declared unsupported.
- FC-040: covered in all three documentation modes. `/** */` under Parse is `MultiLineDocumentationCommentTrivia` with a sibling line break, so it takes the same branch.
- FC-044: the branch reads the trivia kinds and sibling line breaks that the parser assigns. It models no computed result.

## Architecture findings
_None._

## Hints
- Fixture `c14` (`}⏎/* g */⏎;⏎/* h */⏎class E`) gives `/* g */⏎/* h */`, while my oracle gives `/* g */⏎⏎/* h */`. The oracle replaced the `;` with a space, which leaves a whitespace-only line, so the difference is an artifact of the oracle. The spec drops the `;`'s line (*What goes with it*, answer 4), as for `//` since round 1. The output is the same at d40b0e2: there, the line break behind the `;` was kept instead of the one in front.
- No test pins a multi-line delimited comment that starts behind the brace with code behind the `;` on the next line (`} /* a⏎   b */⏎; class E`, fixture `c01`). Its output equals the oracle and is stable. The branch reads neither the comment's text nor its position, and each axis is tested on its own (class `B` for a multi-line comment, class `D` for a comment behind the brace). This is not a finding.

## Follow-up candidates
_None._ The candidates in `00-lead.md` stand.
