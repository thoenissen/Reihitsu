Role: auditor
Commit: ccc116637f951ead3a5c7bc8aaf554f7c9aeb162
Verdict: findings

## Scope

Repair delta: `git diff 1557d03f9bec042fb49b5566809c3b9c4978a516 HEAD` without `sdd/work/`, at full depth, commit `0d40d011` included. Head `ccc116637f951ead3a5c7bc8aaf554f7c9aeb162`; `origin/main` is `368f1a3869848f8912adb2e1e083044e32ba3164` (`git ls-remote` gives the same) and is the merge base. The working tree was clean, and the diff is what the handovers describe. The validator committed `ef7035da` (its handover only) during the audit. The prompt carried no intended fix or hoped-for verdict. The scope of the repair did not grow.

**The repair itself holds; finding 5 is not caused by it.** The run introduced finding 5 before this repair: the code of `1557d03f` gives the same output. The previous audit missed it because its files hardly held using blocks that are out of order.

**Previous findings:**

| # | Status | Evidence |
|---|---|---|
| 1 | closed | its members stay tests; no report over skipped text in the sweep below |
| 2 | closed | 300,000 random broken headers, 9,569 elements with skipped text behind an empty token: no report over skipped text (353 at `1557d03f`), no fix that splits a line or does not converge (306 at `1557d03f`). Exactly those 353 reports went, and none came. 10,892 reports with an empty token without text in the gap stay (decision 14) |
| 3 | closed | two runs of about 39,400 files with several using directives each, about 15,500 of them with skipped text: the output is that of `main` in every one |
| 4 | closed | SHARED-DIAG-010 names the gaps by FMT-BLANK-026. Its example, and a comment between two file attribute lists and between two extern alias directives, are reported as stated. The fix clears the report |

**How it was checked.** Both changed production files and their callers were traced. A disposable program outside the repository, deleted afterwards, ran builds of this code, of `1557d03f`, and of `main` on the same random files, LF and CRLF:

- **Second formatter pass:** about 107,500 files without a syntax error in the largest run, 63,959 of them with skipped text, using blocks in and out of order. Without skipped text, every file is stable. With it, 25 files are stable on `main` and not here: finding 5. The others that need two passes need them on `main` too.
- **Header rules on formatted output:** no report of RH5050 to RH5053 in about 60,000 files, apart from one file that the formatter returned unformatted.
- **RH5020 and RH8303 on formatted output:** the reports in the gaps of FMT-BLANK-026 are those SHARED-DIAG-010 names, apart from the first hint. Where the formatter changed a file again after the fix, the change in the cases read was the known second pass of the using phase, not the inserted blank line.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `UsingDirectiveOrderingSafety.CanSafelyReorder` in `src/Reihitsu.Core`, with `UsingTrailingTriviaBuilder.CreateTrailingTrivia`; exposed by `GapSeparationPoints.HoldsSkippedText` | FC-001, FC-010, FC-017 | – | PR-introduced (FMT-PIPE-004, FMT-BLANK-026) | An unordered using block with skipped text, and code on the line of its last directive, needs two passes; on `main` it needs one. See below | Refuse the class: `CanSafelyReorder` also answers `false` when the trailing trivia of a token of the block holds a directive, which it holds only together with skipped text. The block then keeps its order. Add the rows below as tests |

### Finding 5

```csharp
using S = System;
#pragma foo
) // note
using System.Text; class C;
```

parses without an error. The first pass writes

```csharp
using System.Text;

using S = System;
#pragma foo
) // note
 class C;
```

with a space in front of `class`; the second pass removes it. `main` writes `class C;` without the space, behind a blank line, and is stable. So the CLI's `--check` fails on a file it has just formatted.

**Mechanism.** The parser puts `#pragma foo` / `) // note` into the *trailing* trivia of the first `;`. The using phase moves that directive, with the text, to the end of the block and appends the space that stood behind the old last directive. The space then stands at the start of a line, but in the trailing trivia of the `;`, where no later phase looks for indentation. On `main`, inserting the blank line removed it; the refusal of decision 13 does not insert one.

**Cause.** The block should not be reordered at all. SHARED-USING-009 keeps a block with a directive between its directives in order, but reads leading trivia only, because "a directive can only stand in leading trivia". Skipped text falsifies that.

| Axis | Members |
|---|---|
| Around the skipped text | `) // note`, with and without a blank line below it: fail; `)`, `) /* n */`, `/* n */ )`: hold (`) class C;`, stable; `main` needs two passes there) |
| Code on the line of the last directive | `class C;`, `namespace N;`, `namespace N { }`, `[assembly: A]`, a statement, `/* c */ class C;`: fail; a `///` comment, `// t` with the code below, code on the next line, no space in front of the code, nothing: hold |
| Scope | a file, a file-scoped namespace, a namespace with braces: fail; the closing brace of the namespace on that line: fails, on `main` too |
| Order | the directive in front of the skipped text becomes the last one (two or three directives, other namespace or alias): fail; it does not, or the block is in order: hold |

