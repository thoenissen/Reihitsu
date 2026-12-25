Role: auditor
Commit: dfaef9ccd5c2a101d3e2c5237cb68dfb0a4a6a3c
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of dfaef9c against `origin/main` 738d9ca. The checkout is that head, the remote's `main` is that SHA (read at the start and at the end), it is merged, and `scripts/lane-check.sh behavior-change` confirms the lane. "Own-line" below means a comment on a line without code, which RH5104 does not report.

Run for this audit, all outside the repository: `apply-fix.sh RH5104` on 27 fixtures (LF and CRLF); a throwaway program that registers and applies every single fix and every Fix All on dense files with comments and compares the lines itself; the same program for the cost of a Fix All; and mutation runs in a clone, now deleted. No whole suite was run.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.TryFindTargetLine`; RH5104-007, second paragraph | FC-002, FC-004 | – | same requirement (18A) | The RH5104 fix puts a comment above another member when the code it stands behind is not itself a member. See *Finding 1* | Withhold when the target line is not the comment's line and starts with code outside the member that holds the comment; widen the sentence of RH5104-007 to that cause. Decision 12 (a statement behind a statement of the same member) stays offered |
| 2 | medium | the same file, `TryFindTargetLine` and `WouldPassCommentOrDirective` | FC-002, FC-003 | – | same requirement (RH5104-007) | The RH5104 fix is withheld for a wrapped declaration whose documentation comment stands on the declaration's first line, although RH5104-007 lets that comment count only on the reported comment's own line. `main` offers a fix there. See *Finding 2* | Add the documentation in front of the declaration that starts the target line to `documentationSpans`; or, as the class is rare, state the refusal in RH5104-007 |
| 3 | medium | `ReihitsuCodeFixProviderBase.GetDiagnosticsWithoutCommentLineChangeAsync` | FC-046 | – | PR-introduced | One reported comment anywhere in a file makes a joint Fix All quadratic in the number of diagnostics, where it was linear. Decision 14 accepted "up to about three times as long", which does not hold for these. See *Finding 3* | Apply the joint fix once and return it when it changes no such line; compare diagnostic by diagnostic only otherwise. Or accept the measured cost and correct decision 14 |
| 4 | medium | tests of RH3002, RH3101, RH3104 to RH3107, the attribute-list shape rules, RH5011, RH5030, RH5403, RH3208 | FC-017, FC-016 | – | PR-introduced | These fixes keep their own comment guard, and it still protects own-line comments, but no test fails any more when the guard is removed: every comment in their no-fix tests shares a line with code, so SHARED-FIX-017 alone satisfies them. See *Finding 4* | One no-fix test per guard with a comment that does not count: own-line, or inside a multi-line interpolated string where only that reaches the guard |

### Finding 1

```csharp
class C
{
    // about a
    /// <summary>a</summary>
    int _a; int _x =
        1, // d
        _y = 2;
}
```

The fix gives

```csharp
class C
{
    // about a
    // d
    /// <summary>a</summary>
    int _a; int _x =
        1,
        _y = 2;
}
```

`// d`, a remark on `_x`, now stands above the documentation of `_a`. On `main` it goes above `1,`. Answer 18A and entry 12 of the change doc list "would stand with another member" as a cause without a fix. The guard asks only when the code in front of the comment is a `MemberDeclarationSyntax`, and RH5104-007 has the same narrow wording.

The class: the kind of code in front of the comment, when that code starts on a line that another member starts. LF and CRLF alike.

| Code in front of the comment | Input | Result |
|---|---|---|
| declarator | `int _x; int _y =` / `1, // c` | fails |
| parameter | `int _a; void M(int x =` / `1, // c` | fails; with documentation and `[Obsolete]` above `_a`, the comment goes above both |
| attribute list of the parameter | `int _a; void M([X]` / `int b, // c` | fails |
| statement in a body | `int _a; void M() { _a =` / `1; // c` | fails |
| local function with an attribute list | `int _a; void M() { [Obsolete]` / `void L() { } // c` | fails |
| accessor | `int _b; int P { get` / `=> _b; // c` | fails |
| switch arm | `int _a; int N(int a) => a switch { 1 =>` / `2, // c` | fails |
| initializer element | `int _a; int[] _b = { 1 +` / `1, // c` | fails |
| attribute list of a member | `int _a; [Obsolete(` / `"x")] // c` / `void M() { }` | fails, also against the present words of RH5104-007 ("its attribute lists … starts there") |
| the header of the type itself | `class C { void M(int a) { a =` / `1; // c` | fails: the comment leaves the class |
| member, enum member, base list, member with attributes or documentation | as in the tests | holds, no fix |
| statement or local function behind a statement of the same member | decision 12 | holds, offered |

