Role: skeptic
Commit: 5bfda9c
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue comment prescribes a solution (drop the `behindLeadingDirectives` flag and use one placement for every caller). It is agent text, so I treated it as a proposal (see *Issue goals*).

Cases 1–3 and 5 of the change doc go ahead as drafted. Case 4 (a comment on its own line between the previous statement and the first directive) has two readings that give different output. The draft's reasons for its reading are wrong for that shape (see *Output questions*). The maintainer has to pick before the test implementer starts.

## Premise

The premise holds, and callers reach it. The caller is the code fix of each of the 19 rules built on `StatementShouldBePrecededByABlankLineCodeFixProviderBase` (RH5001–RH5010, RH5012–RH5019, RH5021, RH5029), both for one diagnostic and through Fix All (`WellKnownFixAllProviders.BatchFixer`). The fix calls `BlankLineCodeFixUtilities.TryInsertBlankLineBefore(..., behindLeadingDirectives: false, ...)`, which inserts the end-of-line at index 0 of the statement's first-token leading trivia. That index is in front of the first directive. RH5011 is not in this list: it has its own fix code. The issue comment's "RH5001–RH5019" is off by that one rule; the change doc's list is right.

Reach: the analyzer (`StatementShouldBePrecededByABlankLineAnalyzerBase.OnStatement`) reports a statement when the gap has no blank line and `SyntaxTriviaUtilities.IsPrecededByDirective(gap)` is false. So a directive in the gap reaches the fix only when a comment stands below the last directive. A directive always starts a line, so the previous token's trailing trivia ends at an end-of-line outside any comment. Every gap with a directive therefore takes the "insert one line break into the leading trivia" branch, never the "move the statement" branch.

Reproduced on this branch (src unchanged since f487f27), fixtures under `/tmp/sk1447/` (now deleted), `scripts/compile-fixture.sh` → all compile:

- `scripts/apply-fix.sh RH5002 /tmp/sk1447/rh5002` puts the blank line above the first directive, LF and CRLF, 1 iteration, in each of these fixtures:
  - the issue's example (`a++;` / `#if DEBUG` / `a--;` / `#endif` / `// why` / `if (a > 0) { }`);
  - `/* c */ if` on the statement's line behind `#if X`/`#endif`;
  - `// mid` between `#if !NEVER` and `#endif`, then `// second`;
  - a switch section (`case 1:` / `a++;` / `#pragma warning disable CS0168` / `// why` / `if`).
- The same gap gets two diagnostics today, and their fixes disagree. Fixture `f2`, in the body of `void M(int a)`:

  ```csharp
          if (a > 0)
          {
          }
  #if X
  #endif
          // note
          if (a > 1)
          {
          }
  ```

  `--diagnostics-only` reports RH5030 at (7,9) and RH5002 at (11,9). `apply-fix.sh RH5030` inserts the blank line between `#endif` and `// note`. `apply-fix.sh RH5002` inserts it between `}` and `#if X`. `scripts/format.sh` inserts it between `#endif` and `// note`.

`scripts/format.sh` was run twice over all fixtures. The second pass is stable. Wherever the gap's first own-line trivia is a directive (issue example, `f2`, `f4`, `f5`, switch section, two `#pragma`s with comments between them, trailing `// t` on the previous statement's line), the formatter puts its one blank line behind the last directive. That matches the drafted SHARED-STMT-006.

Severity: low. Every output is stable, and nothing is dropped or moved. The defect is consistency: one gap gets three placements (RH5030, RH5002, formatter), and in change-doc case 2 the blank line lands inside the active `#else` branch. The issue's claim that fix and formatter "would undo each other" is false; the spec author found the same and did not carry it over.

## Mechanism and candidates

_N/A._ This is a behavior change. For the record, the dispatch:
- Placement: one Core helper, `SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives`. It returns the index after the last trivia with `IsDirective`. The formatter's `BlankLineEditor` (two call sites) and the RH5030/RH3208 fixes already use it.
- Reach: the 19 analyzers listed above.

