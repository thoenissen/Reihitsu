Role: skeptic
Commit: 2eeefa2f16c0dae18b864d9ba1fcf303471d8081
Verdict: output question

The premise holds and the change is worth making; it proceeds once the question below is answered. The spec diff needs one restatement (`Internal choices`, 1), and the change exposes a defect in the RH7303 and RH7310 fixes (`Architecture findings`).

No prompt or handover carried an intended fix that I used. The "Cases for the implementer" line in `01-spec-author.md` names a helper; I checked it as a claim, and it is right.

## Premise

Real. The caller is the analyzer itself in any build or IDE, and `scripts/apply-fix.sh`; the shape is ordinary, parseable C#.

- Code: `FormattingTextAnalysisUtilities.GetLineIndicesEndingWithToken` adds a brace's line only when the text from the brace to the end of that line is whitespace, so any comment behind the brace drops the line.
- `scripts/apply-fix.sh --diagnostics-only RH5022` on 20 fixtures with a comment behind the brace (LF and CRLF): 0 diagnostics for them. The formatter removes the blank line in all of them except in front of a region directive, and a second pass changes nothing. One fixture, a region inside a method, is refused as unsupported (FMT-UNSUP-023).
- "The mirrored cases are reported": confirmed. RH5024 reports the blank line above `} // note`, RH5025 the one above `{ // note`.
- "Bug fix against RH5022-001": wrong. RH5022-001 on `main` covers a line that ends with the brace. The lane, behavior change, is right.
- "Decided by the maintainer": recorded only in the body of an `agent-filed` issue and in a comment on thoenissen/Reihitsu#1064 that carries the agent footer. That is agent text (`sdd/policy.md`, *Issue intake*), so the question stays open.
- P11: the gap lies inside the rule's own construct, so it is the rule's gap, not a different construct.

Conflicts: none left. SHARED-BLANK-005 and RH5031 need the blank line between `{ // note` and a region directive, and RH5022-005 excepts exactly that. On the formatter's output for the same fixtures, RH5001, RH5003, RH5010, RH5011, RH5019 to RH5021, RH5029 to RH5032, RH8302, and RH8303 report nothing; behind `{ /* a⏎b */`, directly followed by an own-line comment, a documentation comment, an `if`, a declaration, or a block, RH5001, RH5010, RH5019, RH5020, RH5030, RH5031, and RH8301 to RH8303 report nothing. So no rule asks for the deleted line back.

## Mechanism and candidates

Mechanism: the rule finds "the line below the brace" from the text behind the brace on the brace's own source line, so every comment behind the brace hides the blank line, whatever its kind and whatever the brace opens.

Dispatch: every `SyntaxKind.OpenBraceToken` of the tree (`root.DescendantTokens()`), with no filter on the parent. Checked with a comment behind the brace, not reported today and removed by the formatter in each: namespace (also in front of a using directive), class, enum, interface, accessor list, method, local function, `if`, block in a switch section, switch statement, switch expression, array initializer, anonymous object, lambda, property pattern, interpolation hole (regular and raw string), empty body. An interpolation hole without a comment is reported today.

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-007, FC-010 (CRLF), FC-013, FC-015, FC-016, FC-020, FC-021, FC-027, FC-034.

Matrix "Trivia in a gap", gap = behind the brace up to the next content. Expected values follow the spec diff with option A below. "Existing test" is a test of RH5022 for that cell.

