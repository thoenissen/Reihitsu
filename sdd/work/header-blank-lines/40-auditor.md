Role: auditor
Commit: 0fd408024f1a2891b4b732c0060c68444405ebb3
Verdict: findings

## Scope

Repair delta: `git diff ccc116637f951ead3a5c7bc8aaf554f7c9aeb162 HEAD` without `sdd/work/`, at full depth. Head `0fd408024f1a2891b4b732c0060c68444405ebb3`; `origin/main` is `368f1a3869848f8912adb2e1e083044e32ba3164` (`git ls-remote` gives the same) and is the merge base. The working tree was clean, and the diff is what the handovers describe. Two commits that touch only `sdd/work/` followed during the audit. The prompt carried no intended fix or hoped-for verdict. The scope of the repair did not grow.

**The repair does what decisions 25 to 27 ask, and one input class next to it now needs two passes that needed one on `main`: finding 6.**

**Previous findings:**

| # | Status | Evidence |
|---|---|---|
| 1, 2 | closed | code byte-identical to the previous audit |
| 3 | superseded | by decision 26: the gap between two using directives is refused like the others, and its tests now pin that |
| 4 | closed | SHARED-DIAG-010 names the gaps by FMT-BLANK-026, so it covers this gap too |
| 5 | closed | every row of its table, run again: the block keeps its order, one pass, LF and CRLF |

**How it was checked.** The three changed production files and their callers were traced. A disposable program outside the repository, deleted afterwards, ran builds of this code, of `ccc11663`, and of `main`:

- **Formatter, two sets of 60,000 random files** (LF and CRLF, seeds 2 and 7), `main` on both, `ccc11663` on the first. 95,117 have no syntax error, 56,127 of them hold skipped text, and in 51,419 a using block has a directive in trailing trivia.
  - No such block is reordered, and in every file the output holds the characters of the input, apart from whitespace, the text behind `#endregion`, and `{ }` written as `;`. This covers the 750 blocks that `37-implementer.md` left unread.
  - A file without such a block gets the output of `ccc11663` (first set).
  - A file without skipped text gets the lines of `main`, apart from blank lines.
  - **`main` writes output with a syntax error for 370 of the files, `ccc11663` for 183 of the first set, this code for none.** On `main`, `using static Alpha.S; #pragma foo` ends up on one line. The repair closes a defect that damages user code.
  - Second pass: 14,161 files need two passes on `main` only; 766 need them here. 747 of the 766 need them on `main` too, `main` gives broken output for 4, and 15 are finding 6.
- **Rules and fixes, 6,000 files as the CLI and 5,000 with the documentation mode `Diagnose`**, against `ccc11663`: the only reports that went are those of RH7207 on blocks with such a directive, and none came. The fixes of RH7201 to RH7207 are not offered for such a block. The results of RH5020, RH5031, RH8303, and RH5050 to RH5053 are the same in all 16,909 cases. No report of RH5050 to RH5053 on formatted output. No `AD0001`.

### The using-phase candidates, run again

Each input ran twice through the formatter on this code. **None needs two passes any more.** All answers follow decisions 25 and 26.

| From | Input | Now | `main` |
|---|---|---|---|
| `13-spec-author.md` | `using System;` / `#pragma foo` / `)` / `using Scruffy;` | unchanged, one pass | one pass |
| `13-spec-author.md` | the same with `) using Scruffy;` | unchanged, one pass | two passes |
| `15-implementer.md` | `using System;` / `#pragma foo` / `) using X; [module: B]` | `[module: B]` behind a blank line, one pass | two passes |
| `21-spec-author.md` | `using System;` / `// c` / `#pragma foo` / `)` / `using System.Text;` | unchanged, one pass, as FMT-BLANK-026 states | the same |
| `27-test-implementer.md` | `)` / `// c` / `#nullable enable` between two using directives; also `) // note` | unchanged, one pass, as FMT-BLANK-026 states | one pass |
| `33-auditor.md` | `using Beta;` / `#if !NEVER` / `#pragma foo` / `)` / `using Alpha;` / `#endif`, and the same below `#pragma warning disable CS0105` | unchanged, one pass; RH7207 reports, no fix | reordered across the directive |
| `12-spec-author.md` | `using System;` / `#pragma foo` / `) class C;` | unchanged, one pass (decision 13) | two passes |

