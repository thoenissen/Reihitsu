Role: skeptic
Commit: 013b8ded83b2b2583dfb5ebe24d7935ded76630f
Verdict: proceed

The prompt carried no intended fix or expected verdict. The issue carries one ("one cheap check"); it is judged below as a proposal. The run of this handover used a console harness outside the repository (`AdhocWorkspace`, Roslyn 5.13.0, the repository's analyzers and code fixes, documentation modes `Diagnose` and `Parse`, each code action applied on its own, the result compiled). "Compiles" means no compiler error in the mode `Diagnose`.

## Premise

Real. A caller reaches it: a code fix in a host that parses with `Diagnose`, which is what `dotnet format` passes for a project with `GenerateDocumentationFile` (`sdd/policy.md`, *Supported inputs*). The CLI does not: it parses with `Parse`, where the error is visible.

Both inputs of the issue reproduce, the same under LF and CRLF. In the mode `Diagnose` the input has no error; the fix is offered and its result has CS1022.

RH8401, input and result:

```csharp
/// <see cref="A B"/>
)
using System;

class C;
```

```csharp
// <see cref="A B"/>
)
using System;

class C;
```

RH5104, input and result. The `#pragma foo` of the issue's input is not needed; without it the result is the same:

```csharp
using System;
namespace N; /** <see cref="A B"/> */ )
class C;
```

```csharp
using System;
/** <see cref="A B"/> */
namespace N; )
class C;
```

In the mode `Parse`, both inputs have CS1022 already, the fix is offered too, and the result has the same error: no new error there.

Two statements of the issue are wrong or incomplete:

- "RH8401, RH5104" is too narrow: nine more fixes fail by the same mechanism (next section).
- "The corpus was not searched": searched now. `src/` and `thoenissen/Scruffy`, 2162 files parsed in the mode `Diagnose`, hold no text the parser skips. The shape is rare.

## Mechanism and candidates

**Mechanism.** The compiler reports no syntax error about a token it skips when a diagnostic, here the warning about a malformed documentation comment, already stands in front of that token in the same trivia list; a code fix that changes that list so that no diagnostic is left in front of the token makes the hidden error appear.

**The comment and the skipped text are always in one trivia list.** About 28200 generated inputs with an error hidden by a malformed comment (every token of the hand-written bases and of one in eight of the specs' examples, with about 50 tokens inserted and the token kept or deleted) gave: the trailing trivia of the token in front, or, where no token stands in front, the leading trivia of the first token of the file. Never two lists. One input hid an error without skipped text (`new /// <see cref="A B"/>` in front of `ref int[3]`); it has other errors, so it never compiles and is left out.

**Candidates.** Dispatch: every `CodeFixProvider` of `Reihitsu.Analyzer.CodeFixes`, except RH8402, whose diagnostic needs a configuration and did not run. They ran under LF on about 18000 inputs that compile although the parser skips a `)`, made from hand-written bases and a random sample of the gaps of the specs' examples, with a malformed comment, an unknown `#pragma`, or `#warning` in front of the `)`. A rule whose diagnostic no input raised is not proven safe.

| Fix | How it takes the warning away | Where it was seen |
|---|---|---|
| RH8401 | turns the comment into `//` | everywhere |
| RH5104 | moves the comment away | wherever its other guards offer it |
| RH8107, RH8202 | removes the element that holds the malformed part | first token of the file: elsewhere the comment documents nothing |
| RH8205 | corrects tags of different casing | first token of the file |
| RH8308 | removes the malformed text behind `</summary>` | first token of the file, enum members |
| RH8302 | removes a blank line that splits one comment into two malformed halves | first token of the file, enum members |
| RH5022 | the same, behind an opening brace | behind `{` |
| RH3201 | removes an empty `//` or `/* */` between two such halves | behind `{` and inside lists, when the comment starts on the line of that token |
| RH7310 | removes an empty region between two such halves | enum members, type level |
| RH7303 | removes a region directive between two such halves | inside elements |

Not failing in any run although offered next to the text: RH5020, RH5023, RH5028, RH5031, RH5032, RH5602, RH5603, RH6025, RH7301, RH8204, RH8301, RH8303, RH8304, RH8305, RH8307, RH8309, RH8310. A fix that formats through the formatter is withheld by FMT-UNSUP-027 with SHARED-FIX-010 when its node holds the text. RH8402 replaces only ordinary comments, which carry no warning (read, not run). RH7004 and a second case of RH5022 fail by other mechanisms (*Follow-up candidates*).

**The list is not a boundary.** It grew from two to five to eleven while the inputs were varied, so a guard per rule will miss the next one. In every failing input, the reported position, or for RH7303 one of the two region directives, lies in the trivia list that holds the skipped text.

Inputs of the nine further members. Each compiles, and its result has the error named, LF and CRLF, except RH3201 (LF only):

RH8107, CS1022; RH8202 is the same with `<value>` in front of `class C;`:

```csharp
/// <returns><see cref="A B"/></returns>
)
delegate void D(int q);
```

RH8205, CS1022:

```csharp
/// <Summary>a</summary>
)
class C;
```

RH8308, CS1022:

```csharp
/// <summary>a</summary> </b>
)
class C;
```

RH8302, CS1022:

```csharp
/// <summary>

/// a
/// </summary>
)
class C;
```

RH5022, CS1513:

```csharp
class C
{
    void M(int a)
    { /// <summary>

        /// </summary>
        )
        a++;
    }
}
```

RH3201, CS1001:

```csharp
enum F { /// <summary>
//
/// a
/// </summary>
)
}
```

RH7310, CS1001:

```csharp
enum E
{
    A,
    /// <summary>
    #region X

    #endregion
    /// </summary>
    )
    B
}
```

RH7303, CS1513, from either of its two diagnostics; the one on `#endregion` lies outside the trivia list:

```csharp
class C
{
    void M(int a)
    {
        a++;
        /// <summary>
        #region A
        /// </summary>
        )
        a++;
        #endregion
    }
}
```

## Breaking inputs

Classes that reach the change: FC-004, FC-003, FC-002, FC-008, FC-016 (sibling fixes), FC-044 (a guard that models what the compiler reports).

Class matrix. "Fails" means offered today with a result that does not compile.

| Axis | Members | Result |
|---|---|---|
| Fix | the eleven above | all fail |
| Comment | `///`; `/** */` | RH8401 reports only `///`; RH5104, RH8107, RH8202, RH8205 fail for both; the others ran with `///` |
| Malformed part | a `cref` that cannot be read; XML that is not closed (`<a`); tags in different casing; an element split in two halves | RH8401 and RH5104 fail for the first three; the others as the table above says |
| Place | in front of the first token; between top-level declarations; between statements; in an enum, an accessor list, an attribute list, an initializer; in front of the end of the file | RH8401 fails with CS1022, CS1513, CS1001, CS1003, CS1014, or CS1055, by place; RH5104 with the same except CS1055 |
| Line | the `)` on the line of the comment (`/** */` only); on the next line | both fail |
| Skipped text | one token; several (`) ]`) | one fails. Several between statements fail; in front of the first token the input has CS1022 already |
| Another diagnostic in front of the text | none; an unknown `#pragma`; a second malformed comment | none: fails. With either of the others, a single fix compiles |
| Comment kind (boundary) | a `//` or `/* */` comment that RH5104 moves | never fails |
| Comment position (boundary) | the documentation comment behind the skipped text | does not fail |

**Two malformed comments are a trap for Fix All.** In

```csharp
/// <see cref="A B"/>

/// <see cref="A C"/>
)
using System;

class C;
```

each single RH8401 fix compiles, because the other comment still hides the error. Both together leave none. The batch Fix All merges fixes that were registered one by one on the original text, so a check of each single result does not see it (read from the provider; the Fix All itself was not run).

Inputs the test implementer must cover, LF and CRLF, parsed in the mode `Diagnose`. Existing test for each: none found in the test classes of RH8401, RH5104, RH8107, RH8202, and RH8205; the tests that hold skipped text belong to other rules (below).

1. RH8401 and RH5104, the issue's inputs (the reproduction); RH5104 also without the `#pragma`.
2. RH5104 between statements, CS1513 today: `a++; /** <see cref="A B"/> */ )` with `a++;` on the next line. RH8401 with a comment of two lines in front of `) ]` between statements, for each line's diagnostic.
3. Each further member the lead takes in, with its input above.
4. Fix All: the two-comment input above; and one document with a withheld and a fixable diagnostic, of which the fixable one is corrected. RH8205, RH7303, and RH7310 build their Fix All with `CreateFixAllProvider`, which registers nothing, so a check at the registration alone does not reach them.
5. The other side: a malformed comment without skipped text keeps its fix, and so does a comment in another trivia list of a file with skipped text.

Existing tests the change must keep: `RH3202...VerifyFixIsWithheldOnlyForTheMethodThatHoldsSkippedText` and the "other side" test of RH7203 (and RH7207) offer a fix in a document that holds skipped text elsewhere.

Matrices for every change: *Trivia in a gap* is covered by the axes above; an `#if` in the gap is withheld already by RH5104-007 and RH8401-009. The others do not apply: nothing is offered anew, and a look at one trivia list per diagnostic is what `CanRemoveElement` and `HasEarlierDocumentationComment` do today.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers | must stay: every diagnostic is still reported |
| Code fixes RH8401, RH5104 | must change: withheld |
| Code fixes RH8107, RH8202, RH8205, RH8302, RH8308, RH3201, RH5022, RH7303, RH7310 | same cause; must change when the lead takes them in |
| `ReihitsuCodeFixProviderBase` | the owner of the questions whether a document or a line lets a fix be offered (SHARED-FIX-012, -015, -017, -018); involved when the refusal is stated once |
| Fix All | must change with the fixes |
| Formatter, CLI, Playground | not involved: FMT-UNSUP-027 refuses the shape already |
| Specs | the gap is recorded (`sdd/policy.md`, *Code-fix coverage*) |
| Rule pages | not involved: `general-notes.md` covers a diagnostic without a fix |
| Tests | must change |

## Refuse option

Refusing is the requested change. The class is rare: no corpus hit in 2162 files. Declaring the shape unsupported is not an open option: FMT-UNSUP-027 declares it already, and does not reach these fixes because they edit the text without the formatter.

| Refusal | Covers | Cost |
|---|---|---|
| A. One guard per rule | the rules in the list, and not the next one | eleven places; two places for the issue's literal goal |
| **B. Once for every fix: the reported position lies in a trivia list that holds text the parser skips (recommended)** | ten of the eleven, and RH7303 for a diagnostic in that list; the two-comment Fix All too. RH7303 needs its partner directive looked at as well | one look at the kinds of the trivia of one list, plus the same look on the Fix All path that registers nothing; no new type. It also withholds harmless fixes next to the stray token, such as RH5020 or RH8301 there |
| C. Apply the fix and withhold it when the result has a syntax error the input had not | every single fix, RH7004 included, and no harmless one | a second application and parse per diagnostic, and it misses the two-comment Fix All |
| D. Withhold every fix in a document with such text | everything | contradicts the RH3202 and RH7203 tests above and the change doc behind them, and takes all fixes from a file while a stray `)` stands in it |

## Output questions

_None._ SHARED-FIX-003 (compile error) is unchanged and demands that the failing fixes are withheld. What B withholds beyond them is withholding for a rare class, which `squad/maintainer.md` does not put in question; the PR names the class under `Review notes`.

## Internal choices

1. **Two rules or the whole class.** Recommended: the whole class, as refusal B. With A for two rules, the other nine stay broken by the same mechanism.
2. **Whether the refusal looks for a syntax error or a malformed comment first.** Recommended: neither. The verdict is then the same in the modes `Parse` and `Diagnose`. In `Parse`, and for a well-formed comment, the file has the syntax error already, so those fixes are withheld without need; they stand directly next to a stray token, which is rare. Adding "and the document has no syntax error" keeps them, but leaves a file with one visible and one hidden error, where the fix still adds one.
3. **If the lead keeps A:** the cause to state is *a documentation comment with text the parser skips in the trivia list that holds the comment*. An ordinary comment that RH5104 moves there is safe.
4. **Where it is specified.** Recommended: one shared requirement next to SHARED-FIX-003, as SHARED-FIX-012, -015, -017, and -018 state the other common refusals. RH8401-004 and RH5104-004 list the requirements that withhold their fix; both lists then need the reference. The lane runs the spec author only for a clarification; this is one.

## Issue goals

- "Neither fix is offered for its input, each covered by a test that parses with `Diagnose`": keep.
- Widen it to the class (internal choice 1). The visible output of nine more fixes changes, which the unchanged requirement demands.
- "Withhold by that cause with one cheap check, not case by case": sound. The cause is the trivia list, not the comment of these two fixes.
- The `#pragma foo` of the RH5104 input is not needed for the defect; keep one test with it, because it is the reported shape.

## Architecture findings

Eleven fixes need the same decision — whether the trivia list they change holds text the parser skips — and today each would have to make it alone. Three private statements of the look exist already, for other gaps: `HeaderElementGapUtilities.HoldsSkippedText`, `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, and inline in `UsingDirectiveOrderingSafety`. The class is rare, so *Refuse the class first* (`squad/findings.md`) applies, with one owner. Joining the three existing looks is a cleanup for the deferred register.

## Follow-up candidates

1. **RH7004: the fix does not compile next to text the parser skips.** Another mechanism: the fix puts a `)` behind the declaration, and the skipped `)` then reads as a token of the code. Reachable in the mode `Parse` too, so `scripts/apply-fix.sh RH7004` shows it (`invalid-result`, LF and CRLF; CS0103, CS1002, CS1525). Damages user code: yes, the result does not compile. `no corpus hit`.

   ```csharp
   class C
   {
       void M(System.IDisposable resource)
       {
           using var other = resource;
   #pragma foo
           )
           other.Dispose();
       }
   }
   ```

   Result: `using (var other = resource)`, then `#pragma foo`, `)`, and the block. It also fails with the text in front of the `;` or of a `,` of the declaration.