| # | Input (`⏎` = line break) | Expected | Existing test |
|---|---|---|---|
| 1 | `{⏎⏎a++;`, no comment | reported (unchanged) | `VerifyIssueIsDetectedAndFixed` |
| 2 | `{ // note⏎⏎a++;` | reported | none found |
| 3 | `{ /* a */⏎⏎a++;`; also with whitespace behind the comment, and a blank line that holds spaces and a tab | reported | none found |
| 4 | `{ /* a */ // b⏎⏎a++;` | reported | none found |
| 5 | `{ /* a⏎b */⏎⏎a++;` and `{ /* a⏎b */ // c⏎⏎a++;` | reported, on the line below the last comment line | none found |
| 6 | `{ /* a⏎b */ /* c⏎⏎d */⏎⏎a++;` | reported once; the empty line inside the comment is not reported | none found |
| 7 | `{ /* a⏎⏎b */⏎a++;` | not reported | none found |
| 8 | `{ /// a⏎⏎int _x;`, `{ /** a */⏎⏎int _x;`, `{ /** a⏎⏎b */⏎⏎int _x;` | reported; RH8302 reports the same line today | none found |
| 9 | `{ /// a⏎/// b⏎⏎int _x;` | not reported, see `Internal choices`, 1; RH8302 reports line 4 today | none found |
| 10 | `{ // note⏎// own⏎⏎a++;` and `{ /* a */⏎/* b */⏎⏎a++;` | not reported | none found |
| 11 | `{ // note⏎⏎// own⏎a++;` and `{ // note⏎⏎/* own */ a++;` | reported | none found |
| 12 | `{ /* a */ a++;⏎⏎a--;` and `{ /* a⏎b */ a++;⏎⏎a--;` | not reported | none found |
| 13 | `{ // note⏎⏎` in front of `#if`, `#pragma`, `#nullable` | reported | none found |
| 14 | `{ // note⏎⏎#region R` and `{ // note⏎⏎#endregion // R` | not reported by RH5022 or RH5031 | none found |
| 15 | `{ /* a⏎b */⏎⏎#region R` and `{ /** a */⏎⏎#region R` | not reported | none found |
| 16 | `{ // note⏎⏎⏎#region R` | not reported by RH5022; RH5023 reports the second blank line | none found |
| 17 | `{⏎⏎#region R` and `{⏎⏎#endregion // R` | reported (unchanged) | none found |
| 18 | `{ // note⏎⏎}` | reported; RH5024 reports it as well | none found |
| 19 | `{ // note⏎⏎⏎a++;`, fix | the whole run goes in one application, LF and CRLF | the runs without a comment only |
| 20 | Fix All over a brace with and one without a comment | both in one iteration | without a comment only |
| 21 | RH5031 on `{ // trailing⏎#region R` | still reported and fixed | `VerifyTrailingBraceCommentRemovesExemptionAndDisabledDirectivesAreNotReported`, `VerifyFixInsertsEmptyLineAboveDirective` |

The kind of the brace is one token test without a filter; one test with a namespace, an accessor list, an initializer, and an interpolation hole covers the axis.

Rows 8 and 9 differ from the others in the tree. With the documentation mode `Parse` or `Diagnose`, a `///` or `/** */` comment behind the brace is leading trivia of the next token, not trailing trivia of the brace, and `/// a⏎/// b` is one trivia whose text holds the line breaks. With `None`, both are ordinary trailing comments (SHARED-EMPTY's requirement on documentation comments behind a semicolon states the same). A `dotnet build` without `GenerateDocumentationFile` uses `None`, so rows 8 and 9 need a test in both modes. `apply-fix.sh` cannot set `None`.

Class of the exposed defect (FC-007, FC-015): a fix that removes a region directive line leaves a blank line below the brace. Input, `scripts/apply-fix.sh RH7303`, LF and CRLF alike:

```csharp
class C
{
    void N(int a)
    { /* a
         b */

        #region R

        a++;

        #endregion // R
    }
}
```

Result today:

```csharp
class C
{
    void N(int a)
    { /* a
         b */

        a++;
    }
}
```

| Comment behind the brace | RH7303 | RH7310 |
|---|---|---|
| none | blank line removed (existing tests) | blank line removed |
| `// note` | removed | removed |
| `/* a */ // b` | removed | same helper, not run |
| `/** a */`, `/// a` | removed | same helper, not run |
| `/* a⏎b */` | **left** | **left** |
| `/** a⏎b */` | **left** | same helper, not run |
| `/* a */ /* b⏎c */` | **left** | same helper, not run |

The failing members share one cause: the comment's last line holds no token. The left line is not reported today; after this change RH5022 reports it, so the RH7303 or RH7310 fix would raise a new diagnostic in the code it changed.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5022 analyzer | must change |
| RH5022 code fix, Fix All | must stay: it deletes the reported line and the blank lines next to it, which already gives the specified result; needs tests |
| RH5031, RH5032 and their fixes | must stay: `GetLineIndicesEndingWithToken` also feeds RH5031 and must keep treating `{ // note` as a content line |
| Formatter | must stay |
| RH7303, RH7310 fixes (`RegionDirectiveBlankLineUtilities.RemoveDirectiveLines`) | exposed; see `Architecture findings` |
| `Reihitsu.Core` | likely, for a shared decision of which line lies below a brace; no existing helper makes it (`GetLineIndicesEndingWithToken` and `IsLastTokenOfLine` both work on the brace's own line) |
| Rule page RH5022, resources, README row | must stay; the page says "separated from the opening brace by a blank line", which covers the case |
| Tests | must change |

## Refuse option

Leave `{ // note` unreported and state that in RH5022-001: no production line, one requirement sentence. The requested change costs a small helper and a region check in the analyzer, no new type. The shape is rare: `rg` finds none in this repository's `src/`; `thoenissen/Scruffy` was not searched. Rarity does not argue for refusing here, because *Special cases do not grow the source* leaves analyzer-only code out, and refusing keeps a gap in the rule's own construct that the formatter closes anyway. Not recommended; it is option B of the question. Declaring the shape unsupported is no option: it would delete no special case, and the formatter handles the shape.

A smaller option for the region exception: none. Without RH5022-005, the RH5022 and RH5031 fixes undo each other.

## Output questions

The spec author's question is right but shows only one side of the boundary "directly below". This version adds the other side (method `O`) and the double report behind a documentation comment. It replaces the question in `01-spec-author.md`. The input compiles; nothing in it is reported by RH5022, RH5024, or RH5025 today.

**1 · RH5022 · Opening brace must not be followed by blank line — comment behind the brace**

Input:
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note

        a++;
    }

    void N(int a)
    { /* a
         b */

        a++;
    }

    void O(int a)
    { // note
        // own line

        a++;
    }
}
```

Before (`main`): nothing is reported.

After, A (recommended): the blank lines below the braces of `M` and `N` are reported; the one in front of `#region` and the one below `// own line` are not.
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note
{|RH5022:
|}        a++;
    }

    void N(int a)
    { /* a
         b */
{|RH5022:
|}        a++;
    }

    void O(int a)
    { // note
        // own line

        a++;
    }
}
```
The code fix deletes the reported lines and keeps each comment where it is:
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note
        a++;
    }

    void N(int a)
    { /* a
         b */
        a++;
    }

    void O(int a)
    { // note
        // own line

        a++;
    }
}
```

