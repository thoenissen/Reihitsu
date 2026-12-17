Role: auditor
Commit: dac72f55aba438d7236abf3f46f32ae7f31bc5a3
Verdict: #1773: pass; #1443: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict; it named rows 11 and 12 of `00-lead.md`, which are the lead's recorded decisions. State verified: the checkout is `dac72f55`, `origin/main` is `e9b2395b9c6affad024cd09d56f1fabedd719ed6` and is an ancestor of HEAD. `git diff ede52ff HEAD -- src tests sdd/specs sdd/changes` holds exactly what handovers 15–19 describe: SHARED-FIX-007 (*The closing brace of the list*, its `Why`, a new example block), RH5417-003, the change doc, `BlankLineCodeFixUtilities.cs` (36+/14−), and 14 tests in the RH5417 closing-brace test class. `src` and `tests` have not changed since `92f82694`, the implementer's full analyzer run. Fixtures are in `/tmp/aud20/`, outside the repository; every `apply-fix.sh` run below gave the same result under LF and CRLF, with 0 invalid-result and 0 line-ending-drift.

## Scope

Head `dac72f55`, base `e9b2395`. This is the audit of the change that answers finding #1 of `14-auditor.md` (the class refusal of rows 11 and 12), `ede52ff..dac72f55`. It is not a repair round. Previous finding #1: **closed** for every cell it listed — each now keeps `main`'s output, as rows 11 and 12 decide, and the two cells that 14 listed as holding (`} class D` and the comment tail in the member column) are refused by row 12. Finding #2 below repeats its class.

## thoenissen/Reihitsu#1773

Nothing in this pass touches #1773: no spec text, code path, or test of the keep side changed. The full analyzer run on `92f82694` (16609/16609, 17-implementer) covers the keep-side tests. 14's verdict stands: **pass**.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

### Guard scope
_N/A — no predicate of #1773 changed in this pass._

### Policy ownership
_N/A — unchanged since 14._

### Assertion adequacy
_N/A — no test of #1773 added or changed in this pass._

### Failure classes dismissed
See *Whole pass*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1443

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` `GetClosingBracesToSeparate` (the `BeginsWithMemberOf(…, GetLineFromPosition(owner.SpanStart), owner.Parent)` condition); `sdd/specs/shared/code-fixes.md` SHARED-FIX-007 (*The closing brace of the list*: "That line is not followed to an earlier line…", and the `Why` sentence "The declaration's line is checked as it stands…"); change doc *A brace moves only where its owner's line begins with a member* | FC-015, FC-044; SHARED-FIX-007 `Why` (order of single fixes), SHARED-FIX-002 `Why` | #1 | PR-introduced | See **Finding 2** below the table. | See **Finding 2**. The owner re-derives the exact form; the lead decides it as a repeat under `findings.md`, *Architecture findings*. |
| 3 | low | `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`, summary of `FormatMemberOnLinesOfItsOwnAsync(Document, MemberDeclarationSyntax, Func<…>, CancellationToken)` | FC-031 | – | PR-introduced | The summary still says that the closing brace of the member's list that stands behind the member on its last line "gets a line of its own as well", with only the chain-line condition. Since `92f82694`, the brace also stays where the line on which its owner starts does not begin with a member of the owner's list. The method is not in the diff hunk, but its behavior changed through `BreakGaps` → `GetClosingBracesToSeparate`. Comment only; it cannot reach compiled behavior. | Add the owner-line condition to that sentence, or defer to `GetClosingBracesToSeparate` for when the brace moves, as the `BreakGaps` summary does. |

**Finding 2 — what goes wrong**

The refusal reads the owner's start line as it stands. A fix of the same rule on a sibling in front of the owner rewrites that line. So for the chain cells, whether the brace moves depends on the order in which the user applies the single fixes.

On `main` the brace never moved, so every order gave the same result. Here, document order, and so Fix All (`DocumentOrderFixAllProvider` decides each fix on the current document), lays out the brace. Fixing the lower diagnostic first leaves the brace behind for good.

RH5417, the issue's own rule, measured in `/tmp/aud20/r17*`:

```csharp
class C
{
    void K(
        int a) { } class D
    {
        void N() { } } }