2. **RH5022: the fix removes the blank line that keeps a directive valid, when text the parser skips follows.** SHARED-BLANK-011 reads the leading trivia of the next token, and the skipped text moves the comments and the directive into the trailing trivia of the brace. `scripts/apply-fix.sh RH5022` gives `invalid-result` (CS1040), LF and CRLF; with `a++;` instead of the `)`, no fix is offered. Damages user code: yes, the result does not compile. `no corpus hit`.

   ```csharp
   class C
   {
       void M(int a)
       { /** a */ /* b */ /// c

   #pragma foo
           )
       }
   }
   ```

3. **RH7303: the code fix throws next to text the parser skips.** When the diagnostic's own position withholds the fix before that code runs (refusal B), this case is gone. `RegionDirectiveBlankLineUtilities.GetAdjacentRegionDirectives` looks for the `#endregion` in the leading trivia of its token, and it stands in the trailing trivia; `ArgumentOutOfRangeException`. `scripts/apply-fix.sh RH7303` fails with it, and no fix is offered for the document's diagnostics. Damages user code: no. `no corpus hit`.

   ```csharp
   class C
   {
       void M(int a)
       {
           #region x
           a++;
           #endregion
   #pragma foo
           )
           a++;
       }
   }
   ```

4. **RH2005: the fix makes a `required` field `private`, which does not compile (CS9032).** Unrelated to skipped text; found by the sweep. `scripts/apply-fix.sh RH2005` gives `invalid-result`, LF and CRLF. Damages user code: yes, the result does not compile. `no corpus hit` (no `required` field in `src/` or Scruffy).

   ```csharp
   public class C
   {
       required public int Y;
   }
   ```

   Result: `private required int Y;`. SHARED-FIX-003 demands that the fix is withheld.