The other side of the same condition: `GlobalStatementSyntax` is a `MemberDeclarationSyntax`, so for the top-level block `int a = 1; { a++;` / `a++; } // c` no fix is offered, while the same code inside a method gets one. Asking which member holds the comment covers this as well.

### Finding 2

```csharp
class C
{
    /** d */ int _b =
        1; // c
}
```

No fix is offered. With `/** d */` on a line of its own above, or with the documentation ending on the declaration's line, the fix is offered. No cause of entry 12 applies: above a member, the comment belongs above its documentation (9A).

Failing members (LF and CRLF): a field; `/** d */ [Obsolete]` / `int _b; // c`; a method, `/** e */ void N(int a,` / `int b) { } // c`; a parameter in such a header; a base list, `/** f */ class D` / `: C // c`; an enum member. Holding: documentation that starts on an earlier line; and `/** d */ void M(int a, // c`, where the documentation stands on the comment's own line and counts.

Medium and not high, because the only effect is a missing fix on a rare shape.

### Finding 3

Seconds for one Fix All, Release, single runs; the 1600 rows ran next to another process.

| Fix All | Diagnostics | No reported comment | One comment on a line no fix changes |
|---|---|---|---|
| RH3002 | 400 / 1600 | 0.04 / 0.05 | 0.86 / 2.90 |
| RH5518 | 400 / 1600 | 0.13 / 0.13 | 0.71 / 9.47 |
| RH7310 | 400 / 1600 | 0.01 / 0.01 | 1.26 / 12.34 |
| RH8205 | 400 / 1600 | 0.01 / 0.03 | 0.33 / 2.16 |
| RH7101 (applies one by one already) | 400 | 2.71 | 1.91 |
| RH5103 (batch) | 400 | 2.48 | 3.48 |

The members are the providers that call `CreateFixAllProvider`: RH3002, RH7303, RH7310, RH8205, and the attribute-list shape rules; RH7303 was not measured. RH7101, the batch, document-order, and casing Fix Alls already cost one application per diagnostic and hold. `CommentOnChangedLineCheckCostTests` bounds only one registration, and `06-test-implementer.md` says that a Fix All is not measured. At 100 diagnostics the check costs about 0.1 s. For RH7303, RH7310, and RH8205 the check can never withhold anything, by `06-test-implementer.md`: they edit only lines RH5104 reports no comment on.

### Finding 4

With the comment part of each guard removed and its directive part kept, the test classes of these rules pass:

| Guard | Requirement | Own fix on an own-line comment without the guard |
|---|---|---|
| RH3002 `IsFixable` | RH3002-009 | `return (` / `// inside` / `a);` becomes `return a;`, the comment is deleted |
| RH3101, RH3105 | comment around the dot | `this` / `// dot` / `._a = 1;` becomes `_a = 1;`, deleted |
| RH3104 | comment in the argument list | `new int(` / `// ctor` / `);` becomes `default(int);`, deleted |
| RH3106, RH3107 (`EmptyParenthesesCodeFixProviderBase`; only RH3106 run on the fixture) | SHARED-PARENS | `delegate (` / `// empty` / `)` becomes `delegate`, deleted |
| `TargetAttributeListShapeCodeFixProviderBase`, split | SHARED-ATTR-019 | `[Obsolete,` / `// between` / `ThreadStatic]` is split, deleted |
| RH5011, RH5030 | RH5011-006, RH5030-003 | offered in a multi-line interpolated string, the only place that reaches them |
| RH5403, RH3208, comment in front of the label anchor | comment on the label's line | RH5403 offered in a multi-line interpolated string; RH3208 has the same guard and was not run there |

SHARED-FIX-017 does not catch an own-line comment, so a later regression of these guards would delete user comments with every test green. With SHARED-FIX-017 switched off as well, the existing tests fail (for example `RH3002 VerifyCommentInsideTheParenthesesWithholdsTheCodeFix`, `RH3105 CommentBehindTheDotIsReportedWithoutACodeFix`), so they did isolate the guards on `main`. The code itself is right today: all of these fixes are withheld on the fixtures.