```

- Document order, K then N (`r17doc`, 2 iterations): `void K(int a)⏎    {⏎    }⏎    class D⏎    {⏎        void N()⏎        {⏎        }⏎    }⏎}`.
- N first, then K (`r17rev1`, with K suppressed by a `#pragma`, then `r17rev2`):
  - N's fix refuses the brace, because D's line begins with `int a)`.
  - K's fix then separates D to `    class D`.
  - Final result: `        void N()⏎        {⏎        } } }`. No RH5417 diagnostic is left, so nothing prompts the user to finish the layout.

The same holds for:

- RH3202: `int K() =>⏎        1; class D⏎    {⏎        int N() => 2; } }` (`/tmp/aud20/doc`, `rev1`, `rev2`). Document order gives the full layout; N first leaves `        } } }`.
- RH5113: `int _a = 1⏎        ; class D⏎    {⏎        int _b = 2⏎            ; } }` (`r13doc`, `r13rev1`, `r13rev2`). Document order gives the full layout; `_b` first leaves `        int _b = 2; } }`.

The member rule decides the same question the other way. SHARED-FIX-007's `Why` reads: "Read on the changed member's own line instead, the condition depended on the fixes already applied … so the single fixes of chained members gave a result that depended on the order in which the user applied them … taking the line where the chain starts gives that result in any order. The maintainer decided this."

The brace bullet now reads its owner's line in exactly the way that `Why` rejects for members. SHARED-FIX-002's `Why` still claims that SHARED-FIX-007 makes every order of the single fixes give the Fix All result where the changed member's chain starts on a line that begins with a member. In all three inputs it does: N starts its line.

The normative text of SHARED-FIX-002 still holds: Fix All equals the single fixes in document order. No result fails to compile. The shape is rare. Hence medium.

**Class** (`findings.md`, *Failure classes, not instances*). The axis is what begins the owner's line, crossed with whether the chain rule (`TryGetMemberColumn` with the owner as the member) reaches a line that begins with a member.

Failing members: the owner's line begins with code of a sibling whose chain starts on a member line, and a fix of the same listed rule on that sibling separates the owner. These are:

- a wrapped initializer, expression body, or parameter list continuation (measured: RH3202, RH5417);
- a semicolon on a later line (measured: RH5113);
- by trace, the remaining chain kinds:
  - a statement or the closing brace of a sibling's body;
  - a member nested in a sibling type;
  - a sibling's verbatim-string tail;
  - a member in front that does not start the line (`2; int _b; class D`).

  Each of these fails wherever a listed fix reports that sibling (for example, RH5404 on a sibling type whose `}` shares its line with its body, or RH5408 on a multi-line auto-property).

Holding members, which are order independent because the chain rule refuses them too and no fix of a sibling gives the owner a member line:

- the tail of a multi-line comment, in either column;
- the one-line header of the type or namespace around the owner;
- a `using` directive or an assembly attribute in front of a namespace.

Also holding: every line that begins with the owner or with a member in front of it.

**Suggested change.** A refusal keyed on the owner's line as it stands cannot be order independent, because the earlier fix of a sibling rewrites that line. So refusing by this cause does not end the class. The cheap check that sibling fixes do not change is the one the member rule already makes: `TryGetMemberColumn(sourceText, root, owner, out var column)`. It would be both the gate and the column of each brace:

- it refuses the header and comment-tail cells, as now;
- it moves the chain cells, `} class D` included, to the chain line's column in every order;
- it deletes the owner-line whitespace rule. That is the second column rule of 14's architecture finding, so the change removes a statement of the rule instead of adding one.

