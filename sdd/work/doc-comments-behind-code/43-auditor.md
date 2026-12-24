Role: auditor
Commit: 64e1431391ddc00d47a0868b4bc83ac6c3255fce
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the loosened test helper as a thing to judge; finding 11 is that judgement.

## Whole run

thoenissen/Reihitsu#962, #1533, and #2111 share the changed code, so there is one section. The step adds nothing to the issues' own requirements.

## Scope

Head `64e1431391ddc00d47a0868b4bc83ac6c3255fce`, `origin/main` `b2dd44e5e51a4e62297d6407d915ea4d8f5f4092` (equal to `git ls-remote`, an ancestor of the head). Repair delta against `b81a4f05390cfdf675f1dc60f2d93b7584f3a3f6`: cdecb8a, 920cbaf, 04c0e07, 48da731, d9bdcb2, and the merge ba3b15b. `scripts/lane-check.sh behavior-change`: confirmed.

- Scope did not grow: the changed specs are the ones decisions 27 to 31 name.
- **Merge:** the run's own diff in `src`, `tests`, and `documentation` is line for line the one in front of the merge. The one file that differs is `line-breaks-lists-expressions.md`, its `Uses` row (`40-spec-author.md`). Main's change to the formatter only moves two helpers to `Reihitsu.Core`. An indexer's list with a `///` or `/** */` comment is laid out like a method's, and RH5109 withholds its fix there, as main specifies.
- Taken from others: the green build and test results of 37, 39, and 41. I ran no `scripts/build.sh` or `scripts/test.sh`, so `timing.log` has no line of mine. Not read: `42-spec-checker.md`.
- Own inputs, in `/tmp/aud43.56i0`, on builds of the head, b81a4f0, 7252c77, and `main` (62a9563, whose formatter output is that of b2dd44e). Each was formatted twice, in LF and CRLF, with the tree of every phase compared to its text, once strictly and once with the test helper:
  - 32,360 inputs: every gap of 40 constructs, a `///` comment in it and a second one in the same gap or one or two tokens later, half of them the same with ordinary comments. 14,984 are refused, on `main` too. This set ran on the head, b81a4f0, and `main`
  - 9,000 generated using blocks with headers, leads, trailing comments, directives, extern aliases, and namespace braces
  - `scripts/apply-fix.sh`: RH7207 (10 inputs) and RH5205 (3); every one was fixed in one iteration
- Result besides the findings: no exception, no unstable output, no lost comment, no LF/CRLF difference, no whitespace at a line end.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 6 | closed | Every member it listed holds. Of 8,688 gap inputs that are formatted, none inside a method body places a comment in another column than its `//` twin, apart from later lines of one comment. All 1,079 comments below a namespace brace stand in the block's column. The RH5205 fix places them with the code. A member it did not name is finding 10 |
| 7 | closed | No blank line below `{ /// t` in any generated output or in the RH7207 fix; RH5022 and RH7207 report nothing on the result. The `;` of an extern alias still gets the line |
| 8 | closed | Rows 1 and 2: the using phase's tree passes the strict comparison, except behind a namespace brace, where the spec now wants two comments; the split element is laid out in the first run. Row 3: two comments, as FMT-PIPE-021 now states |
| 9 | closed | The lookahead is gone. 10,000 comment lines: 4.0 s on the head, 3.8 to 4.7 s on the other builds |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 10 | high | `UsingDirectiveOrderingRewriter.JoinDocumentationComments`; FMT-USING-010, *Both lead the same directive* | FC-016 | #6 | PR-introduced | A `///` comment with a line of its own keeps its written column when the reorder joins it to a `///` comment that stands behind a `/* */` or `/** */` comment. See *Finding 10* | Owner: spec author, then implementer and test implementer. Refuse the class by its cause: join only where the first comment starts its line. See *Architecture findings* |
| 11 | low | `SeparatedDocumentationComments.MayStayApart` | FC-017 | – | PR-introduced | The helper matches comments by text and can accept a missing join when the text occurs twice; it also rejects two trees FMT-PIPE-021 allows. See *Finding 11* | Owner: test implementer. Do not accept the pair when the first comment's text occurs more than once in the source, and correct the class summary or the two rejections |