After, B: nothing is reported, as today.

The list is complete: A covers every comment behind the brace (`//`, `/* */`, `///`, `/** */`, or several on the line). Behind such a brace line, two blank lines stay unreported: the one in front of `#region` or `#endregion`, and one that a comment on a line of its own, `///` included, separates from the brace line. Behind a `///` or `/** */` comment, RH8302 already reports the same line, so it then carries two diagnostics; either fix deletes it.

Why A: the formatter already removes exactly the reported lines, and RH5031 asks for the blank line in front of a region directive.

## Internal choices

1. **RH5022-001 has two readings for `{ /// a⏎/// b⏎⏎`.** The draft says "the next line break outside a comment's text". Read as text, the break behind `/// a` ends the brace's line, and the blank line below `/// b` is not directly below it: not reported. Read by the syntax tree, both lines are one documentation comment, so the break lies inside it: reported in `Parse` and `Diagnose`, not in `None`. Recommendation: state that only a line break inside a **delimited** comment does not end the line, and that a line that starts with `///` below the brace's line is a line of its own; add the shape to the not-reported example. This follows the answer to question 1 (method `O`), makes the rule independent of the documentation mode, and leaves the line to RH8302. The spec author's internal choice "documentation comments need no list" rests on the ambiguous sentence.
2. **RH5022-005 as its own requirement**: agree. It is stated by its cause (SHARED-BLANK-005), and `#region` and `#endregion` are all the directives that cause covers. "Active" is redundant, because a region directive directly behind a brace that is a token is always active; harmless.
3. **RH5022-001 "whatever the brace opens"**: the list behind it is illustrative and the token kind decides; an interpolation hole is covered and reported today. No change needed.
4. **Rule page unchanged**: agree.

## Issue goals

- "Bug fix against RH5022-001 and SHARED-BLANK-005": change to behavior change; no visible effect.
- "The input is reported and fixed in one application, with a regression test": keep. It omits the region exception, which SHARED-BLANK-005 demands and question 1 shows.

## Architecture findings

**Which line lies directly below an opening brace** is decided in more than one place. RH5022 decides it through `GetLineIndicesEndingWithToken`; `RegionDirectiveBlankLineUtilities.IsLastTokenOfLine`, which the RH7303 and RH7310 fixes use through `RemoveDirectiveLines`, looks past a comment on the brace's own line but not past one that spans lines. After this change the two disagree for `{ /* a⏎b */⏎⏎#region R` (table above), and the fixes leave a line that RH5022 reports. SHARED-FIX-007, *Removed directive line*, already demands the removal at "the line behind an opening brace", so no visible output is in question once RH5022-001 says which line that is.

Pre-existing and exposed by this change; it damages no user code. One shared decision in `Reihitsu.Core`, read by RH5022 and by `RemoveDirectiveLines`, closes the class without a second statement of the rule. If the lead leaves it out, the input goes to the deferred register. `IsMissingRequiredBlankLineBefore` with its `doesLineAboveEndWithOpenBrace` fact is a different decision (SHARED-BLANK-005) and must not be merged with this one.

## Follow-up candidates

_None_ beyond the finding above. For the filter, if the lead does not take it in: it damages no user code, no corpus hit in `src/`; Scruffy was not searched.