The entry of `15-implementer.md` about a `///` comment on the line of skipped text still needs two passes. It is already marked `register`, and finding 6 is about it.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | high | `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTriviaBoundaryRewriter.cs`, `StartsMemberHeaderElementOrSwitchSection`, asked in `EnsureBlankLineBeforeFirstComment`; exposed by `UsingDirectiveOrderingSafety.CanSafelyReorder` | FC-001, FC-010, FC-016, FC-017 | #3 | PR-introduced (FMT-PIPE-004, FMT-BLANK-011); pre-existing behavior the repair newly exposes | A file that ends behind an unordered using block, with a documentation comment on the line of the skipped text, needs two passes; on `main` and before this repair it needs one. See below | Refuse by the cause: ask `HoldsSkippedText` alone, without the question which element starts at the token. The method then goes, and FMT-BLANK-011, FMT-BLANK-026, and SHARED-DIAG-010 say "every gap" |

### Finding 6

```csharp
using System.Text;
using System;
#pragma foo
) /// d
```

parses without an error. The first pass writes `) ` with a trailing space and `/// d` on a line of its own; the second pass removes the space. So the CLI's `--check` fails on a file it has just formatted. `main` writes `using System;` / `#pragma foo` / `) using System.Text; /// d` and is stable.

**Mechanism.** `scripts/trace.sh` shows the blank-line phase. The parser gives `/// d` to the end-of-file token, which starts no member, header element, or switch section, so the refusal of decision 15 does not apply and FMT-BLANK-011's code runs. The line break in front of the `#pragma` stands in the same trailing trivia, so the code takes the comment for one that starts its line, writes one line break instead of two, and leaves the space.

**What is new and what is not.** The defect itself exists on `main` in every file whose last element is not such a block; `00-lead.md` marks it `register` from another input. `main` hid it here because it moved the last using directive behind the skipped text. Decision 27 stops that move, so this code turns inputs that were stable into inputs that are not: 15 of 95,117 random files.

| Axis | Members |
|---|---|
| What stands in front | using directives out of order, alone, behind the head `namespace N;`, or behind an extern alias directive: fail, new. Using directives in order or out of order with the last one starting a group of its own, one extern alias directive, a file attribute list, a type, a top-level statement: fail, on `main` too |
| What stands behind | the end of the file: fails. The closing brace of a namespace: fails with a blank line above the `#pragma` or below the comment, on `main` too (one random file of 15 is new). A member, a header element, a switch section, a statement, an enum member, the closing brace of a method or an enum: hold |
| Comment | `/// d`, `/** d */`, either with `// e` below: fail. `// d` on the line, `/* d */` in front of the `)`, any comment on a line of its own above or below: hold |
| Line endings | LF and CRLF: the same |

**The suggested change was tried on a disposable copy.** Every failing row above is stable, also those that fail on `main`. Of the 766 files that need two passes, two are left; they hold the known shape of a namespace's closing brace behind sorted using directives, which needs no skipped text. The change removes about 30 lines, and 1,903 focused formatter tests pass (`~SkippedText`, `~BlankLine`, `~UsingDirective`). A comment next to skipped text in front of a statement, an enum member, a closing brace, or the end of the file then gets no blank line either: a rare class left as written. That also answers the registered candidates of `18-spec-author.md` (first one), `23-spec-checker.md`, and `15-implementer.md`.

Going back to `main` for this shape instead would reorder the block again and bring back finding 5 and the broken output above.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A directive belongs to the block (`CanSafelyReorder`) | leading and trailing trivia of every token of the block; the first token's leading trivia for conditional directives only | SHARED-USING-009; the using phase, RH7207, and the seven fixes ask the same method | yes in every tree the formatter receives. The trivia are read at the top level; the parser never nests a directive in the skipped text (tree printed for 25 shapes) | holds |
| The same for skipped text without a directive | not inspected | SHARED-USING-009 names directives only | with the mode `Parse`, skipped text without a directive always comes with an error; with `Diagnose` it does not | first follow-up candidate |
| Which gaps withhold the comment's blank line (`StartsMemberHeaderElementOrSwitchSection`) | the elements that start at the token | FMT-BLANK-026: the same gaps. The using phase, which no longer moves the skipped text away from the end of the block | matches the spec, but the end of the file and a closing brace are outside | finding 6 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a using block may be reordered | `UsingDirectiveOrderingSafety.CanSafelyReorder`; four callers | one owner |
| Skipped text in these gaps | `GapSeparationPoints.HoldsSkippedText`; `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, on `main`, reads other gaps | one owner |
| The gap between two using directives next to skipped text | FMT-BLANK-026; FMT-BLANK-011, SHARED-DIAG-010, and FMT-USING-004 point to it or to SHARED-USING-009 | one owner; the former exception is gone from code, specs, and change doc |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UsingDirectiveSkippedTextTests`, the seven tests for blocks that keep their order | order, directive, and text stay; one pass is enough | another text, a second change | exact output, LF and CRLF, second pass | adequate for code, a comment, or nothing behind the block; no row with a documentation comment on the line of the skipped text at the end of the file: finding 6 |
| `BlockBehindSkippedTextIsReordered`, `BlockAboveTheSameDirectiveWithoutSkippedTextIsReordered`, `SkippedTextInOneBlockDoesNotKeepTheOrderOfAnother` | the other side of the guard | an unchanged block | the same | adequate |
| `SkippedTextBlankLineTests`, the changed and new tests between using directives | no blank line above the comment, the region's blank lines stay | a blank line; a missing one | the same | adequate; every former input is kept |
| `BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix` (seven rules), `BlockWithSkippedTextBehindItsLastDirective…` | reported, no fix | silence, an offered fix | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `RH7207…SkippedTextTests`, the three `…IsNotReported…` tests | no report about blank lines | a report | `Verify` | adequate; `…ForAMissingBlankLine` passed before the repair as well, as handed over |
| `UsingDirectiveOrderingSafetyTests`, the three new tests | the guard's answer | the other answer | direct call, LF and CRLF | adequate |

