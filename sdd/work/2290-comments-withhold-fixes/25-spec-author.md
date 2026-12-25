Role: spec author
Commit: ab1a99b, with `origin/main` (da0ea35) merged on top and not committed
Verdict: spec written

The merge is in progress: every file under `sdd/` is resolved and staged; the seven conflicted test files are untouched. No C# file is edited. The prompt carried no intended fix beyond the lead's recorded decisions. This adds to `05`, `13`, `17`, and `20`.

## Tests that must follow

Result of the whole analyzer test project on the merged code, in a copy outside the repository: 21399 passed, 11 failed. In the copy, both sides of six conflicts were kept, for RH5306 the side of `main`.

The 11 failing tests, all from #2486. Each expects a fix that is now withheld (4A, 11A, decisions 16 and 25):

| Class | Test | Expected now |
|---|---|---|
| RH3103 (`…TriviaTests`) | `DelimitedDocumentationCommentStaysNextToTheTypeWithoutDocumentationParsing` | no fix in any documentation mode. The fix in `None` is shown by the new example inside an interpolated string (RH3103-005) |
| RH3208 | `SpecExampleDocumentationCommentBehindTheLocalFunctionStaysBehindTheBrace` | no fix for the input as it is; the fix for the new input of SHARED-AFTERBRACE-001, inside an interpolated string |
| RH3208 | `DelimitedDocumentationCommentBehindTheLocalFunctionStaysBehindTheBrace` | no fix for the input as it is; with the function inside an interpolated string that spans lines, the fix |
| RH5101, RH5102, RH5107, RH5108, RH5109 | `DocumentationCommentInFrontOfTheOpeningParenthesisKeepsTheFixWithoutDocumentationParsing` (one per class) | no fix in any documentation mode. In `None`, the fix for the new example inside an interpolated string of each `-004` |
| RH5114 | `DelimitedDocumentationCommentStaysBehindThePreviousDirective` | no fix in any documentation mode |
| RH5114 | `SpecExampleCommentsBehindThePreviousDirectiveStayOnItsLine` | the example of RH5114-003 is split in two: the pairs without a comment are fixed, the three with comments get no fix |
| RH7004 | `DocumentationCommentsBehindTheMovedCodeStayThereWithoutDocumentationParsing` | no fix in any mode, because of `/// resource`. Without that comment, `s.Flush(); /** done */` alone gets the fix in `None` |

The conflicts:

| File | Resolution |
|---|---|
| RH3201, RH3202, RH5002, RH5030, RH7103 | keep the tests of both sides; all pass |
| RH3208 | keep the tests of both sides, with the two changes above. **The class then has 3039 lines and RH2111 (limit 3000) fails the build**, so tests have to move to another class |
| RH5306 | keep the side of `main`. Our side expects a report for a list pattern with `/** doc */` inside, which RH5306-001 no longer reports |

New tests from the specs, under *Examples for the tests*. The Core, formatter, CLI, and cost tests were not run.

## Changed requirements

- **RH5104-007** — clarified, both findings of `24-spec-checker.md`:
  - 1: the exception is the documentation of the declaration that starts the target line. The documentation of any other declaration, and a `///` or `/** */` comment that documents nothing, count. New example: decision 24's input.
  - 2: when the code in front of the comment starts on the comment's line, only step 1 is not judged. A line that step 3 goes to from there is judged.
- **RH5104, the rest** — unchanged. #2486 does not change what RH5104 reports.
- **RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004, RH3103-005** — examples: the fix #2486 shows or states for the documentation mode `None` is not offered on a line the comment shares with code. Each has a new example inside an interpolated string that spans lines, where the mode still decides. The normative texts of #2486 stay: they state their own conditions.
- **RH5114-003** — our text; the example takes the new directive names of `main`. New example: comments between the directives, no fix.
- **RH7004-004** — the sentence that a comment behind the declaration stays behind the header is back, limited by SHARED-FIX-017, with an example. This run had removed it, but the case is reached: the declaration as the last statement of a block inside an interpolated string that spans lines.
- **RH7004-007** — example text: in `None`, no fix for `M` and `N`, and the fix for `O`.
- **SHARED-AFTERBRACE-001** — the RH3208 example stands inside an interpolated string; outside one, no fix.
- **SHARED-AFTERBRACE-002, SHARED-STMT-004** — both sides kept.
- **Code owners** — `ReportedCommentLineUtilities` for SHARED-FIX, in `code-fixes.md` and the index; `CommentLineUtilities` for SHARED-COMMENT is the class in `Reihitsu.Core`.
- **`Uses`** — both sides joined, and completed for every spec the merge touches.
- **Change doc**:
  - `Depends on` names `comment-that-documents-nothing.md`; *Earlier decisions this replaces* names its entries 7, 12 (answer 11), and 14.
  - *What* and entry 8 name such comments. Entry 18 has the row for decision 24.
  - `Affected requirements` adds RH3103-005, RH7004-007, and SHARED-AFTERBRACE-001.

## Examples for the tests

- RH5104-007: the example with `// type`. No test had this input.
- The examples inside an interpolated string: RH3103-005, RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004 (no fix in `Parse` and `Diagnose`, the fix in `None`), RH7004-004, SHARED-AFTERBRACE-001.
- RH5114-003 and SHARED-AFTERBRACE-001: the two examples without a fix.

In `Parse` and `Diagnose`, the `…WithholdsTheFix` tests of #2486 for the RH5101 family, RH3103, and the comment behind a using declaration now also pass because of SHARED-FIX-017. Only the examples inside an interpolated string isolate the conditions of those requirements.

## Examples checked

In the copy, with the provider as `26-implementer.md` resolved it, LF and CRLF.

- **Every analyzer and shared example the merge or I added or changed that marks a diagnostic** (59 blocks): `apply-fix.sh` and `--diagnostics-only`. The number of diagnostics is the number marked in each, every before/after pair gives the shown output, and every "no code fix is offered" holds. Two pairs were judged by hand, because the runner goes on past the step shown (RH3201-009) or the pair shows the formatter's output (SHARED-BLANK-011).
- **`compile-fixture.sh`** on the same blocks: all compile.
- **Blocks without a marked diagnostic**, such as the "is not reported" examples of #2486: not run one by one; the tests of `main` for them pass.
- **Documentation mode `None`**: the fixture runner cannot set it, so I patched the runner in the copy. Run for RH3102, RH3103, RH3208, RH5020, RH5101, RH5102, RH5104, RH5107 to RH5109, RH5114, RH7004, and RH7102. The mode `Diagnose` was not run on its own; the tests of `main` that cover it pass.
- **Formatter examples of #2486**: not run. This run does not change the formatter.
- **`scripts/test.sh --project architecture`**, in the copy: 367 of 368 pass. `EveryTrackedShellScriptIsExecutable` fails there because the copy tracks no files; it has to be run again in the repository. One sentence of the change doc (RH3102) changed after this run.

## Output questions

_None._ 4A, 11A, and decisions 16, 24, and 25 decide every case.

## Internal choices

- **The conditions of #2486 for `Parse` and `Diagnose` stay in the RH5101 family and RH3103**, though they decide only inside an interpolated string that spans lines. Alternative: remove them, which would offer a fix there that `main` withholds.
- **RH7004-004 gets its sentence back** instead of staying silent on a result the fix still gives. Alternative: leave it out, as in dfaef9c.
- **The rule pages stay as they are**; the RH5020 page has the sentence of `main`.

## Follow-up candidates

_None._
