Role: skeptic
Commit: d9e715b
Verdict: proceed

## Premise

Real. It reproduces, and callers reach it: the CLI and whole-document formatting through the region phase (`RegionNamingRewriter.Rewrite`), and the region rules through `RegionDirectiveUtilities.GetRegionDescription`. The output drops text the author wrote, against FMT-REGION-007 and FMT-REGION-008.

Command: `scripts/format.sh <dir> --force`, 39 fixtures plus one CRLF fixture; a second pass over the 39 changed nothing, so the loss is stable. The form of every fixture:

```csharp
class C
{
    #region // Fields of the type

    private int _a;

    #endregion // Fields of the type
}
```

gives `#region` and `#endregion // Fields of the type`, with LF and with CRLF, and the same inside `#if false`.

Analyzers read the same empty description. `scripts/apply-fix.sh RH7301` on this input: reported, `no-fix-offered`. The pair `#region // Fields` / `#endregion // // Fields`, which agrees under SHARED-REGDESC-001, is reported by RH7301 today (a false report).

The specs are not wrong: SHARED-REGDESC-001 says in words that a `//` in front of a `#region` description is part of it, and FMT-REGION-008 defines the description as the text behind the keyword. `#endregion // // Fields of the type` follows from FMT-REGION-002 and from RH7301-004 (the fix copies the description). The other candidate, `#endregion // Fields of the type`, would be reported by RH7301.

Severity: a bug that deletes text, in a rare shape. No file of `src/` or `thoenissen/Scruffy` holds a `#region` whose text starts with `//` (searched with `rg`).

No fix, cause, or hoped-for verdict was in my prompt beyond the issue itself.

## Mechanism and candidates

Mechanism: `GetRegionDescription` returns text only when the compiler gives the text behind `region` as a `PreprocessingMessageTrivia` in front of the end-of-directive token; the text fails exactly when its first characters after the whitespace are `//`, because the compiler then gives the whole rest of the line as a `SingleLineCommentTrivia` in the **trailing trivia of the `region` keyword**, and the end-of-directive token has no leading trivia.

Deciding type: the trivia the Roslyn lexer makes behind the keyword. Dumped with a throwaway program for 35 texts, active and inactive, documentation modes `Parse` and `None`; all four gave the same result.

| Text behind `region` | Compiler gives | Read today |
|---|---|---|
| ` // a`, `//a`, ` //a`, ` ///a`, ` ////`, ` //`, ` // a /* b */`, tab or U+00A0 or U+3000 in front of `//` | comment in the keyword's trailing trivia | empty — **fails** |
| ` /* a */`, ` /** a */`, ` /* a` | message | `/* a */` … — holds |
| ` a // b`, ` "a // b"`, ` / a`, ` @x`, ` - a` | message | whole text — holds |
| none, whitespace only | whitespace or nothing | empty — holds |
| ` <U+FEFF>Name`, `<U+001A>Name` | whitespace trivia, then message | `Name` — holds, see *Internal choices* |

## Breaking inputs

Failure classes: FC-002, FC-003 (boundary: the `//` first or later in the text), FC-010, FC-013, FC-015 and FC-016 (several readers of one text), FC-031 (summaries of `GetRegionDescription`), FC-034. No matrix of *Matrices for every change* applies: no token is removed, no gap is joined, and the change adds no walk.

Formatter, every member through `scripts/format.sh`. "Required" follows from FMT-REGION-002, -007, -008. Existing test for all failing members: none found.

