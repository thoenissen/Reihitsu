Role: skeptic
Commit: d2ba5a7
Verdict: #2252: proceed, output question 1; #2251: proceed with the three amendments below, output questions 2 to 5

Every fixture below was run at `d2ba5a7` (no production change on the branch) under LF and CRLF with the same result, unless it says "read, not run".

## thoenissen/Reihitsu#2252

### Premise

Real, as a gap of the rule. The analyzer compares only neighbours inside one `Usings` list, starting at index 1 (`RH5114…Analyzer.AnalyzeUsingDirectives`), so the first directive of a list is never judged. A build with the analyzers reaches it. The existing test `NoDiagnosticForExternAliasDirectives` pins the silence. The issue's statement about the formatter is outdated: the formatter splits these lines (FMT-BREAK-064).

P11: the using directive is the rule's own construct, so this is a behavior change of the rule. The extern alias directive is a different construct and rightly stays out.

### Mechanism and candidates

_N/A_ (behavior change).

### Breaking inputs

What can stand in front of a using directive on its line: the `;` of a using directive, of an extern alias directive, or of a file-scoped head, and the `{` of a block namespace. RH5114-001 decides all of them, so its boundary is complete.

Classes: FC-003, FC-007, FC-008, FC-013, FC-019, FC-021, FC-027, FC-031 (summaries that say "previous using directive"), FC-034. Test class `RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests`.

| Candidate | Existing test |
|---|---|
| `extern alias X; using System;` in the file; in a block namespace (indentation) | silence pinned by `NoDiagnosticForExternAliasDirectives`, to be changed; namespace: none found |
| `extern alias X; extern alias Y;` alone, and `namespace N; extern alias X;`: not reported | none found for the second |
| `namespace N; using System; using System.Linq;`: two reports, fixed one at a time and by Fix All | none found |
| `namespace⏎    N; using System;` (SHARED-USING-010: four spaces) | none found; for the second directive, `scripts/apply-fix.sh RH5114` gives `    using System.IO;` today |
| gap: none (`;using`), one space | none found for the new tokens in front |
| gap: `/* c */`, `/** c */` on the line: reported, no fix | existing tests cover only a using directive in front |
| gap: `// c⏎`, `/// c⏎`, a comment that holds a line break, a `#pragma` or `#if` line: not reported | as above |
| `global`, `static`, and alias directive behind an extern alias directive | only behind a using directive |
| `{ using System;` | `NoDiagnosticForSingleDirectiveSharingTheLineOfTheNamespaceBrace` |
| formatter output of both new shapes is not reported (FC-013) | none found |

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer, code fix | must change; the fix finds its gap through the using directive in front, which the first directive of a list does not have |
| Fix All | must stay (batch) |
| Formatter | must stay |
| `Reihitsu.Core` | not involved: `UsingDirectiveOrderingUtilities.GetLineIndentation` already gives the indentation |
| Rule page, message, titles | must stay; they already fit |

### Refuse option

Keep the rule silent (option B of question 1): no code. The requested change needs a different neighbour lookup in the analyzer and the fix, no new type and no new mechanism, so refusing saves little. The shape is rare: no hit in this repository's `src/`. Reporting without a fix is no simpler, because the existing rewrite covers the new gap. Declaring the shape unsupported deletes no special case, so it is not an option.

### Output questions

Question 1 of `01-spec-author.md` is correct and complete. It names the `{ using System;` case only in text; showing it as a block is optional.

### Internal choices

- **A missing semicolon.** RH5114-001 now names "the semicolon that ends" the element in front. For `using System using System.Linq;` (CS1002) that token is missing, and today's code compares the last token that has text (read, not run; `apply-fix.sh` refuses the fixture as a parse error). The code does not compile; recommendation: no requirement and no test, and the implementer keeps today's comparison for two using directives.
- **`namespace⏎    N; using System;`.** SHARED-USING-010 decides the four spaces; agreed with the spec author.

### Issue goals

- "The formatter output and the rules must agree": holds under option A, because the formatter's output is never reported.
- No goal to drop.

### Architecture findings

_None._

### Follow-up candidates