### Finding 10

```csharp
namespace N
{
  using System;
  /* l */ /// m
  using Zeta; /// t
  using Beta;

  class C
  {
    int x;
  }
}
```

Output of the head for the last directive, the namespace's content in column 4:

```csharp
    /* l */ /// m
  /// t
    using Zeta;
```

The phase puts `/// t` on a line of its own above its directive. `JoinDocumentationComments` then makes it a later line of `/// m`, which stands behind `/* l */`, and later lines of such a comment keep their column (FMT-DOC-003). The wrong column is stable.

| Build | Column of the second comment |
|---|---|
| Head, b81a4f0 | as written, 2 above |
| 7252c77 | 4 |
| `main` | 4; it moves `/// m` to its own line and leaves `/// t` in front of `using Beta;` |

- **Requirements:** FMT-USING-006 puts the comment at the directive's indentation. FMT-DOC-003 says that what belongs to the run is read on the source, and that every other `///` comment is placed like any other line. FMT-USING-010 demands one comment "from then on", which gives the column above. The two disagree, as for finding 7. The change doc rejects this very output behind a brace.
- **Fails:** the comment FMT-USING-006 moves, below a `/* */ ///` or `/** */ ///` lead (above); the lead of the new first directive below a header `/** a */ /// b` or `/* a */ /// b`, also with a comment above the header; later lines of that lead (`/// v` in column 0, `  /// w`), in a compilation unit or a file-scoped namespace too. 11 of the 9,000 generated blocks show it, also with a column too far right.
- **Holds:** a first comment that starts its line (the joined comment is laid out); a first comment behind `{`, a directive, or an extern alias; a header with a blank line below it; the RH7207 fix, whose columns are right; a source whose columns are right already, which is all that `HeaderBehindADelimitedCommentAndLeadBecomeOneComment` and its RH7207 twin test.
- `37-implementer.md` reports it ("18 files, FMT-DOC-003") without an example; no decision in `00-lead.md` takes it.
- High because two requirements are broken, as for finding 6. The shape is rare and no text is lost.
- **Checked refusal:** in a copy of the head I joined only where the first comment starts its line. All 9,000 blocks stay stable, the examples above get column 4, and the joins of finding 8 stay. Nothing is lost: a comment behind other text is never laid out. The tree then holds two comments, which FMT-PIPE-021's exception has to name next to the opening brace. 85 outputs change; besides the column, a blank line between two comments of the lead goes again, as on 7252c77.

### Finding 11

- **Can it hide a real difference?** Only with a repeated text. It accepts a header and a lead that were not joined when any comment of the same text stands above a blank line anywhere in the source:

  ```csharp
  /// h
  using Alpha;
  /// v
  using System;

  /// h

  class C
  {
      int x;
  }
  ```

  On b81a4f0 the strict comparison reports this input (finding 8), and the helper accepts it. With distinct texts it reports the same defect there. In the 9,000 blocks, whose texts are unique, every pair it accepts in the using phase stands behind a namespace brace; the other accepted pairs lose their blank line in the blank-line phase.