| Input lines | Today | Required |
|---|---|---|
| `#region // Fields of the type` / `#endregion // Fields of the type` | `#region` / unchanged | unchanged / `#endregion // // Fields of the type` |
| the same in `#if false` | the same failure | the same |
| `#region // Fields` / `#endregion` | `#region` / `#endregion` | `#region // Fields` / `#endregion // // Fields` |
| `#region // Fields` / `#endregion // // Fields` | `#region` / unchanged | unchanged |
| `#region//Fields` / `#endregion //Fields` | `#region` / unchanged | `#region //Fields` / `#endregion // //Fields` |
| `# region    // Fields···` / `#  endregion` (`···` = trailing spaces) | `#region` / `#endregion` | `#region // Fields` / `#endregion // // Fields` |
| `#region→// Fi→elds→` / `#endregion` (`→` = tab) | `#region` / `#endregion` | `#region // Fi    elds` / `#endregion // // Fi    elds` |
| `#region //` / `#endregion // Stale` | `#region` / unchanged | `#region //` / `#endregion // //` |
| `#region //// Fields` / `#endregion` | `#region` / `#endregion` | `#region //// Fields` / `#endregion // //// Fields` |
| `#region /// <c>x</c>` / `#endregion /// <c>x</c>` | `#region` / unchanged | `#region /// <c>x</c>` / `#endregion // /// <c>x</c>` |
| nested `#region // Outer`, `#region // Inner`, two bare `#endregion` | all four bare | both kept; `#endregion // // Inner`, `#endregion // // Outer` |

Boundary members that hold today and must stay: `#region /* Fields */` and `#region /** Fields */` (`#endregion // /* Fields */`), and `#region Fields // more` (`#endregion // Fields // more`). No existing test was found for these `#region` forms; `RegionLineFormTests` pins the `#endregion` forms (`BlockCommentBehindEndRegionOfUndescribedRegionIsKeptWithOneSpace`, `TextDirectlyBehindEndRegionOfUndescribedRegionGetsOneSpace`) and the bare region.

The two cells that matter most are the issue's input (active and inactive) and the pair already in its final form; one test each for the missing space, the wide and tab form, `//` alone, and the boundary `Fields // more` is enough for the rest.

Rules that read the description, each with what the unchanged specs demand; none of these inputs has an existing test:

| Rule | Input | Today | Required |
|---|---|---|---|
| RH7301 | `#region // Fields` / `#endregion // // Fields` | reported | not reported (SHARED-REGDESC-001) |
| RH7301 | `#region // Fields` / `#endregion // Fields` | reported, no fix | reported; the fix writes `#endregion // // Fields` (RH7301-004) |
| RH7301 | `#region // Fields` / `#endregion` | not reported | reported, same fix |
| RH7306 | `#region // IDisposable implementation` / `#endregion // // IDisposable implementation` | only the `#endregion` | both; the fix removes the word on both lines |
| RH7306 | `#region // Implementation` / `#endregion // Implementation` | only the `#endregion`, no fix | both, no fix (RH7306-004: the partner is the word alone) |
| RH7308 | `#region // Methods` around `private int _a;` | not reported | `_a` reported: RH7308-002 splits at `/`, so `// Methods` is a recognized label. `#region / Methods` is already reported today with "The standard region '/ Methods' should contain only method declarations." |
| RH7311 | two regions `#region // Fields` in one type | not reported | the second one reported (RH7311-001) |
| RH7302 | `#region // fields` | not reported | not reported: the first character is `/` |
| RH7307 | `#region // Members` | not reported | not reported: the description is `// Members` |
| RH7309, RH74## | `#region // B` in a class derived from `B` | no matching name | unchanged: `// B` is not the name `B` |

RH7301 is the reader to pin; RH7306, RH7308, and RH7311 are the ones whose diagnostics change, so one test each is justified.