- **New-rule candidate: an extern alias directive or a member behind another header element on its line** (`extern alias X; extern alias Y;`, `namespace N; class C`, `using System; class C`). Whole-document formatting splits each. For the two member shapes, RH5103 and RH5404 report nothing. It does not damage user code; no corpus hit in `src/`, Scruffy not available here. This widens the spec author's candidate, so both are one register entry, next to `enum-members-sharing-a-line-rule.md`.

## thoenissen/Reihitsu#2251

### Premise

Real, as a gap of the rules. `TargetAttributePlacementAnalyzerBase.OnAttributeList` compares only the closing bracket with the token behind it. `using System; [assembly: CLSCompliant(true)]⏎class C` gives no diagnostic. The formatter statement of the issue is outdated (FMT-BREAK-064).

### Mechanism and candidates

_N/A_ (behavior change).

### Breaking inputs

What can stand in front of a list of the compilation unit: the `;` of a using or extern alias directive, or the `]` of another file list. Anything else is CS1730 (run: a list behind a local function, behind `using System;;`, and behind `namespace N;`). The boundary of SHARED-ATTR-031 is complete.

**A list that ends the file is the input most likely to be missed.** SHARED-ATTR-031 says that what stands behind the list decides nothing, but no example shows a list with nothing behind it, which is the usual form of an `AssemblyInfo.cs`:

```csharp
using System; [assembly: CLSCompliant(true)]
```

It compiles and is not reported today, with and without a final line break. The analyzer and the code fix both return early when `AttributeTargetUtilities.TryGetTokenAfterAttributeList` finds no token, so both early returns block the new report and its fix.