## Breaking inputs

Failure classes that reach the change:
- FC-019 and FC-020: directives and comments in the gap.
- FC-021: an end-of-line comment on the previous statement's line.
- FC-003: both sides of the case-4 boundary.
- FC-016: the 19 sibling rules, and RH5030 on the same gap.
- FC-026: the same directive written twice.
- FC-007: one pass silences the diagnostic and raises no other RH diagnostic in the edited gap.
- FC-008: Fix All.
- FC-017: CRLF for every new fix test.
- FC-004: the edit only inserts a line break, so a cell holds only if no comment, directive, or disabled text moves.

Matrices that apply:
- *Trivia in a gap*: the guard inspects the gap and the fix inserts into it.
- *Picking the last element*: the fix picks the last directive of the trivia list.
- *Parents of the handled node*: the fix handles `StatementSyntax`.

I found no existing code-fix test with a directive in the gap of any of the 19 rules. I searched every `RH50xx…AnalyzerTests.cs` of these rules for a directive line in test code. The only hits were analyzer-only tests and `#endregion // Tests`. Unless noted, each cell below is "none found". Expected placement: "behind the last directive" is the draft's reading and holds for both readings unless a cell says otherwise.

| # | Cell | Input (gap between `a++;` and the statement) | Existing test |
|---|---|---|---|
| 1 | Trivia: none | `// note` above `if`, no directive. Placement unchanged | `RH5002…AnalyzerTests.VerifyDiagnosticForIfStatementWhenCommentLineDirectlyPrecedesIt` and the other SHARED-STMT-004 tests |
| 2 | `#if` group with disabled text, `//` comment on its own line | `#if NEVER` / `a--;` / `#endif` / `// why` (spec example `M`, change-doc case 1) | none found |
| 3 | Empty group | `#if X` / `#endif` / `// note` (issue comment) | none found |
| 4 | `#endif` closing the active `#else` branch the previous statement is in | spec example `N`, change-doc case 2 | none found |
| 5 | Inside the branch `#if` opens | spec example `O`, change-doc case 3 | none found |
| 6 | `#pragma` | RH5008 spec example | none found |
| 7 | `/* */` on the statement's line behind the directive (SHARED-STMT-004 second bullet) | `#if X` / `#endif` / `/* c */ if (a > 0)` | none found |
| 8 | `/* */` on its own line, one line and multi-line, behind the directive | `#endif` / `/* c */` / `if` | none found |
| 9 | `/** */` and `///` behind the directive (comments, not directives) | `#endif` / `/// c` / `if` | none found |
| 10 | End-of-line `//` on the previous statement's line (FC-021) | `a++; // t` / `#pragma warning disable CS0168` / `// c` / `if`. Formatter: behind `#pragma` | none found |
| 11 | Comment between two directives | `#if !NEVER` / `// mid` / `#endif` / `// second` / `if`, and `#pragma … disable` / `// x` / `#pragma … restore` / `// y` / `if`. Formatter: behind the last directive | none found |
| 12 | Boundary (FC-003): a comment on its own line above the first directive, as `//` and as a two-line `/* */` | `// first` / `#if NEVER` / `a--;` / `#endif` / `// second` / `if`, and `// first` / `#pragma …` / `// second` / `if`. **Output in question** (A: behind the directive; B: above `// first`) | none found |
| 13 | Picking the last directive: one, two, three or more directives, so first, middle, and last differ | `#pragma A` / `// x` / `#if !NEVER` / `// y` / `#endif` / `// z` / `if` | none found |
| 14 | The same directive written twice (FC-026) | `#pragma warning disable CS0168` / `// x` / `#pragma warning disable CS0168` / `// y` / `if` | none found |
| 15 | Last directive is `#else` or `#elif`: the statement is in that branch | `#if NEVER` / `a--;` / `#else` / `// c` / `if … ` / `#endif` | none found |
| 16 | Other directive kinds: `#nullable`, `#line`/`#line default`, `#warning`, and `#region`/`#endregion` inside a member. The last is rare: RH7303 reports it and the formatter refuses it (FMT-UNSUP-023), but the fix does not call the formatter, so the fix still runs | `#nullable enable` / `// c` / `if` | none found |
| 17 | Indented directive (whitespace in front of `#`) | `        #endif` / `// c` / `if` | none found |
| 18 | Parent: switch section | `case 1:` / `a++;` / `#pragma …` / `// why` / `if` / `break;` | none found |
| 19 | Previous token `}`: RH5002's result must equal RH5030's for the same gap | fixture `f2` quoted under *Premise* | none found for RH5002; RH5030's side is pinned by `RH5030BlankLineAfterClosingBraceAnalyzerTests` |
| 20 | First token `await`: `await using` (RH5005), `await foreach` (RH5006) | `#endif` / `// c` / `await foreach (…)` | none found |
| 21 | A rule other than RH5002: RH5008, and RH5021 (expression statement behind a local declaration) | change-doc case 5; `var b = a;` / `#pragma …` / `// c` / `a++;` | none found |
| 22 | CRLF for each new fix test (FC-017) | — | none found |
| 23 | Fix All: two directive gaps in one document (FC-008) | — | `GetFixAllScenario` overrides hold no directive; none found |
| 24 | Convergence (FC-007): after the fix, RH5002 is gone and RH5020 does not report the comment behind the directive | — | none found |
| 25 | Analyzer side unchanged: directly behind a directive, not reported | — | `RH5002…VerifyNoDiagnosticForIfStatementDirectlyBelowDirective`, `RH5008…VerifyNoDiagnosticForReturnStatementDirectlyAfterEndIfDirective`, `RH5029…VerifyNoDiagnosticWhenLocalDeclarationDirectlyFollowsEndIfDirective` |

