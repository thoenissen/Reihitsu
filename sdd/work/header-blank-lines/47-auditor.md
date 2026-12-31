Role: auditor
Commit: 56a81d50f679f2a4b1ee109b5165528ab42d23d6
Verdict: findings

## Scope

Full audit. `git diff 0fd408024f1a2891b4b732c0060c68444405ebb3 HEAD` without `sdd/work/`, read against `git diff origin/main HEAD`. Head `56a81d50f679f2a4b1ee109b5165528ab42d23d6`; `origin/main` is `368f1a3869848f8912adb2e1e083044e32ba3164` (`git ls-remote` gives the same) and is contained in the branch. The diff is what `42` to `46` describe. Two commits that touch only `sdd/work/` followed during the audit; `48-validator.md` and decision 32 are about one fixture and are not judged here. The prompt carried no suspected cause and no hoped-for verdict.

**The refusal itself holds. The using guard of decision 30 leaves one place out (finding 7), and the declaration leaves three earlier special cases behind (finding 8).**

**Previous findings**

| # | Status | Evidence |
|---|---|---|
| 1, 2 | closed | `HeaderElementGapUtilities` decides as before; only the parameters of `GapSeparationPoints` changed |
| 3, 4 | superseded | by answer 21 and decision 31; the refusals and the exception in SHARED-DIAG-010 are gone from code and specs |
| 5 | closed | the listed members are refused by the precheck, and the using fixes are withheld for them. Finding 7 repeats its class |
| 6 | closed | the list `StartsMemberHeaderElementOrSwitchSection` is gone; the file is refused |

**What remains of the earlier rounds.** Apart from the precheck, the formatter's code is that of `b5d7c01d~1` (diff empty). In Core, `HoldsSkippedText` and the guard remain. Reasons: the silence of RH5050 to RH5053 (SHARED-HEADER-006), and the using fixes and RH7207 (SHARED-USING-009).

**How it was checked.** Tracing, and a disposable program outside the repository, deleted afterwards, on Debug builds of this commit, of `0fd40802`, and of `main`; LF and CRLF, documentation modes `Parse` and `Diagnose`, a file and both namespace forms.

- **Formatter, first set:** 14,674 inputs without a syntax error, the same on both builds. 1,780 hold skipped text: all are refused with this reason and returned unchanged. The rest: 9,612 outputs are those of `main`, 3,282 differ by blank lines only, none otherwise.
- **Formatter, second set, with more statements and switches:** 22,746 inputs, 2,314 refused. No output is refused on the second pass or has a new error. Two inputs need two passes, both the registered shape of a namespace's closing brace; on `main` 179 of 20,915 do.
- **Fixes of RH7201 to RH7207:** 12,692 files that parse without an error in the mode `Diagnose` and hold skipped text. 37 fix results have a syntax error; one per rule was read, all six have the shape of finding 7, and none is left with the check suggested there (18,314 files).
- **All fixes:** 4,914 such files. No `AD0001`, no offered fix without effect (`main`: 46, all RH7207). Results with an error: finding 7, and RH5104 and RH8401 (follow-up).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | high | `src/Reihitsu.Core/UsingDirectiveOrderingSafety.cs`, `CanSafelyReorder`; with `UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia` | FC-001, FC-017, FC-044 | #5 | same requirement (SHARED-USING-009, decision 30) | Skipped text in front of the first using directive counts as safe because it "stays at the top". It does not where no directive stands there and a blank line stands above it: it moves with the using directive, and the fix result does not compile. See below | Refuse the class: skipped text in the trivia of any token of the block makes it unsafe, the first token's leading trivia included |
| 8 | medium | `ControlFlowBraceTransform.CanWrap`, the check of `statement.GetTrailingTrivia()`; `SwitchCaseBraceRewriter.SectionCarriesDirectives`, the check of `node.GetTrailingTrivia()`; `sdd/specs/formatter/switch-case-braces.md`, FMT-SWITCH-010, "or trailing" | FC-042 | – | same requirement (`sdd/policy.md`, *Special cases do not grow the source*) | A directive stands in trailing trivia only together with skipped text, so these checks serve only inputs the precheck now refuses. The change doc says that `main` had no special case for such text. See below | Delete the two conditions and the words in FMT-SWITCH-010, and name them under *Deleted* in the change doc |
| 9 | low | `src/Reihitsu.Core/GapSeparationPoints.cs`, `HoldsSkippedText` | check 7 | – | PR-introduced | The method was in Core because the formatter and the rules shared it. Since this change only `HeaderElementGapUtilities` calls it, and the type that says where blank lines go carries an unrelated public static method | Move it into `HeaderElementGapUtilities` as a private method |

### Finding 7

