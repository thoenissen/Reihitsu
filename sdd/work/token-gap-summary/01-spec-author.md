Role: spec author
Commit: 54860f3
Verdict: text written

## What was written

`src/Reihitsu.Formatter/Pipeline/Core/Utilities/TokenGapUtilities.cs`: the `<summary>` of `HasLineBreakBetween`, nothing else. No spec, change doc, or rule page changes, since no intended behavior changes.

Proof (`scripts/verify-text-only.sh --head worktree`, before the commit):

```text
TEXT-ONLY PROOF: PASS — base=277d685 head=worktree — 2 changed file(s) (1 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)
```

Lane (`scripts/lane-check.sh docs --head worktree`): `LANE CHECK: confirmed — claimed docs, diff needs docs`.

`scripts/format.sh --check` on the file: 0 of 1 need formatting. `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. `scripts/test.sh --project architecture`: 331 passed.

## The issue's claims, checked

- **"The one statement of whether a gap holds a line break" is false.** Confirmed by reading: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` answers a neighboring question and is used by many line-break rewriters.
- **"Is not broken onto a new line by the line-break phase" is false in general.** Confirmed with `scripts/format.sh`: in `int b, /* one⏎two */ int c` of a wrapped parameter list, `int c` gets a line of its own.
- **"The related trivia-list overload" does not exist.** Only one summary was left to correct.
- **"Switch sections decide on `AreSeparatedByEndOfLine`" is inaccurate.** They call `TokenGapNormalizer.EnsureTokenStartsLine`, which asks `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`. The effect the issue names holds: a line break inside the comment's text does not count.

## Which constructs use which test

Fixtures outside the repository, each token behind `/* one⏎two */` whose comment starts on the previous token's line. Every input compiles, and a second run changes nothing.

| Construct | Test in the code | Output of `scripts/format.sh` |
|---|---|---|
| Type member; type behind a `using` | `HasLineBreakBetween` (`MemberLineStartRewriter`) | stays behind `*/` |
| Accessor behind the first | `HasLineBreakBetween` (`BracePlacer`) | stays behind `*/` |
| `{` and `}` of a method body; `{` of an `if` body and a switch expression; `{` and `}` of an object initializer | `HasLineBreakBetween` (`TokenGapNormalizer.PlaceTokenOnOwnLine`) | stays behind `*/` |
| `or` of a wrapped pattern chain | `HasLineBreakBetween` (`BinaryOperatorLineBreakRewriter`) | stays behind `*/` |
| Statement no blank-line requirement separates | `HasLineBreakBetween` (`LineBreakBlockRewriter`) | stays behind `*/`, as FMT-BREAK-006 states |
| Switch section, switch-expression arm | `EnsureTokenStartsLine` | own line |
| Enum member | `StartLineOfToken` | own line |
| Parameter of a wrapped list | `HasLeadingEndOfLine`, `HasTrailingEndOfLine`, `EndLineInFrontOf` family (`EndsLine`) | own line |
| `where` clause | `AreSeparatedByEndOfLine` family | own line |

The remaining callers use the test for a join, not for a line start: the `(` and `)` of a parameter list, a comma that starts a line, the right pattern of a combinator, and `BlankLineCodeFixUtilities`, which asks whether a gap stands on one line of the text. Which test each construct calls is from reading; the output column is from the run.

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

_None._ No spec example changed.

## Output questions

_None._

## Internal choices

- The summary states what the test decides, names the neighboring test, and says what follows for a caller that breaks the line on `false`. It does not list the constructs, which the issue asks for. A list in a utility's comment would repeat the construct specs and go stale with the next caller; the old text went wrong in that way. The table above holds the list for this run. Alternative: name the constructs in the summary.

## Follow-up candidates

### Constructs that decide a line start on `HasLineBreakBetween`

The issue's condition holds: members, accessors, braces, and pattern combinators do so. I recommend no new issue and no register entry, because three open issues already cover it (`squad/deferred/` holds no entry for it; `member-line-break-rule-three-owners.md` only mentions the member case):

- thoenissen/Reihitsu#2074 — type members, naming `HasLineBreakBetween` as the cause.
- thoenissen/Reihitsu#1572 — a survey of every construct against SHARED-COMMENT-012.
- thoenissen/Reihitsu#1864 — tokens a layout requirement asks to start their line. It lists operators, lists, `?`/`:`, and `where`; it does not name braces, accessors, or pattern combinators.

#1572 and #1864 lean in opposite directions, and #1864 says they must be settled together. The part none of them names is braces, accessors, and pattern combinators; the lead can have those facts added to #1864 or #1572.

Facts for the follow-up filter:

- **Damages user code:** no. In the runs nothing was dropped or moved, every formatted output compiles, and a second run is stable.
- **Corpus:** `no corpus hit`. A scan of `src/` and `thoenissen/Scruffy` at `ff4b126` (2003 files) finds one `/* */` comment that spans lines, `Scruffy.Services/WebApi/DpsReportConnector.cs` line 247, with nothing behind its `*/`.
- **Reached by a caller:** yes, whole-document formatting through the CLI.
- **Asked for by the maintainer:** not for these constructs, as far as the three issues show; #1864 and #2074 are parked in `Backlog` by the maintainer's decision.

The question in output-question form. Requirements: FMT-BREAK-002 (braces), FMT-BREAK-025 (accessors), FMT-BREAK-017 (combinators), SHARED-COMMENT-012.

Input:

```csharp
class C
{
    int _p;

    int P
    {
        get => _p; /* one
        two */ set => _p = value;
    }

    void M() /* one
    two */ {
        P = 1;
    }

    bool N(object o)
    {
        return o is 1 /* one
            two */ or 2 or 3;
    }
}
```

Today: `set` and `{` stay behind `two */`, and the chain becomes `two */ or 2` with `or 3` on its own line. This looks wrong because the three requirements ask each token to start its own line, and SHARED-COMMENT-012 says a token behind `*/` does not start one and is broken onto its own, with only statements, switch sections, and switch labels as exceptions.

- **A (recommended): break the line in front of the token.** `set`, `{`, and `or 2` each start a line below `two */`. This is what SHARED-COMMENT-012 states, and what enum members, switch sections, and wrapped parameters get today.
- **B: keep today's output**, and add these constructs to the exceptions of SHARED-COMMENT-012, as #1572 proposes.