- **It rejects two allowed trees.** `class C { } /// x`, `;`, `/// y`, `struct S`: the type becomes `class C;`, so the count of `;` does not fall. And `{ /// x`, a blank line, `/// h`, `using Alpha;`, `/// v`, `using System;`: the joined comment `/// h` with `/// v` is no comment of the source. The trees are right in both; a future test with such an input would fail for no reason.
- Low: every existing test uses distinct texts, and the rejections are on the safe side.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Two comments of one directive become one (`JoinDocumentationComments`) | the text between the two comments | FMT-DOC-003, `KeptDocumentationComments`: whether a `///` comment starts its line | Disagree when the first stands behind a comment | finding 10 |
| No blank line behind `{` (`JoinOrSeparateDocumentationComments`) | the kind of the token in front of the block | FMT-BLANK-007, RH5022 | Agree | ok |
| A blank line behind another token (`ContinuesDocumentationComment`) | trailing trivia in front, leading trivia behind | the blank-line phase, which keeps that line | Agree | ok |
| Whitespace in front of a line break (`CleanWhitespaceBeforeEndOfLine`) | the whole run, from the end | the same rule before the change | Agree, byte order mark included | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What becomes of two `///` comments that the reorder brings together | `JoinOrSeparateDocumentationComments`; `JoinDocumentationLines` is gone | one owner |
| Settled comments back to documentation | `KeptDocumentationComments.RestoreComments`, called by the owner above | one owner |
| Delimiters of a parameter list (merge) | `SyntaxNodeUtilities` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationCommentBelowTheOneBehindABraceTests`, 19 positions | column of the second comment | any other column | `AssertRuleResult` | adequate |
| `TwoCommentsThatLoseWhatStoodBetweenThemStayTwoInEveryPhase` | two comments in the tree | one joined comment | `ObservedPipeline` | adequate; it covers what the comparison alone would accept |
| `HeaderAndLead…BecomeOneComment` | one comment, element laid out in the first run | a tree difference or a second-run change | `AssertRuleResult` | adequate |
| `HeaderBehindADelimitedComment…`, formatter and RH7207 | the lead stands below the header | another line order | `AssertRuleResult`, `Verify` | column 0 only, so it does not see finding 10 |
| `RH7207…FixWritesNoBlankLineBelowANamespaceBrace` with the RH5022 test | no blank line, no RH5022 report | either one | `VerifyCodeFixWithEndOfLine`, `RH5022…FormatterTests` | adequate |
| `PhaseTreeRoundTripTests`, accept and reject rows | the exception and nothing else | a wrong answer | `FindDifference` | a repeated text is missing (finding 11) |

`undecided output`: none reported as such; the output of finding 10 is demanded both ways by requirements.

## Failure classes dismissed

- FC-001 to FC-003, FC-015: guard scope and policy ownership above.
- FC-004, FC-005, FC-019 to FC-021: every generated comment and directive is in the output.
- FC-006, FC-022, FC-027, FC-029: the step changes trivia only; no syntax error.
- FC-007, FC-012: finding 7 is closed; no other rule was run on the fixes' results.
- FC-008, FC-009, FC-030: the fixes ran without an extra action.
- FC-010, FC-011: second pass in every input; no new loop.
- FC-028, FC-033: the RH5205 and RH7207 fixes cover the code-fix path.
- FC-031: the changed summaries describe the code; the one inexact summary is in finding 11. FC-032: `41-cleaner.md` measured this tree. FC-046: finding 9.
- FC-013, FC-014, FC-018, FC-023 to FC-026, FC-034 to FC-045: byte-identical to the earlier audits or out of reach of a trivia change.

## Architecture findings

**Joining takes away the fact that a comment starts its own line.** Finding 10 repeats the class of finding 6: `KeptDocumentationComments` and the indentation phase decide by one comment's first line whether its later lines keep their column, and a join in another component changes what that first line is. Decision 27 left one join, in the using phase, and that join has the same hole. `squad/findings.md`, *A repeated class*, applies instead of another repair round. Refusing by the cause is a cheap check: two `///` comments are joined only where the first one starts its line. That is one more reason to stay two next to the opening brace, not a new mechanism.

## Hints

- **A run that moves onto the header's line.** `/* a */ using Alpha;`, `/// v`, `/// w`, `using System;`, indented by two columns: `/// v` moves behind `/* a */`, and `/// w` stays in column 2. The two are one comment in the source, so FMT-DOC-003 gives this output. `main` writes the same in the first run and another text in the second.
- **Ordinary comments behind a `;` the block shares its line with.** `extern alias X; using B;`, `// v`, `using A;` still fails the tree comparison in the using phase. It is the second member of the `{ using Alpha;` candidate in `00-lead.md`; same on `main`.

## Follow-up candidates

_None._ The two in *Hints* are not new.
