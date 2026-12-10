# Lead — thoenissen/Reihitsu#1606

- Slug: `rh3201-safe-fix-inputs`
- Branch: `claude/sharp-ptolemy-gjlfgy` (session-designated)
- Draft PR: thoenissen/Reihitsu#2199
- Base at claim: `1cff47b916ac26b2b22b072d46e87634cba61e63`

## Issue

thoenissen/Reihitsu#1606 — labeled `agent-filed`: its goals are proposals. Milestone 1.8.0. No issue comments. It was filed from the review of thoenissen/Reihitsu#1599 (closed). The issue asks for three clarifications:

1. The generic-name requirements of RH3001 (RH3001-007), RH3005 (RH3005-008), RH3101 (RH3101-005), and RH3105 (RH3105-005). The issue calls them the "-004 requirements", which is wrong: the -004 requirements are the basic rewrites. The issue asks for the safe inputs the fixes rewrite today, such as a second `<` or `>` that cannot form a generic reading, to be stated.
2. RH3201-005 does not decide an empty comment at the start of a line followed directly by code, or an empty comment with code directly on both sides where the tokens would not merge. The issue calls this an output question.
3. RH3201-007 does not decide `return /**//**/a;`.

Done when: the requirements are in the specs, each has a covering test, and item 2 is decided.

## Intake check (on `main` at 1cff47b)

- Item 1 (text goal): each generic-name requirement already ends with "Where the code the fix writes parses with the same operators and operands as the code it replaces, this requirement does not withhold the fix." The spec states the safe side in general terms but shows no example of it. Whether tests pin such inputs is unchecked. The run goes on.
- Item 2 (`scripts/apply-fix.sh RH3201`): reproduces. `/**/+x;` and `/**/x++;` at the start of an indented line become `+x;` and `x++;` in column 0 (LF and CRLF). `return 1 /**/+a;` becomes `return 1 +a;`. No spec requirement decides it, so this is an output question.
- Item 3 (`scripts/apply-fix.sh RH3201`): `return /**//**/a;` becomes `return a;`. The behavior exists but no requirement states it. The run goes on.

## Lane

**behavior-change** (widened from tests after answer 1A, decision 1). Originally claimed as tests: The issue writes down existing behavior: spec clarifications and their covering tests. Item 2 is an output question. If the maintainer picks an output other than today's, production changes and the lane widens: to bug-fix when the new requirement only clarifies, to behavior-change with a change doc when intended behavior changes. That is decided after the answer.

Roles: spec author → skeptic → test implementer → cleaner → spec checker → validator. Implementer and auditor are skipped in the tests lane; they are added if the lane widens.

## Maintainer answers