```csharp
/// <see cref="A B"/>

)
using System.Text;
using System;

class C;
```

builds in a project with `GenerateDocumentationFile`, with the warnings CS1584 and CS1587 only. RH7207 and RH7203 report, and their fix writes

```csharp
/// <see cref="A B"/>

using System;
)
using System.Text;

class C;
```

which does not build: CS1022 (both built). It is the damage decision 30 is meant to stop, in a place its check exempts. `main` does the same. The CLI is not affected: it parses with `Parse`, sees the error, and leaves the file.

**Mechanism.** `CanSafelyReorder` exempts the leading trivia of the block's first token, on the premise that it stays at the top. The using phase keeps the whole of it only when it holds a directive (FMT-USING-012); otherwise it splits at the last blank line and moves the rest with the using directive (FMT-USING-009). Skipped text is not a directive.

| Axis | Members |
|---|---|
| In front of the text | a malformed `cref` in `///` or `/** */` and a blank line, also with a comment and a second blank line below it: fail. The comment directly above the text: compiles. A header, a blank line, and then the comment with the text: compiles, but text and comment move, against SHARED-USING-009 and the change doc |
| Behind the text | the using directive on the next line, on the text's line, or below a comment: fail. A blank line below the text: holds |
| A directive there | with one, such as `#pragma foo`: holds in every form |
| Error already reported | `// Header`, a blank line, `)`: the text moves, against the same sentence; the file did not compile before either |
| Directive, fix, line ending | `using` and `global using`; all seven fixes; LF and CRLF: the same |

These sentences are wrong with it: the statement and the "other side" example of SHARED-USING-009, the summary of `CanSafelyReorder`, and in the change doc the last paragraph of visible output change 16, the decision about the using block ("Text in front of the block stays at the top"), and the last alternative.

**Tests.** `SkippedTextOutsideTheBlockOrInsideADocumentationCommentIsSafe` pins the premise for `)` at the start of the file and never applies the fix; `SpecExampleBlockBehindSkippedTextAtTheStartOfTheFileIsReportedAndFixed` has a directive there. No test has a blank line above the text.

The suggested check was tried on a disposable copy: all broken results are gone. Written as one more condition in the present loop, it takes the method over the limit of RH2009 (16 of 15). Skipped text then decides alike in every token, so the check no longer needs to know the first one.

### Finding 8

```csharp
if (a > 1)
    a++;
#pragma foo
)
```

`#pragma foo` and the `)` are trailing trivia of the `;`. `main` leaves the body, and a switch section written like it, without braces for this reason. Here the file is refused first.

**That nothing else reaches the checks** was tested on a copy in which both throw: 4,757 formatter tests (filter `~Brace|~Switch|~Directive|~StructuralTransform|~FullPipeline|~Idempot`) and 20,528 random inputs pass without one throw. A `#` behind code on its line is no exception: the using guard, which reads skipped text only, withholds the fix for it in four shapes. The precheck asks about everything a node-level target holds, the trailing trivia of its last token included, and only the pipeline runs the two rewriters.