This reverses part of row 12, whose reason ("following the chain back would be the second column rule") has it the wrong way round: the chain rule is the existing one. The alternative is to keep the refusal and state the order dependence in SHARED-FIX-007's `Why`, SHARED-FIX-002's `Why`, and the change doc as an accepted consequence. Under either option, add a test with two diagnostics of one rule on the chain shape (Fix All, and the outcome of the reverse order).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a brace moves (`GetClosingBracesToSeparate`, new owner-line condition) | The line holding `owner.SpanStart` (the `[` of the first attribute list where there is one), as it stands: its first starting token (`GetLineStartToken`), `StartsLineBehindComments`, and the members whose first token it is, against `owner.Parent` | The column it writes (`BreakGaps`, the whitespace of the same line) | Same line, same boundary | ok |
| same | same | `TryGetMemberColumn` with the owner as the member: the same check, but it follows the chain to the line where it starts | Agree where the line begins with a member or where both refuse (header, comment tail, `using`). They disagree on chain lines: refused here, a member column there | finding 2 |
| same | same | Member-rule gate on the changed member (`separatesClosingBraces`) | Independent decisions on different lines. The first refused brace ends the run, and inner braces keep their lines (spec examples 1, 2, and 4; tests). Traced: global statement in front of a top-level type (holds, as a member of the compilation unit), extension block (holds), file-scoped namespace (loop ends, unchanged) | ok |
| Extraction of `BeginsWithMemberOf` from `TryGetMemberColumn` | Identical expression; `lineStartToken` is recomputed below it for the chain step | `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` calls `TryGetMemberColumn` (lines 77 and 171) | Behavior unchanged | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| *The line begins with a member* | `rg -n "StartsLineBehindComments\|BeginsWithMemberOf" src --glob '*.cs'`: only `BlankLineCodeFixUtilities.BeginsWithMemberOf`, used by `TryGetMemberColumn` and `GetClosingBracesToSeparate` | One owner (improved: the check was inline before) |
| The column and gate of a declaration in its member list | `TryGetMemberColumn` (chain rule, for the separated member); `GetClosingBracesToSeparate` plus `BreakGaps` `braceIndentation` (owner's line as it stands, for the moved brace) | Two rules, accepted by row 11; they diverge (finding 2) |
| Separating a list's closing brace | `GetClosingBracesToSeparate` only (14's `rg` repeated; no new hit) | One owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 10 `FixKeepsTheClosingBraceOfATypeThatStartsBehind…` tests: continuation, a member that does not start the line, statement, sibling `}`, nested member, verbatim tail, comment tail in column 0 and in the member column, one-line type header, one-line namespace header | Brace and outward braces stay exactly as on `main`; the member is laid out | A brace moved, the member left unlaid, or line-ending drift | `VerifyCodeFixWithEndOfLine` (markup, iterative, Fix All, one raw application; exact text, LF and CRLF) | adequate. Expected values equal `main`'s output (16 measured on `e9b2395`; not taken from a patched copy, FC-035) |
| `FixMovesTheClosingBraceOfANestedTypeAndKeeps…OtherCode`, `…WhereTheNextOwnerStartsBehindANamespaceHeader` | Inner brace moves; the first refused brace and the braces outward from it stay | An outer brace moved, or the inner brace left | same | adequate. Covers "the first refusal ends the run" on both sides (FC-003) |
| `FixGivesTheClosingBraceOfATypeBehindAMemberThatStartsItsLineALineOfItsOwn`, `…BehindACommentThatStartsItsLine…` | Holding neighbours: the brace moves to column 4 | Refused, or wrong column | same | adequate. Holding side of the token test and of the comment test |
| Missing | Two diagnostics of one rule on the chain shape, the single fixes in either order and Fix All | — | — | part of finding 2. No test pins the order behavior either way |

