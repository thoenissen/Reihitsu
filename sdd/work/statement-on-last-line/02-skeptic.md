Role: skeptic
Commit: bdad0ca (spec diff); runs on 67a9beb
Verdict: output question (the author's two questions stand; proceed on A for both, with the four spec corrections under *Internal choices*)

## Premise

Real. Every caller that runs the analyzers reaches it: ordinary code such as `}); M();` behind a wrapped lambda, and any file with top-level statements.

- Code: `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.AnalyzeStatements` compares the two start lines; `Initialize` registers `Block` and `SwitchSection` only.
- `scripts/apply-fix.sh --diagnostics-only RH5103` on a fixture with 19 pairs, nearly all behind a predecessor that spans lines (table below): only `goto L; if (x > 2) {…}`, whose two statements start on one line, is reported. Top-level pairs on one line: none reported.
- `scripts/format.sh` twice on the same files: every pair is split except those with an empty statement between; the second run changes nothing.
- The maintainer's decision on thoenissen/Reihitsu#1116 (Q1, Q3) covers the diagnostics. It does not mention the fix; the fix at top level follows from the unchanged SHARED-FIX-007 and FMT-INDENT-002 (checked: the exception of SHARED-FIX-007 names only statements of a block or a switch section, and the formatter writes column 0 for `  K(); K();`).

The lists of RH5103-001 are complete: by reflection over Roslyn 5.13.0, `BlockSyntax.Statements` and `SwitchSectionSyntax.Statements` are the only statement lists; every other statement slot holds one statement, `GlobalStatementSyntax.Statement` among them.

The new comparison reports a superset of today's: a predecessor that starts and ends on different lines never had a successor on its start line. No diagnostic goes away under question 1, A.

## Mechanism and candidates

_N/A_ (behavior change).

## Breaking inputs

Failure classes that reach the change: FC-003, FC-005, FC-007, FC-008, FC-009, FC-013, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-027, FC-031, FC-034, FC-035. FC-030, FC-044: not reached, the fix writes one gap and reads the column of an unmoved line.

Matrices whose condition holds: *Trivia in a gap*, *Parents of the handled node*. *Cost on the analyzer path* holds only if the implementation adds a walk; the top-level list is walked once per file.

Existing tests are in `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests` (A), `…CommentOnLineTests` (C), `…TabTests` (T). "None" = none found for the new shape. "Spans" = the predecessor spans lines.

**Diagnostic**

| # | Input | Expected | Pinned by |
|---|---|---|---|
| 1 | Block, spans: wrapped call; `if` block; unbraced `if` with the body on its own line; lambda argument `});`; `do … while (x);`; `try … finally { }`; local function; verbatim string; raw string | reported | none; the unbraced `if` stands in `SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens` (A), whose expected values change |
| 2 | Section, spans: `case 1: M(1,⏎2); break;` | reported | none |
| 3 | The statement on the line below the predecessor's last line | not reported | `VerifyNoDiagnosticsWhenStatementsAreOnSeparateLines` (A) for one-line predecessors; none for spans |
| 4 | The statement behind the closing line of a comment that starts on the predecessor's line | not reported | none |
| 5 | Embedded `;` that ends the predecessor: `L:⏎; M();`, `while (x)⏎; M();` | reported and fixed; the predecessor is a labeled statement or a loop, not an empty statement | none (`L: ; M();`, `if (x) ; M();` on one line are reported and fixed today) |
| 6 | Empty statement between, spans, in a block, a section, and at top level; also `;;` between | question 1 | `VerifyStatementBehindEmptyStatementIsReportedWithoutCodeFix` (A) for one line in a block |
| 7 | Leading `;` on its own line in front, at top level; and `M(1,⏎2);⏎; M();` | not reported | `VerifyStatementBehindLeadingEmptyStatementIsNotReported` (A) in a block |
| 8 | `break; case 5: M();`, also with a previous section's last statement that spans lines | not reported | none (`VerifyFirstStatementOnCaseLabelLineIsNotReported` (A) covers the own label only) |
| 9 | Top level: first statement behind a `using` directive on its line | not reported | none |
| 10 | Top level: two and three statements on a line; a block `{ }` and a local function as reported statement and as predecessor; spans; a statement in a type behind the statements | reported, one each; the type's own blocks as before | none |
| 11 | Spans, in an interpolation of a `$"` string before C# 11, the predecessor holding a multi-line verbatim string; and in C# 11 | not reported; reported | `StatementInsideANonVerbatimInterpolation…` (A) for one line |
| 12 | A directive with disabled text inside the predecessor's argument list, the gap on the last line | reported and fixed (RH5103-003; SHARED-DIAG-008 keeps a fix that leaves the directive in place) | none |

**Code fix**

| # | Input | Expected | Pinned by |
|---|---|---|---|
| 13 | Shapes 1, 2 | own line, column of SHARED-STMT-007, nothing else changes; LF and CRLF | none |
| 14 | Shape 10, one predecessor indented | column 0, the indented predecessor keeps its column | none |
| 15 | Spans and top level, gap holding `/* */`, `/** */` | reported, no fix (RH5103-004) | A, C for one line in a block |
| 16 | A comment RH5104 reports on the predecessor's first line only: `M(1, // c⏎2); M(3, 4);` | reported, fix offered: that line does not change (SHARED-FIX-017) | none |
| 17 | The same comment behind the reported statement on the shared line; and a comment inside the predecessor that ends on its last line | reported, no fix | C for one line |
| 18 | `{` on the line on which the spanning predecessor starts: lambda, `if`, method body | reported, no fix (RH5103-005) | `NoFixIsOfferedInABlockWhoseOpeningBraceIsOnTheLineOfThePrecedingStatement` (A) for one line |
| 19 | The other side: `{ A();⏎B(1,⏎2); C();` | fix offered | `FixIsOfferedInABlockWhoseOpeningBraceIsOnAnEarlierLine` (A) for one line |
| 20 | Fix All: three statements on a line at top level; a reported statement that spans lines and holds a reported one on its last line | every diagnostic gone in one application | none (`GetFixAllScenario` (A) covers a section) |

A line-start directive cannot stand in a gap on one line, so the directive cells of *Trivia in a gap* arise only inside the predecessor (12).

Facts for the tests:

- On `a(); b(); { c(); }`, `root.FindNode(<span of the statement>)` returns the `GlobalStatement`, whose `FirstAncestorOrSelf<StatementSyntax>()` is null. A top-level test that only checks the diagnostic would not notice a missing fix (FC-009, FC-017).
- A file with top-level statements needs a console-application compilation (CS8805 otherwise); `scripts/compile-fixture.sh` compiles a library.
- The spec author's outputs come from a patched copy (FC-035). I checked the columns of all fixed examples by hand against SHARED-STMT-007: they agree.
- FMT-BREAK-006 at top level (formatter) is existing behavior, already pinned by `SeparatesTopLevelStatements`, `KeepsEmptyTopLevelStatementOnSharedLine`, and `KeepsStatementAfterEmptyTopLevelStatementOnSharedLine` in `OneLineClassBodyMembersFullPipelineTests`. Only the `/* */` comment between two top-level statements, which the new example shows, has no test there.

**Analyzer against formatter (FC-013).** Formatter output holds no pair the changed rule reports, except across an empty statement (question 1). Analyzer-clean code the formatter changes, intended under P11: `using System; M();` (a member behind a directive, another construct) and `break; case 5: M();` (label placement; thoenissen/Reihitsu#1560 is the open rule about labels sharing a line).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH5103 | must change |
| Code fix RH5103 | must change for top level (previous statement, finding the statement); must stay for blocks and sections |
| Fix All | must stay |
| `BlankLineCodeFixUtilities.GetMovedStatementIndentation` | must stay: it returns an empty indentation for a parent that is neither a block nor a section, which is column 0 |
| RH5011, RH3208, statement blank-line fixes | not involved. The blank-line rules never report a top-level statement (SHARED-STMT-002); the RH3208 fix on `int K() => 1; M();` at top level leaves `M();` behind the `}` and does not move it, so the author's claim that no other fix moves a top-level statement holds. RH5103 now reports that remaining line |
| Formatter | must stay |
| `Reihitsu.Core` | not involved |
| Rule page | must change (question 2); message and title stay |

## Refuse option

- **Withhold the fix at top level:** saves a few production lines in one provider and no type. Two top-level statements on a line are rare, but the fix needs no special case, so nothing is gained. Not recommended.
- **No change:** contradicts the maintainer's decision on thoenissen/Reihitsu#1116.
- **Declare a shape unsupported:** no option; it would delete no special case.
- Withholding in shape 18 is the unchanged RH5103-005, and it needs no new guard.

## Output questions

The author's two questions stay open and are correctly formed; the outputs under *Before* reproduce. Additions for question 1:

**1 · RH5103 — an empty statement between the two statements: A (recommended).** Not resolved by the specs: RH5103-001 and the example of RH5103-004 report `M(); ; M();`, while SHARED-DIAG-010 forbids a layout rule to report a shape a formatter requirement keeps, and FMT-BREAK-006 keeps this one. The question should also tell the maintainer:

- After formatting, the diagnostic remains until the `;` is removed. RH3102 (*Code must not contain empty statements*) already reports the `;`; its fix removes it in a block or a switch section, not at top level (checked). Without the `;`, the RH5103 fix is offered.
- The answer covers blocks, switch sections, and top-level statements alike; the list is complete.
- One more line for the boundary, the same under A and B: in `L: ; M();` and `if (x) ; M();`, the `;` belongs to the statement in front, so `M();` is reported and fixed as today.

Why A: it is today's behavior in a block, two real statements do share the line, and the `;` that blocks the fix has its own rule. B is what SHARED-DIAG-010 alone would give; the reason for it is that a formatted file should not keep a layout diagnostic.

**2 · RH5103 — rule page description: A (recommended).** As drafted; no addition.

No further output question found.

## Internal choices

1. **SHARED-DIAG-010 needs the exception under question 1, A.** It lists its exceptions by name (RH5111, RH5419, RH5022, RH8304) and does not name RH5103. The contradiction exists on `main` for blocks; this change extends it to two new cases. Recommendation: name the exception there, with RH3102 as the reason, and refer to it from RH5103-001. Under B, nothing is added there.
2. **RH5103-005, `Why:`, does not cover its new example.** It justifies the refusal with "a block written on one line … is already reported by RH5417 … and RH5403". Observed for `Action b = () => { M(1,⏎ 2); M(3, 15); };` and `void O() { M(1,⏎ 2); M(3, 19); }`: none of RH5401 to RH5419 reports either; only the `if (x > 1) { M(1,⏎ 2); …}` form is reported, by RH5402. The requirement still decides the output (no fix). Recommendation: state the reason by its cause, the `{` on the line of the code that owns the block, and limit the sentence about RH5417 and RH5403 to blocks on one line. The change doc's "Their reasons hold for a predecessor that spans lines" needs the same limit.
3. **SHARED-STMT-007, `Why:`, says a label behind other code on its line "is already reported by RH5402 and RH5103".** With `break;` on a line of its own start, `break; case 2: M();` is reported by neither (checked), and the maintainer's answer to batch 1 keeps it so. Recommendation: correct the clause in this run; wording only.
4. **RH5103-005 names the line on which the preceding statement starts, not the one on which it ends.** With a spanning predecessor the two differ. Keep "starts": on the end line, the fix would be offered in a lambda's block at the column the maintainer rejected.

Question 12 (boundaries as lists): RH5103-001, RH5103-004 and RH5103-005 are stated by cause or by a complete list. FMT-BREAK-007's new sentence is a list that is right as it stands: it excepts the neighbouring *statement* only, so a type behind an empty statement is not excepted (follow-up candidate below).

## Issue goals

- "Both inputs are reported and fixed in one application", a change doc, RH5103-001 and FMT-BREAK-006 reworded, regression tests: keep.
- "Actual: not reported" for both inputs: confirmed. "Formatter spec wording only": confirmed.
- The comment's proposal (previous section's statement): decided by the maintainer, not implemented.

## Architecture findings

_None._ The provider's `GetPreviousStatement` repeats the analyzer's choice of the predecessor (closest statement of the list that is not empty); both have to gain the top-level list. Pre-existing and local; if they disagree, the fix is missing, never wrong.

## Follow-up candidates

**Formatter · a type behind an empty top-level statement stays on its line.** Damages no code; no corpus hit in `src/` (Scruffy not searched), so rare: deferred register.

Input:
```csharp
using System;

Console.WriteLine("a"); ; class C { }
```

Before (`main`, `scripts/format.sh`, stable in the second run):
```csharp
using System;

Console.WriteLine("a");; class C;
```

After, A (recommended):
```csharp
using System;

Console.WriteLine("a");;

class C;
```

After, B: unchanged from *Before*.

Why A: FMT-BREAK-007 starts every member on its own line and FMT-BLANK-021 puts a blank line in front of the declaration behind the top-level statements; with the type on the next line of the input, the formatter already writes A. `; class C { }` and `; delegate void X();` behave the same.