FC-013: the required outputs (`// Fields`, `//Fields`, `/// <c>x</c>`, `//`) raise nothing from the comment and region rules I ran on them (RH5020, RH5601, RH8302–RH8309, RH8401, and others), except RH3201 on `#region //`; that is a content rule (see *Follow-up candidates*). RH7301 reports them today and will not once the description is read.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core`, `RegionDirectiveUtilities.GetRegionDescription` | must change; its summary too if it states the source of the text |
| Formatter, `RegionNamingRewriter` | must stay: `BuildRegionTrivia` already clears the keyword's trailing trivia and writes the description it is given |
| Tab replacement and cleanup phases | must stay: both already handle the comment form; cleanup skips region lines |
| Analyzers RH7301, RH7306, RH7308, RH7311 | no code change; results change through the shared method |
| Analyzers RH7302, RH7307, RH7309, RH74## | results stay |
| Code fix and Fix All of RH7301 | no code change; now offered for the shape |
| Code fix of RH7306 | must stay; it edits the line's text, and its predicate uses the shared method |
| Code fix of RH7302 | must stay; its own reader of the message is reached only when the first character is a lower-case letter, never with `//` |
| Node-level formatting | not involved (non-goal of FMT-REGION) |
| Specs | no requirement changes; an example of the shape may be added to FMT-REGION-008, no change doc needed |
| Rule pages | must stay; RH7301's page speaks only of the `//` in front of the `#endregion` text, which stays true |
| Playground | not involved beyond the formatter's output |

## Refuse option

Leave the pair as written when the `#region` text starts with `//`. The class is rare (no corpus hit), so refusing is allowed, but it is not cheaper: the guard has to look at the same trivia that reading the description looks at, it would contradict FMT-REGION-002 and FMT-REGION-007 as written, and RH7301 would keep its false report on `// Fields` / `// // Fields`. Reading the text costs a few lines in one existing method, no type, no mechanism. Not recommended.

Declaring the shape unsupported is not an option: no special case exists for it that the declaration would delete (`sdd/policy.md`, "A shape that deletes nothing is not declared").

## Output questions

_None._ Each changed output is given by the statement of an unchanged requirement. The one that may surprise: `#region // Implementation` / `#endregion // // Implementation` gets the RH7306 fix, which leaves `#region //` / `#endregion // //`. RH7306-004 withholds the fix only for the word alone, and `//` is part of the description. The same already happens today on that `#endregion`, and `#region - Implementation` becomes `#region -` (both run).

## Internal choices

- **What to read.** `GetEndRegionText` joins the keyword's trailing trivia and the end-of-directive token's leading trivia and trims. Doing the same for `#region` gives the right text for every member above but changes one that holds today: for `#region <U+FEFF>Name` (and U+001A) the compiler reads the character as whitespace, `string.Trim` does not, so the description would become `<U+FEFF>Name`; the formatter writes `#region Name` / `#endregion // Name` today, and RH7301 reports nothing. Recommendation: whichever shape is chosen, keep today's result there, for example by reading only the comment or the message trivia. It is very rare; no test is needed for it.
- **Kind of the written trivia.** `BuildRegionTrivia` writes a message trivia, where the parser gives a comment. The undescribed `#endregion // Stale` is already written that way and no later phase reads the kind on region lines. Recommendation: leave it.

## Issue goals

All goals hold and serve the purpose: keep the description in compiled and uncompiled branches, let the rules read it, pin the issue's input. Nothing to drop. The PR should name the changed diagnostics of RH7301, RH7306, RH7308, and RH7311, which the issue only summarizes as "the rules that read the description read it too".

## Architecture findings

One rule in two places: "the text behind the keyword" is read by `GetRegionDescription` (message trivia only) and by `GetEndRegionText` (both trivia lists), both in `RegionDirectiveUtilities`. `// Fields` behind `#region` reads as empty and behind `#endregion` as `// Fields`. A third reader, `TryCapitalizeRegionName` in the RH7302 code fix, looks for the message trivia itself, but no input reaches it where that matters. The first two can share one reader inside the class the run changes, within a few lines; the U+FEFF note above applies. The third can stay.

## Follow-up candidates

- RH3201 reports `#region //` as an empty comment, and its fix writes `#region`, although SHARED-REGDESC-001 calls `//` the region's description; its `#endregion // //` then no longer matches. Until now the formatter removed that `//` too. Damages user code: only this textless `//` is removed, which is what the rule asks for on any other line. `no corpus hit`. For the deferred register at most.