*Parents of the handled node*: the analyzer reports only statements whose parent is a `Block` or a `SwitchSection` (cells 2 and 18). Nesting depth and single- versus multi-line statement form do not reach the changed decision, which reads only the leading trivia of the statement's first token. One cell per base is enough.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Statement analyzers (`StatementShouldBePrecededByABlankLineAnalyzerBase`, 19 rules) | Must stay. Reporting is unchanged (SHARED-STMT-003) |
| `StatementShouldBePrecededByABlankLineCodeFixProviderBase` | Must change: the placement it asks for |
| `BlankLineCodeFixUtilities.TryInsertBlankLineBefore` | May change. Whether the flag stays is an internal choice. Under reading B the base's placement differs from RH5030's on the case-4 shape, so one placement for every caller is then not possible without a SHARED-AFTERBRACE-001 change |
| `Reihitsu.Core` `SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives` / `IsFollowedByDirective` | Must stay. These are existing helpers |
| RH5030 and RH3208 fixes (SHARED-AFTERBRACE-001) | Must stay |
| Fix All | Not involved in code (BatchFixer unchanged). Covered by cell 23 |
| Formatter (`BlankLineEditor`, FMT-BLANK-016) | Not involved. Must stay |
| Rule pages RH5001–RH5010, RH5012–RH5019, RH5021, RH5029 | Not involved. No page shows a directive in the gap, and the "comment directly above" sentence (e.g. `documentation/rules/RH5002.md` line 20) holds under both readings |
| Spec `shared/statement-blank-lines.md`, change doc | Already changed. They change again if B is chosen (see below) |
| Tests | Must change: SHARED-STMT-006 has no test, which is why `EveryRequirementOfAnEnforcedSpecIsCovered` fails |

## Refuse option