**Members that hold, and stay:** `PrecheckPhase.FindDirectiveInFieldDeclaration` reads trailing trivia too, but it decides the reason of a shape of its own (FMT-UNSUP-010). `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary` and the leading halves of both checks serve other inputs. `ModifierOrderingUtilities` and the brace code fixes run without the precheck. The other guards in the formatter that ask for a directive read leading trivia.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The input holds skipped text (`FindSkippedText`) | leading and trailing trivia of every token of the input, tokens without text included; not inside directives and documentation comments | FMT-UNSUP-027; `FindUnsupportedSyntax`, which the fixes ask | the same method answers all | holds |
| Two shapes start at the same trivia | candidate order in `AddLastCandidates` | – | none can start at a skipped token: the others start at a comment, a directive, or disabled text | holds |
| The block may be reordered (`CanSafelyReorder`) | skipped text in every token except in the leading trivia of the first | `SplitOriginalFirstHeaderTrivia`: what stays at the top | no | finding 7 |
| The shortcut of `CanSafelyReorder` | `ContainsDirectives`, `ContainsSkippedText` | the loop behind it | `ContainsSkippedText` is also true for a malformed `cref`; the loop then answers | holds |
| A gap silences RH5050 to RH5053 | from the element's last token to the first token with text | FMT-UNSUP-027, which reads the whole file | intended; an example pins text in another gap | holds |
| A directive in the trailing trivia of a body, a label, or a statement | trailing trivia | the precheck | nothing is left for it | finding 8 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Skipped text refuses an input | `PrecheckPhase.FindSkippedText` | one owner; what handles only its inputs is finding 8 |
| A using block may be reordered | `UsingDirectiveOrderingSafety.CanSafelyReorder`; the using phase, RH7207, `UsingDirectiveCodeFixUtilities` ask it | one owner; it relies on where another component splits the trivia: finding 7 |
| Skipped text in a gap | `GapSeparationPoints.HoldsSkippedText`; `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, on `main`, for other gaps | separate rules; finding 9 for the place |
| Where the blank lines of a gap go | `GapSeparationPoints` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnsupportedSkippedTextTests` | refusal, reason, exact span, unchanged output; the other side is formatted | another reason or span, a changed text, a refusal | `AssertUnsupportedFor`, `AssertSupported`, `AssertRuleResult`, LF and CRLF | adequate |
| the same, node-level targets, contexts, and the query | only a target that holds the text is refused | an answer that differs between query and entry point | all entry points | adequate |
| `CliSkippedTextEndToEndTests` | message, exit code, file unchanged | any other line or code | `Program.Main` | adequate |
| `VerifyFixIsWithheldOnlyForTheMethodThatHoldsSkippedText` (RH3202) | withheld for one method, offered for the other | a fixed `M`, an unfixed `N` | `Verify` with Fix All | adequate |
| `UsingDirectiveOrderingSafetySkippedTextTests`, RH7207 `...SkippedTextTests` | in the block: no fix; in front of it: the text stays at the top | a fix that moves the text | direct call; `VerifyCodeFixWithEndOfLine` | inside the block adequate; in front of it: finding 7 |
| `SpecExampleSkippedTextInAnotherGapChangesNothing` (four rules) | the gap decides, not the file | silence | `VerifyFix` | adequate |
| removed `SkippedTextBlankLineTests`, `UsingDirectiveSkippedTextTests`, one test each of RH5020, RH8303, and RH7207 | outputs of files that are now refused | – | – | rightly removed; none is on `main`, and their shapes are rows of the new class |

**Visible output is decided.** Every changed expected value follows from answer 21 or withholds a fix for a rare class (decisions 27 and 30). No undecided output. The suggestions add none: 7 withholds a fix for a rare class, 8 and 9 change no output. No rule page changes.

## Failure classes dismissed

Traced or run, and they hold:

- FC-002, FC-003 — each condition of FMT-UNSUP-027 has both sides, the documentation modes and an excluded branch included. FC-004, FC-005, FC-019 to FC-021, matrix *Trivia in a gap* — refused inputs are unchanged, the others keep `main`'s lines.
- FC-007, FC-008, FC-009 — no fix without effect. FC-010, FC-011, FC-012 — second pass, above. FC-013 — a refused shape is not one the formatter keeps (SHARED-DIAG-010).
- FC-015 — *Policy ownership*. FC-016, FC-027, matrix *Parents of the handled node* — the check walks all trivia and names no node kind. FC-026, matrix *Picking the last element* — first, middle, last directive.
- FC-028, FC-041 — the check reads the node alone. FC-030 — no change. FC-031 — the changed summaries describe the code, apart from the sentence of finding 7. FC-032 to FC-035 — builds of this commit; values from the specs.
- FC-038 — no output is refused on the second pass. FC-039 — no outer match stops the walk. FC-043 — the fixes ask as for every shape; none was offered without effect. FC-046 — one walk; a block's check is linear.

Cannot reach the change: FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 (nothing rewrites tokens, names, literals, or types); FC-014 (the new rules' gaps have formatter counterparts, unchanged); FC-037 (no text-only proof); FC-040 (retired).

## Architecture findings

**Finding 7 repeats the class of finding 5.** Both are the same decision, whether a block with skipped text may be reordered, failing between the same components: the guard assumes where the using phase puts trivia, and the phase does otherwise. In finding 5 the guard missed trailing trivia, here it exempts the first token's leading trivia because of FMT-USING-012, which holds for a directive only. The class is rare. The suggested check reads the text alone and assumes nothing about the phase.

## Hints

_None._

## Follow-up candidates

- **The fixes of RH8401 and RH5104 can write code that does not compile next to skipped text whose error a malformed `cref` hides**, the same on `main`. In a project with `GenerateDocumentationFile`:
  - RH8401: `/// <see cref="A B"/>` / `)` / `using System;` / (blank) / `class C;` builds with warnings. The fix turns `///` into `//`, the warning goes, and the build fails with CS1022.
  - RH5104: `using System;` / `namespace N; /** <see cref="A B"/> */ )` / `#pragma foo` / `class C;` builds with warnings. The fix moves the comment above the namespace, and the build fails with CS1022.

  All four built. No text is lost, but the results do not compile, which is what the filter reads. The CLI is not affected. No corpus hit known; the corpus was not searched. Cause: both fixes edit a comment in the trivia that holds the text, without a check for the text.