Visible output (check 10): every new expected value is either `main`'s output (the refused cells) or a moving cell that 14 already audited with the same output. Neither changes a result relative to `main`. The two cells that row 12 newly refuses (`} class D`, comment tail in the member column) return to `main`'s output. No rule page changed.

### Failure classes dismissed

See *Whole pass*.

### Architecture findings

Finding 2 repeats #1's class. It is the same decision (whether, and at which column, a declaration's own line places it in its member list) failing between the same components: `GetClosingBracesToSeparate`/`BreakGaps` for the brace and `TryGetMemberColumn` for the member. The input differs: this time the order of single fixes, not the column of one fix. The places that state the two rules are SHARED-FIX-007 (*Where the separated code starts* and *The line begins with a member*, chain-followed, against *The closing brace of the list*, "not followed to an earlier line"). The inputs are under finding 2. `findings.md`, *Change the structure in this run*, may apply: the refusal by the owner's line cannot remove the order dependence, and reusing `TryGetMemberColumn` stays within the component the run changes and reduces production lines. The lead decides.

### Hints

- In every refused result (the shape `main` already gives), RH5404 reports the type whose `}` now shares its line with the body's last `}`. This is pre-existing on `main` and unchanged by the run; it is not FC-007 for this change, because the fix does not edit those braces.

### Follow-up candidates

_None._

## Whole pass

### Failure classes dismissed

- FC-001, FC-002: the new condition inspects the owner's start line, and the column uses the same line (*Guard scope*). The qualifier "as it stands" is explicit in code and spec.
- FC-003: both sides are tested for each cause kind and for the outward run.
- FC-004, FC-019, FC-020, FC-021: no gap handling changed. The refusal only removes edits. A directive cannot stand on the owner's line in front of the owner.
- FC-005: not applicable.
- FC-006: every `apply-fix` result in `/tmp/aud20` compiled (0 invalid-result).
- FC-007: one iteration per diagnostic in every fixture; for RH5404 on refused results, see *Hints*.
- FC-008: `DocumentOrderFixAllProvider` re-runs the provider on the current document for each diagnostic, so the new condition is decided on the code the earlier fixes produce (SHARED-FIX-002 normative text holds). The order effect is finding 2.
- FC-009: a refused brace still leaves the member's own edit, so every offered fix changes the document.
- FC-010 to FC-012, FC-028, FC-029, FC-038 to FC-043: no formatter phase, entry point, or declared shape touched. FC-040 traced: `/** c */` in front of the owner is a comment trivia (`IsCommentTrivia` includes documentation trivia) in every documentation mode, so the owner line check answers alike.
- FC-013: refused results equal `main`'s. Formatting them completes the layout, as on `main`.
- FC-014, FC-018, FC-036: no rule, no rename.
- FC-015, FC-044: finding 2.
- FC-016: the condition sits on the shared path for every listed fix. The per-caller representatives from 05 still pass (full run on `92f82694`).
- FC-017: exact text, LF and CRLF, plus a raw application.
- FC-022, FC-023: a verbatim string only as the owner-line cell (tested). No literal or identifier edited.
- FC-024 to FC-027: owner kinds unchanged from 14. Outward nesting tested on both sides.
- FC-030: the refusal narrows edits.
- FC-031: finding 3. `GetClosingBracesToSeparate`, `BeginsWithMemberOf`, `TryGetMemberColumn`, and `BreakGaps` describe the new code. No `TODO`, commented-out code, or tracker number in the diff's source.
- FC-032: no code change after the full run on `92f82694`.
- FC-033 to FC-035: expected values from `main` and the spec examples. The issue's shape is still tested.
- FC-037: not applicable.
- FC-045: not applicable.
- FC-046: one extra line lookup per brace, linear in nesting depth.

### Other checks

- Check 9 (scope): `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed`. No edit outside the two issues.
- Check 11 (cost of special cases): the refusal adds one condition and extracts an existing check. No special case grows. Finding 2's suggested option deletes a rule rather than adding one.
- The only file I changed in the repository is this handover.