**Visible output is decided.** Every changed expected value leaves a construct as written or withholds a fix for a rare input class (decisions 25 to 27, `sdd/policy.md`, *Code-fix coverage*); that RH7207 no longer reports the blank lines follows from the unchanged statement of SHARED-USING-009. No undecided output. No rule page changes.

## Failure classes dismissed

Traced or run, and they hold for the repair apart from finding 6:

- FC-002, FC-003 — each side of the changed conditions has a test. FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — no content lost or moved across a directive in 95,117 files.
- FC-007, FC-008, FC-009 — the fixes of RH7201 to RH7207 are offered only where they change the document, apart from the first follow-up candidate. FC-011, FC-012 — no output needed a third pass in the inputs run one by one. FC-013 — RH7207 asks the same guard; RH5020 and RH8303 as SHARED-DIAG-010 states.
- FC-015 — see *Policy ownership*. FC-026, matrix *Picking the last element* — first, middle, and last directive. FC-027 — file and both namespace forms.
- FC-030 — the layout fixes give the same results. FC-031 — the three changed summaries describe the code. FC-032, FC-033, FC-034, FC-035 — builds of this commit; inputs as reported; values from the specs.
- FC-044 — the guard reads what the parser gives. FC-046 — constant work per token.

Cannot reach the change: FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 (no token, name, literal, or type is rewritten); FC-014 (no new rule); FC-028 (no node-level entry point lays out these gaps); FC-037 (no text-only proof); FC-038 to FC-043 (no shape declared).

## Architecture findings

Finding 6 repeats the class of finding 3: the same predicate decides in which gaps a comment next to skipped text gets its blank line, by a list of the elements behind the gap, while the using phase decides where the skipped text ends up. Finding 3 was a gap the list named too much, finding 6 is one it does not name. No component holds a second copy of the decision; the list is the cause. The cause the findings share is the skipped text itself, and the suggested refusal reads only that.

## Hints

_None._

## Follow-up candidates

- **The fixes of RH7201 to RH7207 write code that does not compile next to skipped text below a malformed documentation comment**, the same on `main` (run on both). In a project with `GenerateDocumentationFile`, `using System.Text;` / `/// <see cref="A B"/>` / `)` / `using System;` / (blank) / `class C;` builds with warnings only, because the warning about the `cref` hides the error about the `)`, as a directive's warning does. The RH7203 fix moves `using System.Text;` between the comment and the `)`, and the build then fails with CS1022 (both built). With `) using System.Text;` in a block that is in order, RH7207 offers a fix that changes nothing. The CLI is not affected: it parses with `Parse`, sees the error, and leaves the file. No corpus hit known; the corpus was not searched. It damages user code, so the filter makes it an `issue`. Cause: `CanSafelyReorder` reads the directive, not the skipped text. On the copy, asking for skipped text in the trailing trivia instead (and for `ContainsSkippedText` next to `ContainsDirectives` in the shortcut) repaired all 17 broken fix results and 3 fixes without effect of the sweep and changed no formatter output of the first set.
- **A namespace's closing brace keeps a leading space behind sorted using directives with a comment:** met again, also without skipped text. The deferred register holds it as `namespace-brace-behind-sorted-using-with-comment`; a sighting line is enough.