Guards that a test still pins, mutated the same way: RH2005, RH3004, RH3005, RH3102, RH3103, RH5101, RH5102, RH5105 to RH5109, RH5115, RH5116, RH5307, RH5412, RH6006, RH6013, RH6018 to RH6020, RH6022, RH7004, RH7105, RH7106. For RH5113, neither showed: no test fails, and its fix stays withheld on an own-line comment for another reason. Guards outside these sites were not mutated; `06-test-implementer.md`, *Not covered*, names the same gap in general, and no decision answers it.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which comments count | every token's comments of the tree with parsed documentation | RH5104 analyzer, the same `GetReportedCommentSpans` | same code | ok |
| Whether a fix changes a comment's line | lines between the first and last difference, widened to whole comment blocks | an independent line count over 78 pairs of a rule and one of two dense files | no fix offered that changes such a line, none withheld that leaves them, single and Fix All | ok |
| Withheld in Fix All | the diagnostic's own fix | `RegisterCodeFixesAsync` | agree; every joint provider registers one action per diagnostic | ok |
| Casing Fix All | own rename in the diagnostic's document | the same comparison | agree | ok |
| Target line starts behind other code | only when the found code is a member | "another member" in 18A | narrower | finding 1 |
| Documentation that does not count | spans of declarations whose parts start above the line | RH5104-007 | misses documentation on the target line itself | finding 2 |
| Comment would pass a comment or a directive | target line to comment | RH5104-007 | agree, apart from finding 2 | ok |
| Comment would become documentation | first token of the target line | `DocumentingCommentUtilities`, shared with the analyzer | agree | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comments RH5104 reports | `RH5104CommentsMustBeOnTheirOwnLineAnalyzer`; read by `CommentLineUtilities` | one owner |
| Which fixes are excepted | `IsWithheldForCommentsOnChangedLines`, overridden by RH3201, RH5104, RH5601, RH6025, RH8401 | matches 6A |
| Whether a fix may be offered | `ReihitsuCodeFixProviderBase`; read by the casing base | one owner; no provider derives from `CodeFixProvider` directly |
| Which comment documents a declaration | `DocumentingCommentUtilities` | one owner |
| Where the RH5104 fix puts a comment | the RH5104 fix, RH5104-010 | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOfferedWhereTheMemberStartsBehindAnotherMember` | 18A, another member | a fix for code inside such a member | `VerifyNoCodeFixIsOffered` | too narrow: only whole members (finding 1) |
| The other RH5104 placement tests | RH5104-010 per kind of code | another line | exact result, LF and CRLF | adequate, except documentation on the target line (finding 2) |
| SHARED-FIX-017 tests of RH5103, RH3202, RH4109, RH5002, RH5023 | each bullet, both sides | a fix offered or withheld | exact result or no fix | adequate |
| Casing group tests of RH4107 and RH4103 | SHARED-CASING-010 | a member of the group renamed | `Verify` with the Fix All result | adequate |
| `CommentOnChangedLineCheckCostTests` | linear cost of one registration | ratio above 16 | ratio, LF and CRLF | adequate for one registration, none for a Fix All (finding 3) |
| Unchanged no-fix tests of the rules in finding 4 | the rule's own comment guard | the guard removed | `VerifyNoCodeFixIsOffered` | weaker than before the change (finding 4) |

The changed expected values were checked by pattern and by samples, not one by one over the 458 changed methods: they follow from 1A, 2A, 4A, 11A, and 8C to 18A or a recorded decision. No undecided output was found; finding 1 is an output that 18A decides the other way.

## Failure classes dismissed

- FC-001, FC-044 — the changed lines are read from the fix's result, not predicted.
- FC-005, FC-019, FC-020, FC-021 — a directive between the target line and the comment withholds the RH5104 fix; run with `#if`, `#pragma`, and `#region`.
- FC-006, FC-022 to FC-025, FC-036, FC-045 — the change writes no code; the RH5104 fix moves a comment only, and literals are covered by RH5104-006 and its tests.
- FC-007, FC-008, FC-009, FC-018 — every moved comment stops being reported; no fix that changes nothing was found; the casing Fix All still renames through the Renamer.
- FC-010 to FC-014, FC-028, FC-029, FC-030, FC-038 to FC-043 — no formatter code and no shape changes. FC-040 is retired.
- FC-015 — see *Policy ownership*.
- FC-026 — two equal lines are counted, with the exception SHARED-FIX-017 states.
- FC-027 — the parents and nestings of the RH5104 fix were run; the failing members are in findings 1 and 2.
- FC-031 — the changed summaries and comments describe the new code; no `TODO` and no reference to a tracker number in the source.
- FC-032 to FC-035, FC-037 — results were gathered on this tree; the handovers state that no expected value comes from the prototype; no text-only claim is made.
- Class matrices: *Trivia in a gap* and *Documentation-comment ownership* apply to the RH5104 fix and were run; *Cost on the analyzer path* fails in finding 3; the others match no edit of the change.

Check 9 (scope) and check 11 (cost of special cases): nothing found.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