- **Withhold the fix for a gap that holds a directive.** This costs about the same production code as the requested change: a cheap trivia check in `CanInsertBlankLineBefore`, against flipping one argument in the base. The class is not rare: an `#if DEBUG … #endif` or a `#pragma` between statements, with a comment below it, is common in method bodies, and no other rule reports it except in the case-4 shape. Refusing would turn a working fix into a missing one for common code. Not recommended.
- **Declare a shape unsupported.** The span would be a preprocessor directive in the leading trivia of the first token of a statement that follows another statement in a block or switch section, from that directive through the statement's first token, with directives at the start of a member or file excepted. It would delete the directive branch of `FindIndexAfterLeadingDirectives` at its four call sites (two formatter, RH5030, RH3208) and the directive clauses of FMT-BLANK-005/016 and SHARED-AFTERBRACE-001. It would refuse every file with an `#if`/`#pragma` between statements, which people write commonly. `sdd/policy.md` (*Special cases do not grow the source*, last bullet) puts a refusal of commonly written code outside this rule. So I see no live option for escalation 10. I name it because the role requires it; the lead decides.
- **No change** (the issue comment's option B: keep both placements). Costs nothing, but leaves the RH5030 and RH5002 fixes disagreeing on one gap (`f2`) and the blank line inside an active `#else` branch (case 2).
- **Narrower option**, which is reading B in *Output questions*: use the after-directive placement only when the gap's first own-line trivia is a directive. It costs the same as the draft. `SyntaxTriviaUtilities.IsFollowedByDirective` in `src/Reihitsu.Core` already decides "the first non-whitespace, non-end-of-line trivia is a directive".

## Output questions

**shape — the boundary of SHARED-STMT-006 (change-doc case 4).** The draft (reading A) gives the case-4 shape an output that differs from whole-document formatting and that depends on the order in which the user applies fixes. Two claims in the draft that argue for A are false for this shape:

- SHARED-STMT-006 `Why:` says "so a fix and the formatter give the same output for the same input".
- The change doc rejects the alternative because "FMT-BLANK-016 places the blank line the formatter inserts behind the directive in both shapes".

In fact the formatter inserts no FMT-BLANK-016 line here. FMT-BLANK-011 already puts a blank line above `// first`, which satisfies FMT-BLANK-001. Evidence:
- `format.sh` on fixture `f3` (below) adds one blank line, between `a++;` and `// first`, and none behind `#endif`. A two-line `/* */` in place of `// first` gives the same.
- `--diagnostics-only RH5020` reports `// first` at (6,9) on the input and also on the A output.
- `apply-fix.sh RH5020` on the A output adds a second blank line above `// first`, and `format.sh` on the A output does the same, so the result has two blank lines.
- `apply-fix.sh RH5020` on the input puts the blank line above `// first`, after which `--diagnostics-only RH5002` reports nothing.

So under A the final output is one blank line or two, depending on which fix runs first. Under B it is one either way, and equal to formatting.

---

**RH5002 · If-Statement should be preceded by a blank line — a comment above the directive in front of the statement** (the same for every statement blank-line rule)

Input:
```csharp
class C
{
    void M(int a)
    {
        a++;
        // first
#if NEVER
        a--;
#endif
        // second
        if (a > 0)
        {
        }
    }
}
```

Before (`main`):
```csharp
        a++;

        // first
#if NEVER
        a--;
#endif
        // second
        if (a > 0)
```

After, A (the draft):
```csharp
        a++;
        // first
#if NEVER
        a--;
#endif

        // second
        if (a > 0)
```
"Comments should be preceded by a blank line" is still reported on `// first`. Fixing it adds a second blank line above `// first`. Formatting the file gives B instead.

After, B (recommended): unchanged from `main`:
```csharp
        a++;

        // first
#if NEVER
        a--;
#endif
        // second
        if (a > 0)
```

Why B: it is what formatting the file gives, it clears the comment rule on `// first` in the same fix, and it ends with the same single blank line whichever fix runs first.

Both sides of the boundary. A and B give the same output, behind the last directive, when the gap's first own-line trivia is a directive: change-doc cases 1, 2, 3, and 5. They also agree when a comment stands at the end of the previous statement's line:
```csharp
        a++; // t
#pragma warning disable CS0168

        // c
        if (a > 0)
```
This matches the formatter (fixture `t1`). The list of shapes where A and B differ is complete: exactly the gaps whose first own-line trivia is a comment and that hold a directive later. With a closing brace in front (fixture `h1`: `}` / `// first` / `#pragma warning disable CS0168` / `// second` / `if`), RH5030's fix today gives A's placement, while RH5002's fix and the formatter give B's. Under A, RH5002 matches RH5030. Under B, RH5002 matches the formatter, and RH5030 is left as a follow-up.

If B is chosen:
- SHARED-STMT-006 applies only when the gap's first own-line trivia is a directive.
- SHARED-STMT-004's amended first bullet keeps "above the first comment" for a gap that starts with a comment.
- Case 4 leaves the change doc's *Visible output changes*.
- The rejected alternative and the case-4 note change accordingly.

## Internal choices

- **One statement of the rule.** The placement "behind the last directive, never directly in front of one" is now stated three times: FMT-BLANK-016, SHARED-AFTERBRACE-001, and SHARED-STMT-006. The code has one owner, `FindIndexAfterLeadingDirectives` in Core. The spec author chose to restate it with its own `Why`. Alternative: state the placement once and reference it. Recommendation: keep the restatement only if the case-4 answer makes the specs differ (B), and reference FMT-BLANK-016 otherwise. Either way, correct the false "same output" claim in SHARED-STMT-006's `Why` and in the change doc's case-4 note and *Alternatives*.
- **Keep or drop the `behindLeadingDirectives` flag.** Under A every caller passes `true`, and the flag can go. Under B the statement fixes need their own condition. No visible output depends on this choice.

## Issue goals

- "SHARED-STMT-004 states P37": met through the new SHARED-STMT-006, which SHARED-STMT-004 references. Internal; no change needed.
- "The RH5002/RH5008 fixes follow it (and the other SHARED-STMT-004 users)": keep. All 19 rules share one base, so one change covers them.
- The issue's *Alternatives* claim "fix and formatter would undo each other": drop. It is false; today's fix output is stable under formatting. No visible output depends on it.
- The issue comment's "drop the flag and use one placement for every caller": a prescribed solution. Internal under A. Not possible under B without changing SHARED-AFTERBRACE-001, which is outside this issue. Drop it as a goal; the PR states the result.
- The issue's text (after the last directive, "directly above the first comment or the statement") does not decide case 4. That is the output question above, not a goal to drop.

## Architecture findings

_None._ The placement is decided by one Core helper shared by the formatter and the fixes. The case-4 difference comes from the formatter combining two requirements (FMT-BLANK-011 and FMT-BLANK-001) while each fix applies one rule. Both sides are stable and analyzer-clean, so it is a visible-output question, not a structural defect. The spec duplication is under *Internal choices*.

## Follow-up candidates

**RH5030 · Blank line after closing brace — a comment above the directive behind a closing brace.** This applies only if the maintainer picks B above. Outside this run: SHARED-AFTERBRACE-001.

Input:
```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
        }
        // first
#pragma warning disable CS0168
        // second
        if (a > 1)
        {
        }
    }
}
```

Before (`main`), from `apply-fix.sh RH5030`:
```csharp
        }
        // first
#pragma warning disable CS0168

        // second
        if (a > 1)
```
RH5020 still reports `// first`. `format.sh` on the input gives B.

After, A: unchanged.

After, B (recommended if B is chosen above):
```csharp
        }

        // first
#pragma warning disable CS0168
        // second
        if (a > 1)
```

Why B: it is what formatting gives and what the statement fixes would give for the same gap.

The spec author's RH5011 candidate is already in `00-lead.md`. I did not re-check it.