- Output question 1 (an empty comment with only indentation in front of it and code behind it, `/**/x++;`, `/* */ x++;`, and the multi-line `/*` … `*/x++;`): the maintainer answered **1A**. The code keeps the indentation of the line the comment started on, and a space between the comment and the code is removed with the comment. The neighbouring shapes shown in the question keep today's output: `/**/x++;` in column 0 stays in column 0, `return 1/**/+a;` becomes `return 1+a;`, and `return 1 /**/+a;` becomes `return 1 +a;`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | After answer 1A | Lane after 1A | Widen tests → behavior-change, with a change doc for the new RH3201 requirement. The implementer and auditor are added | No requirement demanded keeping the indentation, so a requirement with new behavior is added (sdd/README.md, *When a change doc is required*) | The visible output is decided by answer 1A; the lane is internal | — |
| 3 | Spec author 02 | Three shapes not shown in question 1: `/**/ // note`, `/**/ /**/x++;`, and `/**//**/x++;` at an indented line start (today they land in column 1 or column 0) | They follow the answered pattern of 1A: the code or comment keeps the line's indentation (`// note`, `x++;` at the original indentation) | The reason of 1A ("the comment is removed and nothing else on the line moves") gives exactly one output for each shape | Decided by the answered pattern of 1A; to be listed in the PR's Review notes | 226e3a0 |
| 4 | Skeptic 03 | Fixing only the second comment in `        /**/ /**/x++;` (A today: `        /**/ x++;`; B: `        /**/x++;`) | A: write today's behavior down as a clarification. In RH3201-005 and RH3201-007, a comment in front of the reported comment counts as code | Today's output does not look wrong, and no requirement reads two ways, so this is a clarification (sdd/README.md, *Open questions*). Both readings converge on `        x++;` once both comments are fixed | Today's output is unchanged | — |
| 5 | Skeptic 03 | Architecture finding: the safe-side paragraphs of RH3001-007, RH3005-008, RH3101-005, and RH3105-005 restate the generic-name parse rule as token classes, which depend on context (`M(Max > G, B > y)` gets the fix, but `(Max > G, B > y, 1)` gets none) | Fix narrowly in the spec: name each safe-side example as a concrete form in its context and drop the generalizations | The rule must be stated in one place, and the code decides it by re-parsing (`RewriteParseUtilities.ParsesAsWritten`) | Spec wording only | — |
| 6 | Skeptic 03 | Internal choices: name SHARED-FIX-006 in the change doc, in RH3201-008's Why, and in the spec's `Uses`; correct RH3201-008's last sentence (RH3201-005 covers only a single-line comment alone on its line); leave a form feed in the indentation undecided | Take all of them | They are correct and keep the spec consistent | Wording only; a form feed in the indentation is a rare input | — |
| 7 | Skeptic 03 | The change doc's routing after the amendment | Accept the change doc. The fresh spec author sets `Status: Accepted` in the same pass as the amendment. No output question is open before the test implementer | Every visible output change is decided by answer 1A or its pattern (decision 3) | — | — |
| 8 | Test implementer 05 | Cell 14, `        /**/ //`: one Fix All application leaves an empty line, while the single fixes one after another remove the line (already so on `main`) | Take it in as an adjacent fix: the test keeps the line-removed expectation from SHARED-FIX-002 and the implementer makes it pass | Same component, likely small, has a test, and the run changes this line's output, so the convergence defect cannot be shipped (safety rail). If the fix needs more than a cheap check, the implementer reports it and the lead decides again | SHARED-FIX-002, an unchanged requirement, decides the output | — |
| 9 | Auditor 09, finding 1 (architecture) | The private `IsSpacesAndTabs` and the older walk-back loop copy the line-start decision that `FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart` (Core) owns | Change the structure in this run: use the Core helper for both branches. This does not use up a repair round. It is routed to a fresh implementer together with finding 2 | The narrow fix would keep a second statement of the rule; the change stays inside the run's component | Same behavior; the tests pin the outputs | — |
| 10 | Auditor 09, finding 2 | Dead condition in the `else` branch | Route to the implementer with finding 1 (repair round 1) | PR-introduced | Unreachable code; no output changes | — |
| 11 | Auditor 09, finding 3 | RH3201-008 words the trailing side as "spaces and tabs", but the code and RH3201-005 decide it on whitespace (`/**/\f` removes the line) | The spec author words the trailing side as whitespace, matching today's code (repair round 1) | A clarification of what the code does; nothing user-written is lost | The output is unchanged; the spec follows the code | — |
| 12 | Auditor 09, hint | Three private forward skips of spaces and tabs (RH3201, RH5104, RH5107) and no Core owner | Follow-up candidate | A structural cleanup across components outside the run | — | — |
| 13 | Spec author 10 | A form feed between the comment and the code (`/**/\f x++;` → `\f x++;`) is not literally covered by "starts in the column the comment started in" | Leave it unstated, as decision 6 does for the indentation | A form feed in that gap is a rare input; nothing user-written is lost | Today's output is unchanged and not specified | 512c0ea |
| 14 | Auditor 14, hint | The change doc's Why says "the whitespace" goes with the comment; the code removes spaces and tabs | Leave as written | The sentence summarizes answer 1A; the only difference is a form feed, which decision 13 leaves undecided | Today's output is unchanged | — |
| 15 | Validator 15 | `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed on a timing ratio (16.9 against a bound of 16). The test run stopped before Core, Cli, Architecture, Tooling, and Playground | Treat it as unrelated to the run: the diff touches no formatter code, and the assertion measures wall-clock time while another agent shared the machine. Re-run a fresh validator with nothing else running | A timing assertion on a component the run does not change | No output involved | — |
| 2 | Spec author 01 | `return 1/**/+a;` → `return 1+a;` | Write it as a clarification of today's behavior | No other reading of RH3201-005 gives another output | Today's output is unchanged | — |

## Follow-up candidates

- From 09-auditor.md and 14-auditor.md (hints): the forward skip of spaces and tabs has three private copies, in the RH3201, RH5104, and RH5107 code fixes, and no Core owner. More private copies exist: `RH3004UseLambdaSyntaxCodeFixProvider.SkipIndentation` and Core's private `SyntaxIndentationUtilities.GetIndentationEnd`. The backward search already has a Core owner (`FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart`), but older private copies remain in `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.SkipLeadingHorizontalWhitespace` and in the loop in `SameLinePrecedingWhitespaceAnalysis.GetSpan`. Consolidate both directions in `Reihitsu.Core`.

## Worklist / next step

- Spec author (01, at 3185cfc): `shape question`. Output question 1 covers an empty comment with only indentation in front of it and code behind it (options A, B, and C). It was asked as the first batch.
- Maintainer answered 1A. Lane widened to behavior-change (decision 1).
- Spec author (02, at 226e3a0): change doc written (`sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`), plus new requirement RH3201-008 and clarifications of RH3201-005, RH3201-007, RH3001-007, RH3005-008, RH3101-005, and RH3105-005. No follow-up candidates.
- Skeptic (03, at 6a29c53): proceed. For the test implementer:
  - Fix All on overlapping spans: `/**/ /**/ x++;`, `/**/ //`, and `/* ⏎ */ /**/ x++;` at the start of an indented line. SHARED-FIX-002 must hold, and the result may already differ on `main` for `/**/ //`.
  - Update `FixOfCommentInFrontOfCodeRemovesTheIndentation` to the 1A value and tag it RH3201-008.
  - Safe-side tests for RH3101-005 and RH3105-005 already exist (`FixAllRemovesQualifiersThatTogetherStillReadAsComparisons`).
