Role: skeptic
Commit: 06b39d9
Verdict: proceed

The requirements hold. Two wording corrections are needed before the test implementer starts (S1, S2 under *Internal choices*); neither puts an output in question.

## Premise

Real, and reachable. The analyzers run on every indexer declaration; `ReihitsuFormatter`'s node-level entry point is reached through the five code fixes, and the CLI and whole-document formatting reach the formatter side.

- **The gap exists.** RH5105, RH5106, RH5107, RH5108, and RH5109 register for `SyntaxKind.ParameterList` only, and their code fixes cast to `ParameterListSyntax`; an indexer's list is a `BracketedParameterListSyntax`. `scripts/apply-fix.sh --diagnostics-only` for each of the five rules on the first example of SHARED-JOIN-004, plus an extension-block indexer: `no-diagnostic`.
- **It is the rules' own gap under P11** — a parameter list, the construct the rules name — not a new-rule candidate.
- **The issue's text is outdated in two points.** Its "Before" (one parameter per line) no longer holds since FMT-BREAK-058, as its comment says. Its only input, `int this[int a⏎, int b] => a;`, has an expression body, so under answer 2A it stays unreported by RH5106 and RH5107; RH5419 reports it. The PR has to say so. The question the issue asks is answered, so its purpose is met.
- **RH5419 covers what the exception leaves out.** Seven expression-bodied indexers — the five misplaced-token shapes, a list with a comment and an `#if` pair, and a parameter that spans lines — give seven RH5419 diagnostics and none of the five rules'. Each shape the five rules report puts the `[` and the `]` on different lines or a line break in front of the `[`, which are RH5419-001's conditions.
- **Severity.** Low: `src/` holds no indexer declaration (`rg`), and formatting the file already corrects every such list.

## Mechanism and candidates

_N/A._ Behavior change, not a bug.

## Breaking inputs

### What was run

`scripts/format.sh`, `scripts/apply-fix.sh`, and `scripts/compile-fixture.sh` cannot run the fixes' formatter call on an indexer's list, because the fixes do not take it yet. For that one fact, a scratch program outside the repository called the existing entry point the five fixes call (`FormatNodeInDocumentAsync` with the parameters as parts, the lines above parts kept, no line limit) on the `BracketedParameterListSyntax`, without changing any production code. Its results are facts about the formatter on `main`, not about an implementation.

**SHARED-JOIN-005 is what the formatter's layout-only mode already gives.** For every row, LF and CRLF gave the same text, a second application changed nothing, and formatting the result as a document gave the same text as formatting the input. All rows apart from the function pointer were compiled.

| Parameter `b` in `int this[int a, …] { get; set; }`, `⏎` a line break | Result of the layout |
|---|---|
| `byte b = byte⏎.MaxValue`; `(int X,⏎int Y) b`; `int[⏎] b`; `params⏎int[] b`; `int⏎? b`; `int⏎b = 1`; `Dictionary<int,⏎int> b`; `delegate*<int,⏎int> b`; `int b = default(⏎int)`; `int b = -⏎1`; `int b = (⏎1)`; `string b = nameof(⏎K3)`; `[A]⏎int b` | one line |
| `[A]⏎[B]⏎int b` | one line, `[A] [B] int b`; document formatting then writes `[A, B]`, which is inside a parameter |
| `int b = 1 +⏎2`; `string b = "a"⏎+ "b"`; `bool b = true ? true :⏎false`; `[A,⏎B] int b`; a raw string literal; a verbatim string over two lines | one parameter per line, `]` behind the last |
| `int b = 1 +⏎2,⏎⏎int c = 0` | one parameter per line; the blank line stays |
| `int a⏎, int b,⏎⏎int c` | one line; the blank line goes |
| `int a⏎, int b = 1 +⏎2` with `2` in column 0 (left of the declaration) | one parameter per line; `b` laid out by the formatter (`= 1⏎+ 2`), as FMT-PIPE-035 states |

The `[` on its own line, for the fixes that do not move it (RH5106 to RH5109):

```csharp
interface Q0
{
    int this
        [int a
        , int b] { get; set; }
}
```

gives `int this⏎        [int a, int b] { get; set; }`: the list on one line, the `[` where it was. RH5105 still reports it, as for a method. This follows from SHARED-JOIN-005 as written.

**Lists the formatter keeps on several lines leave no diagnostic behind (FC-013, SHARED-DIAG-010).** `scripts/format.sh --force` on the input below, twice; the second run changed nothing:

```csharp
using System;

class A : Attribute;

interface I
{
    int this[int a
             , int b, // second
             int c] { get; set; }

    int this[long a, // first
             long b
        ] { get; set; }

    int this
        [short a, /* second */ short b] { get; set; }

    int this[
        byte a, /* second */ byte b] { get; set; }

    int this[uint a, uint b, // second
             uint c] { get; set; }

    int this[sbyte a, sbyte b
#if DEBUG
#endif
             ] { get; set; }

    int this[ushort a, ushort b,
#pragma warning disable CS0168
             ushort c] { get; set; }

    int this[
        // lead
        ulong a, ulong b] { get; set; }

    int this[char a /* a */, char b,
             char c] { get; set; }

    int this[
        [A]
        /* c */ decimal a, decimal b] { get; set; }

    int this[float a, float b /* x */
        ] { get; set; }
}
```

The formatted lists, rewritten as method lists: all five rules `no-diagnostic`. The unformatted lists, rewritten as method lists: no rule offers a fix (`no-fix-offered`, LF and CRLF), as SHARED-JOIN-004 carries over.

**Width.** A joined indexer list of 200 columns stays on one line under `scripts/format.sh` (FMT-BREAK-083: an indexer's list is no break point), so the fix's one line is the formatter's also above the maximum line length, and no wrap undoes it (FC-012).

No failing member was found.

### Failure classes that reach the change

FC-003, FC-004, FC-005, FC-007, FC-008, FC-010, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-027, FC-031, FC-043. FC-046 is not reached by a new walk; `ParameterListLayoutCodeFixCostTests` pins the cost of the fixes for a method's list.

### Candidate inputs for the test implementer

No existing test pins any of them for an indexer unless named. Every one is an indexer without an expression body unless stated.

*Reported and not reported*

1. The examples of SHARED-JOIN-004, each with all five rules, not only the one it marks.
2. The boundary of the exception: the same wrapped list with `{ get; set; }`, with `{ get => a; }`, with a block-bodied accessor, and with `=> a`. `ListsWithoutAParameterInParenthesesAreNotReported` pins the last for RH5108 only; its documentation comment becomes wrong (FC-031), as the spec author notes.
3. *Parents of the handled node.* A `BracketedParameterListSyntax` has one parent kind, the indexer declaration (FMT-BREAK-058), so the axis is the indexer's container and form: class, struct, record, interface, extension block; abstract; explicit interface implementation (`int I.this[…]`); a partial indexer whose declaring part has accessors and whose implementing part has an expression body (the first reported by RH5107, the second by RH5419 only).
4. *Trivia in a gap*, for each gap a rule judges — `this`/`[`, `[`/first parameter, parameter/comma, last parameter/`]` — a `//` comment, a `/* */` and a `/** */` comment on the line and on a line of its own, an `#if` pair with and without disabled text, a `#pragma`: not reported by the rule that judges the gap (SHARED-JOIN-001). RH5109 reports across a directive (RH5109-004).
5. One parameter: RH5108 and RH5106 on `[⏎int a]` and `[int a⏎]`; RH5107 and RH5109 silent.
6. A file with a syntax error elsewhere: RH5105 and RH5106 silent (SHARED-JOIN-002), RH5107 to RH5109 report and offer no fix. An indexer without parameters (`int this[⏎] { get => 1; }`) does not compile (CS1551), but that is no syntax error: `apply-fix.sh` analyzes the file instead of answering `parse-error`, and `scripts/format.sh` joins the `]` onto the line of the `[`. The "list without parameters" clause of RH5106-001 therefore reaches an indexer too, through SHARED-JOIN-004, and RH5106 reports its `]` as it does for a method.

*Fixes*, LF and CRLF, each with a second application

7. The examples of SHARED-JOIN-005, and one row of each group of the table above: a line break the join removes, one it keeps, a raw string, a verbatim string, a blank line in both layouts.
8. `[` on its own line together with a second mistake (`Q0` above): the RH5107 fix alone, and the RH5105 fix alone.
9. All of RH5105 to RH5108 on one list (`this⏎[⏎int a⏎, int b⏎]`): each fix alone; Fix All with two reported indexers in one document, and with two commas in one list (FC-008).
10. A comment or directive in every position RH5108-004 names withholds each of the five fixes; a comment behind the `]` and one in front of the declaration keep it.
11. RH5105-005 also where the join would remove the line break: `this⏎[byte a, byte b = byte⏎.MaxValue]` is reported and not fixed. The method twin gives `no-fix-offered` today:

```csharp
interface H
{
    void A
        (byte a, byte b = byte
             .MaxValue);
}
```

*Not derived again:* the texts of answer 4A. `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `CodeFixResourcesTests` pin them.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5105 to RH5109 analyzers | Must change: also check the list of an indexer without an expression body |
| RH5105 to RH5109 code fixes, Fix All | Must change: take the bracketed list; the layout stays the formatter's |
| RH5419 analyzer and fix | Must stay |
| Formatter, all phases and entry points | Must stay: the layout-only mode already gives SHARED-JOIN-005 |
| `Reihitsu.Core` | Not involved: the joins' trivia checks take tokens or nodes of any kind |
| RH5035 | Must stay: already reports comments in an indexer's list |
| Rule pages, resources, package README | Changed in the spec diff; S1 is open |
| Tests | Must change; `RequirementCoverageTests` fails until SHARED-JOIN-004 and SHARED-JOIN-005 are tagged (1 failed, 366 passed) — expected at this stage |
| CLI, Playground | Not involved, apart from the texts they show |

## Refuse option

The refuse option is question 1's option C: nothing is reported. It costs nothing and leaves lists unreported that formatting corrects anyway. The input class is rare (no indexer in `src/`). The requested change needs no formatter code, no new rule, and no machinery: the same syntactic checks on a second list type. The maintainer saw that option and chose 1A, so it is closed.

Reporting without a fix would be smaller, but 1A decides that the fixes are offered, and the formatter already produces their result, so it would give away safe ground.

Declaring a shape unsupported — a comment, a directive, or disabled text between an indexer's `[` and `]` — is not an open option: the maintainer decided against it (`sdd/changes/2026-12/indexer-parameter-list-join.md`, *A comment, a directive, or disabled text inside the list is not declared unsupported*), and it would delete nothing here, because the guard of the five fixes serves a method's list as well.

## Output questions

_None._ Every visible result found is decided by answers 1A to 4A or by an unchanged requirement those answers carry over.

## Internal choices

- **S1 — The rule pages say more than the fix does.** *How to fix it* of RH5105, RH5106, RH5107, RH5108, and RH5109 ends with "For an indexer, the code fix puts the whole list on one line." That is false for a list with a parameter that spans lines, where answer 3A, SHARED-JOIN-005, and entry 2 of the change doc give one parameter per line. Entry 4 of the change doc repeats it. Recommendation: the spec author adds the exception to the five pages and to entry 4, for example "unless a parameter spans several lines". Nothing visible is in question: the output is decided, only its description is wrong.
- **S2 — The change doc leaves out one withheld fix.** Under *Visible output changes*, only a comment is named as withholding a fix; SHARED-JOIN-005's last example and RH5105-005 also withhold the RH5105 fix where a parameter spans lines from the line of the `[`, also where that line break is one the formatter joins (candidate 11). Recommendation: one more entry. 1A and SHARED-JOIN-004 decide it ("as for a method"), and the class is rare.
- **The change doc should say that the issue's own example stays unreported by RH5106 and RH5107**, with RH5419 as the reason; *Decisions* implies it without naming the input. Recommendation: put it in the PR text; the change doc may stay.
- **Boundaries stated as a list (question 12):** none. SHARED-JOIN-004 is stated by its cause, an indexer without an expression body, and the kept-on-several-lines cases are FMT-BREAK-058's two conditions.
- **One owner for "which indexer lists are checked".** Five analyzers need the same answer; a copy in each would be FC-015. `ParameterListParentPolicy` already answers the like question for RH5105 and RH5106. Recommendation: one shared check.

## Issue goals

- "RH5106 and RH5107 also check the list" — widened to five rules by 1A; reporting the closing bracket but not the opening one would have been inconsistent. Visible, decided.
- "reported like the same shape in a method's parameter list" for the issue's own input — dropped by 2A. Visible, decided.
- "the fix gives the formatter's layout" — kept; that layout is one line now.

## Architecture findings

_None._ SHARED-JOIN-005 states an outcome the formatter's layout-only mode produces. It is a prediction only if a fix decides by itself whether the list goes on one line; no requirement asks for that.

## Follow-up candidates

_None_ new. The deferred cleanup `squad/deferred/parameter-list-parent-policy-names-every-owner.md` concerns `ParameterListParentPolicy`, which this run touches; the lead may take it as an adjacent fix (`squad/findings.md`, *Scope*).