The suggested check was tried on a disposable copy: every failing row is stable, and in the 107,500 files the count that needs two passes falls from 921 to 22. The ones read are a `///` or `/** */` comment that leaves the line of the skipped text in front of a using directive, a neighbor of a registered entry; two of the 22 are stable on `main`, because the reordering there hides it. The check also answers RH7207's layout check and withholds the fixes of RH7201 to RH7207 for the class, and SHARED-USING-009 needs the clause. For such a block, the order `main` writes is then no longer written: the block is left as written for a rare class.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The gap holds skipped text, rules and fixes (`IsBlankLineMissing`) | adjacency of the element's last token and the next token with text, then the trivia of both | SHARED-HEADER-006: the whole gap | yes; an empty token holds no text but skipped text, in every file of the sweep | holds |
| A syntax error in the gap (`HasSyntaxError`) | the element, or the parts of its head, and the next token with text | SHARED-HEADER-006 | yes: text behind an empty token is refused before, and an error of an empty token alone changes nothing | holds |
| Which gaps withhold the comment's blank line (`StartsMemberHeaderElementOrSwitchSection`) | a using directive only as the first of its block, behind the using phase, so in the final order | FMT-BLANK-011, FMT-BLANK-026 | yes; both namespace forms, behind an extern alias directive, and behind a head. A detached using directive has no parent, and its leading trivia is written back unchanged | holds |
| A directive stands between two using directives (`CanSafelyReorder`) | leading trivia of the block's tokens | SHARED-USING-009, FMT-PIPE-004 | no, where skipped text puts the directive into trailing trivia | finding 5 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Skipped text in these gaps | `GapSeparationPoints.HoldsSkippedText`; the adjacency check in `IsBlankLineMissing`, the one method the rules and fixes ask, because the shared type receives no tokens | one owner, justified |
| The usings of a block | `UsingDirectiveOrderingUtilities.GetUsings`, reused | one owner |
| Whether a layout rule may report the withheld comment | SHARED-DIAG-010; FMT-BLANK-026 and the change doc point to it | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TextSkippedBehindAnEmptyPartOfADeclarationSilencesTheRule` | no report over text behind an empty token | a report | LF and CRLF, both documentation modes | adequate; 54 cases failed before the repair |
| `MissingOperandOfTheNextElementChangesNothing`, `PartialAtTheStartOfTheNextElementChangesNothing`, `PartialDeclarationOfANamespace…`, `PartialDeclarationBehindTheHead…` | the other side: report and fix stay | silence, another text, a second iteration | the same, exact fix | adequate |
| `CommentBelowSkippedTextAndAboveADirectiveBetweenUsingDirectives…`, `…InFrontOfALaterUsingDirective…` | the gap is laid out as on `main` | a missing blank line | exact output, LF and CRLF, second pass | adequate; 32 rows failed before the repair |
| `CommentBelowSkippedTextInFrontOfTheFirstUsingDirectiveGetsNoBlankLine` | the first directive of a block keeps the refusal | a blank line | the same | adequate |
| `CommentBelowALineOfNothingButSkippedText…IsLeftAsWritten` | characterization (decision 23) | any change | the same | adequate, untagged as decided |
| `SpecExampleCommentBelowSkippedTextIsReported`, `SpecExampleDocumentationBelowSkippedTextIsReported` | the two rules report what SHARED-DIAG-010 names | silence, the other comment reported, another fix | exact, LF and CRLF | adequate |
| `SkippedTextBlankLineTests` as a whole | one pass is enough next to skipped text | a second pass that changes the output | the same | no row with a using block out of order: finding 5 |

**Visible output is decided:** the silence of the rules follows from answer 15 and SHARED-HEADER-006, the gap between two using directives is back at `main`'s output, and the reports of RH5020 and RH8303 follow from their unchanged requirements. No undecided output.

## Failure classes dismissed

Traced or run, and they hold for the repair:

- FC-002, FC-003 — both sides of both changed conditions are tested. FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — no content changes in any file of the sweep.
- FC-007, FC-008, FC-009, FC-030 — the fix provider is unchanged and converges.
- FC-011, FC-012 — no output needs a third pass in the inputs run one by one. FC-013, FC-014 — finding 4 is closed.
- FC-015, FC-016 — see *Policy ownership*; the four rules share the check. FC-026, matrix *Picking the last element* — first, middle, and last directive covered. FC-027 — both namespace forms covered.
- FC-031 — the changed summaries and the comment in `IsBlankLineMissing` describe the code; the summary of `HasSyntaxError` is right again.
- FC-032 — the assemblies used are of this commit. FC-033, FC-034, FC-035 — inputs as reported; values from the specs or from `main`.
- FC-044 — both checks read what the parser gives. FC-046 — constant work per token.

Cannot reach the change: FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 (no token, name, literal, or type is rewritten); FC-028 (no node-level entry point lays out these gaps); FC-037 (no text-only proof); FC-038 to FC-043 (no shape declared).

## Architecture findings

_None._ Finding 5 is a guard whose span is too small, not two owners of one decision. It shares "skipped text next to a header element" with findings 1 to 3, but not their decision or their components.

## Hints

- RH5020 reports a comment **above** skipped text, or on its line, although another comment or a directive stands directly in front of it, against RH5020-003: line 4 of `using System;` / (blank) / `// c` / `// d` / `#pragma foo` / `)` / `class C;`, and of `using System;` / (blank) / `#pragma foo` / `/* n */ )` / `class C;`. The same on `main`.

## Follow-up candidates

- **The using phase moves a using directive across a preprocessor directive that stands with skipped text**, also on `main`, against the purpose of SHARED-USING-009: `using Beta;` / `#if !NEVER` / `#pragma foo` / `)` / `using Alpha;` / `#endif` / (blank) / `class C;` puts `using Alpha;` above the `#if`, so a build that excluded it now compiles it; a `#pragma warning disable` moves in the same way. It alters user code; no corpus hit. It has the cause of finding 5, and the suggested change repairs both (run on the copy).
- The hint above. No code damaged, no corpus hit. Mark: `register`.