- Spec author (04, at 7e246de): spec written. Decisions 4–6 are carried out and the change doc is Accepted. The architecture test `EveryRequirementOfAnEnforcedSpecIsCovered` fails only for RH3201-008, as expected until it has a test.
- Test implementer (05, at 94b3fb9): tests written. 19 RH3201-008 tests fail: 13 single-fix tests and 6 Fix All tests. Cell 14 is decision 8. The clarification tests and the 10 generic-name safe-side tests pass.
- Implementer (06, at e654aa8): tests pass (RH3201 63/63, analyzer 14610/14610, architecture 282/282, Release build clean). RH3201-008 is a new case in `ApplyCodeFixAsync`. For decision 8, the Fix All provider changed from BatchFixer to `DocumentOrderFixAllProvider`, the existing shared provider. One production file, +48/-2.
- Cleaner (07, at 0806a9a): clean. Formatting changed nothing; Release build has 0 warnings.
- Spec checker (08, at 6e378db): consistent, no findings.
- `main` has not moved since the claim. Release build is green on the head.
- Auditor (09, at c7a89bb; audited base 1cff47b, head 1d68826): findings 1–3 (decisions 9–11).
- PR Review notes must list the decision-3 pattern followers: `// note`, `/* note */`, `///`, and `/** */` after `/**/` at an indented line start.
- Repair round 1: spec author (finding 3) done (10, at 512c0ea); implementer (findings 1 and 2) done (11, at 40ee50b: Core helper used, dead condition removed, +5/-40, all tests pass); cleaner (12, at 0406c90) clean; spec checker (13, at db0550d) consistent. `main` (7257263, an unrelated RH5114 change) is merged in, and the build is green. Auditor (14, at d5b3d76): pass, findings 1–3 closed. **Audited SHA: d5b3d76.** Next: validator, then publish.
- Issue manager (16, at 0f93181): filed thoenissen/Reihitsu#2207 for the follow-up candidate.