Classes: FC-003, FC-004, FC-007, FC-008, FC-013, FC-019, FC-020, FC-021, FC-027, FC-031 (the comment "Both placements rewrite the gap …" in the fix, and the analyzer's summary). No existing test of RH5501 or RH5503 holds a directive in front of a list, so "none found" holds for every row.

| Candidate | Expected under the draft |
|---|---|
| list ends the file, with and without a final line break; also with `// c` behind it | reported; fixed, the last one without a fix |
| `using`, `global using`, `static`, alias, and `extern alias` in front; `assembly:` and `module:` | reported, fixed |
| code on both sides: `class C`, `[Obsolete] class C`, `namespace N;` | one report, both breaks in one application |
| `using System; [assembly: A] [assembly: B] class C`, one at a time and Fix All | two reports, three breaks |
| `using System; [assembly: A] [module: B] class C` | one report per rule; each fix leaves the other rule's gap |
| list over several lines; also with `/* c */ class C` behind its `]` | reported for the front gap; only the front gap changes |
| gap in front: none, space, `/* c */`, `/** c */` | reported; the comments withhold the fix |
| gap in front: `// c⏎`, `/// c⏎`, a comment that holds a line break, a `#pragma` or `#if` line | not reported; `/// c⏎` also in the documentation mode `None`, which analyzers meet |
| gap behind: `⏎// c`, `⏎#if` with disabled text, `⏎/** doc */` | reported and fixed; the gap behind stays |
| `[assembly: A] /* c */ [module: B]` without a directive in front | neither is reported (see amendment 2) |
| directive indented four spaces | list goes to the first column (SHARED-ATTR-032) |
| formatter output of each shape | not reported |

Checked for FC-007 on the fix results (`using System;⏎[assembly: …]`, `namespace N;⏎using System;`, and the list of question 4 A): RH5104, RH5501, RH5505, RH5030, RH5101, and RH5203 report nothing.

After the RH5104 fix, `// b`, `/* a */`, and a comment inside the list each stand above the line, so the statement that the other fix is then offered holds.

### Required amendments

1. **SHARED-ATTR-031 and SHARED-ATTR-032: state the list that ends the file.** Add the example above to both; the fix breaks the line in front and writes nothing behind.
2. **SHARED-ATTR-031, `Why:`.** "A gap between two lists already has a list that is reported for it" is false for a comment in that gap. RH5501 and RH5503 report nothing for

   ```csharp
   [assembly: System.CLSCompliant(true)] /* c */ [module: System.CLSCompliant(true)]
   class C
   {
   }
   ```

   although the formatter splits it. SHARED-ATTR-005, unchanged, decides the silence; once RH5104's fix has moved the comment, RH5501 reports the first list. The `Why:` has to say so.
3. **Rule pages.** See question 5: the first sentence is wrong for a list that shares only the line of the directive in front of it.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Placement analyzer base and code-fix base | must change for the separate-line mode and file lists only; every other placement rule must keep its reports and fixes |
| Fix All | must stay (`DocumentOrderFixAllProvider`) |
| Formatter | must stay |
| `Reihitsu.Core` | not involved; `SyntaxTokenPositionUtilities.IsFirstOnLine` already decides whether a token is on a later line than the token in front of it, a comment with a line break included |
| Rule pages | must change |
| Messages, titles | must stay |

### Refuse option

- Keep both rules silent (option B of question 2): no code.
- Report and withhold the fix whenever a directive stands in front: saves the front half of the rewrite, but takes away the fix that `using System; [assembly: A] class C` has today. Not recommended.
- The requested change adds one more gap to the existing rewrite: no new type, no new mechanism. The class is rare (no hit in `src/`), but the check is cheap, so the policy does not ask for a refusal.
- Declaring the shape unsupported deletes no special case, so it is not an option.

### Output questions

Questions 2 to 5 of `01-spec-author.md` stand, with these corrections.

**Question 2 (shape): show the neighbour on the other side.** Its reason, "the rules ask for a line of its own", also fits every other own-line attribute rule, which ignores the code in front as well. Add to it:

> Unchanged in both options, because it belongs to other rules (RH5505 · Class attributes must be on their own line, and the other own-line attribute rules):
> ```csharp
> using System; [Obsolete]
> class C
> {
> }
> ```
> is not reported.

**Question 3: show the second boundary input.** Next to `[assembly: A] /* c */ class C`, name

> ```csharp
> [assembly: CLSCompliant(true)] /* c */ [module: CLSCompliant(true)]
> class C
> {
> }
> ```
> which stays unreported in both options.

The input `using System; [assembly: A( // c⏎1)] class C`, which the lead plans to add, need not be asked. It is one member of a class: a list over several lines, with a comment on the line of its opening bracket and code behind its closing bracket. `using System; /* c */ [assembly: A(⏎1)] class C` is the other member; both have the fix today. Every member already violates RH5104, so the class is rare by `sdd/policy.md`, and withholding the fix there is not an output question.

**Question 5: replace option A.** For a list that shares only the directive's line, nothing behind it has to move, yet the first sentence tells the reader to move it. Recommended text:

```text
Put the attribute list on a line of its own: move the declaration that follows onto the line after it, and if a `using` or `extern alias` directive stands in front of the list on its line, move the list onto the line after the directive. A code fix is offered and performs these edits for you.
```

Question 4 is correct as written; the columns of its input are right (53).

### Internal choices

- The list goes to the first column, while RH5114 copies the indentation of the line. For an indented `    using System; [assembly: A]` the two differ. SHARED-ATTR-008 already ignores the column of the list; keep the draft.
- The gap between two lists stays with the list in front: agreed.

### Issue goals

- "Report an attribute list that shares its line with the token in front of it": narrowed to a directive in front. The rest is the gap between two lists, which SHARED-ATTR-004 and SHARED-ATTR-005 decide unchanged. Nothing new becomes visible; the pull request should state it.
- "A comment written behind the directive stays on the directive's line": drop it. SHARED-FIX-017, unchanged, withholds the fix; agreed with decision 1 of `00-lead.md`.

### Architecture findings

_None._

### Follow-up candidates

- **The other own-line attribute rules ignore the code in front of the list.** `using System; [Obsolete]⏎class C`, `} [Obsolete]⏎class B`, and `int _a; [Obsolete]⏎int _b;`: RH5505 and RH5517 report nothing, and whole-document formatting splits all three. By P11 this is those rules' own gap. It does not damage user code; no corpus hit in `src/`, Scruffy not available here. Question for the entry: report the list, as RH5501 does under question 2 A, or stay silent.

## Whole run

- `EveryRequirementOfAnEnforcedSpecIsCovered` was not run again; the spec author reports it failing until the tests exist.
- No refusal is stated as a list of found shapes; both boundaries are complete by the grammar.
- No intended fix or hoped-for verdict was in the prompt.
