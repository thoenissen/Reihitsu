Role: skeptic
Commit: ceef0ed
Verdict: output question

One output question is open, the one 02-spec-author.md raises for RH6002; its *Before* is incomplete (below). Apart from it: proceed as drafted. No intended fix, cause, or hoped-for verdict was in the prompt.

## Premise

Real. Analyzers run on user code, so every case is reached through the build and the IDE; the fixes of RH6002, RH6016, and RH6021 are reached through the code fix. `scripts/apply-fix.sh --diagnostics-only` for RH6001 to RH6024 over a fixture with comments in every checked gap (LF and CRLF alike) reports the cases of every rule the change doc names.

- **The issue's reason is only half true.** It says the change matches "the formatter, which keeps that whitespace". The formatter keeps the whitespace on one side of the comment and removes it on the other. `scripts/format.sh`, second pass stable:

  | Input | Formatter output | On the output, `main` reports |
  |---|---|---|
  | `M( /* c */ a, b);` | `M( /* c */a, b);` | RH6006 |
  | `new int[1][ /* c */ 0 /* c */ ]` | `new int[1][ /* c */0 /* c */]` | RH6007 |
  | `M(a /** c */ , b);` | `M(a /** c */, b);` | RH6002 |
  | `M(a /* c */ , b);` | `M(a /* c */, b);` | nothing |
  | `M(a ,/* c */b);` | `M(a,/* c */ b);` | nothing |

  The first three are formatter output that a layout rule reports (FC-013); the change removes them, which is a better reason than the issue's. The draft does not repeat the issue's reason, so nothing has to change.
- **P11:** after the change, clean code the formatter still changes (`M(a,/* c */b);` becomes `M(a,/* c */ b);`) is the rules' own construct. The maintainer's answer 1A decides it, so it is no finding.
- **RH6023 and RH6024** already decide by the side: `a  /* c */  +  /* c */  b` is not reported, `var q=/* c */1;` is reported for the left side.
- **RH6004:** the draft's claim holds. `/* c */ #region A`, and a directive behind the end of a multi-line comment, are CS1040 (`scripts/compile-fixture.sh`).
- **Severity:** low. `rg` finds no block comment next to code in `src/`, and one `/*` in `thoenissen/Scruffy`, on a line of its own.

## Mechanism and candidates

Not a bug report, but the cause is decidable: each rule looks at the characters directly next to its token (or at the token's trailing trivia) and does not ask what the whitespace run ends at. The dispatch is each analyzer's token or node filter, which does not change. The decision sits in these places:

| Decision | Rules |
|---|---|
| `SameLinePrecedingWhitespaceAnalysis.GetSpan` | RH6003, RH6011, RH6012, RH6014, RH6015 |
| `GetLeadingWhitespaceRunStart`, in the analyzer | RH6008, RH6017 |
| a private forward loop in each analyzer | RH6006, RH6007, RH6013, RH6018, RH6019, RH6020, RH6022 |
| the character in front of the token | RH6009, RH6010 |
| the token's trailing trivia | RH6001, RH6005 |
| `RH6002…Analyzer.AnalyzeSpacing`, also used by its fix | RH6002 |
| `AdjacentTokenSpacingUtilities`, two methods, also used by the fixes | RH6016, RH6021 |

## Breaking inputs

Classes: FC-001, FC-003, FC-013, FC-015, FC-016, FC-019, FC-021, FC-033, FC-008 (RH6016's adjacent `?` and `.`). FC-005 and FC-020: a directive always starts a line, so the run ends at the line break and nothing changes; pinned for RH6006 and RH6007 (`VerifyFixIsNotOfferedWhenADirectiveIsInTheGap`).

*Trivia in a gap* applies. Every member below is reported on `main` and must not be, unless a line says otherwise. "None found" where no test is named.

**Comment kind × side.** `/* c */`, `/** c */`, `//` and `///` (only behind a token), and a comment that spans lines. `/** c */` stands in the *next* token's leading trivia when documentation comments are parsed, and in the trailing trivia of the token in front of it under `DocumentationMode.None`, which a build without `GenerateDocumentationFile` uses. A decision that reads one trivia list misses one of the two. Cover `/** c */` in both modes, at least once per row of the table above.

```csharp
if/** c */(a > 0) { }
M(a, /* x
    y */b);
M( /* a
    b */ a, b);
M( /// c
    a, b);
M(a, b) /* x
    y */ ;
_ = arr[ /** c */ 0 /** c */ ];
_ = new // c
    [] { 1 };
int P/** c */{ get; set;/** c */}
class D2 /* x
    y */:B { }
```

**The issue's own shape, a comment that starts its line:** `int value = 1⏎    /* keep */ ;`, `List⏎    /* keep */ <int> a`, `List<int⏎    /* keep */ > a`; also `[Obsolete⏎ /* c */ ]` and `int⏎ /* c */ ? a`. Pinned as reported today by the untagged tests below. RH6008 and RH6017 do not report it today either (pinned).

**The other side of the boundary, still reported:** `M(··⏎    /* c */ a, b);` (RH6006, no fix; pinned for the after-token rules by `VerifyFixIsNotOfferedWhenACommentIsOnALaterLineOfTheGap` and its siblings). A check over the whole gap, such as `SyntaxNodeUtilities.GapContainsComment`, would silence it.

**One side with a comment, the other wrong** (RH6002, RH6016, RH6021): comment in front and behind, `/* */` and `/** */`, and the wrong side with whitespace and without:

| Input | Today |
|---|---|
| `s . /* c */ Length`, `s /* c */ . Length`, `arr ? /* c */ [0]`, `p -> /* c */ F` | reported, no fix |
| `s ? /* c */ . /* c */ Length`, `s /* c */ ? . /* c */ Length` | `?` and `.` reported; after: only `?` in the first, and in the second both, for the space between them (Fix All of two adjacent tokens) |
| `class C1:/** c */ B`, `class C2 /** c */:B` | reported, no fix |
| `public D1()/* c */:base(1)`, `public D1(int a):/* c */this()` | reported, no fix |
| `s /* x⏎ y */ . Length`, `s . /* x⏎ y */ Length`, `class C7: // c⏎    B`, `⏎    /* c */:B` | fixed on the side without the comment already; must stay |
| `$"{a ,/* c */5}"`, `$"{a /* c */, 5}"` | both reported (RH6002, alignment comma: no space behind it); the first is fixed to `{a,/* c */5}` |
| `M(a , // c⏎ b)`, `M(a // c⏎ ,b)` | fixed on the wrong side; must stay |

**A form feed between the token and the comment:** `M( \f/* c */ a);` is reported by RH6006 today for the space. SHARED-SPACING-001 says "whitespace", so it must not be reported; a check of the single character behind the run of spaces and tabs misses it. One unit test of the shared decision is enough.

**Existing tests that change although no requirement tag points to them** (02-spec-author.md says they are all tagged):

- RH6003, RH6011 (four), RH6012: `VerifyFixIsNotOfferedForContinuationLine…WithPrecedingComment…`
- RH6014, RH6015: `VerifyFixIsNotOfferedForSameLine…` and `VerifyFixIsNotOfferedForContinuationLine…`, each also as `…CarriageReturnLineFeed`
- RH6017: `VerifyFixIsNotOfferedForSameLineIncrementWithPrecedingComment` and its CRLF twin

**Tests that stay green and prove nothing afterwards** (FC-033), because they hand the fix a diagnostic location the analyzer no longer reports: RH6006 `VerifyFixIsNotOfferedWhenSpaceSeparatesAComment` (`return ( /* keep */0);`), RH6016 and RH6021 `VerifyNoActionIsOfferedWhenCommentIsInFlaggedGap`, and the comment cases of `RemoveWhitespaceRunCodeFixProviderBaseTests`. The first three should assert that nothing is reported; the last keep their value as tests of the base class only.

## Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH6001 to RH6003, RH6005 to RH6022 | must change |
| Analyzers RH6004, RH6023, RH6024 | must stay |
| Code fixes RH6002, RH6016, RH6021 | results change; through the decision they share with their analyzers, so the providers may need no edit |
| Other spacing code fixes and their base class | must stay; the guard still serves a comment or directive on another line (SHARED-WS-002) |
| Fix All | must stay correct for `? .` in RH6016 |
| `Reihitsu.Core` | `AdjacentTokenSpacingUtilities` changes; `CommaSpacingUtilities` and `SyntaxTriviaUtilities.SetTrailingWhitespace` must stay, the formatter uses them |
| Formatter, CLI, Playground | not involved |
| Rule pages, resources | not involved; `general-notes.md` already says that such code is either not reported or reported without a fix |

## Refuse option

Keep `main`: no production lines, but the first three rows of the table under *Premise* stay warnings on formatted code. The requested change is analyzer code, which *Special cases do not grow the source* does not cover, plus the two-sided fixes, whose check is cheap. The input class is rare, and answers 1A and 2A already chose the change. Under option B below, RH6002 keeps rewriting a side it does not report, which saves nothing.

Declaring the shape unsupported is no option: the rules would report the gap in a refused file all the same, and no formatter special case is deleted.

## Output questions

### 1 · RH6002 · Commas must be spaced correctly — a comment on one side of the comma, wrong spacing on the other

02-spec-author.md raises it; no answer decides it, because 2A calls RH6016 and RH6021 a complete list. Its *Before* shows only `/* */`. For `/** */`, today's fix writes something else, so "as today" is two outputs. Ask it in this form.

Input:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a ,/* c */b);
        M(a /* c */ ,b);
        M(a ,/** c */b);
        M(a /** c */ ,b);
    }
}
```

Before (`main`): all four commas are reported, and the fix gives (`scripts/apply-fix.sh RH6002`, LF and CRLF):

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */ b);
        M(a /* c */, b);
        M(a, /** c */b);
        M(a/** c */ , b);
    }
}
```

After, A (recommended): all four are still reported, and the fix corrects only the side without the comment:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */b);
        M(a /* c */ , b);
        M(a,/** c */b);
        M(a /** c */ , b);
    }
}
```

After, B: all four are still reported, and the fix writes both sides, as today.

Why A: the rule does not report the side with the comment, and RH6016, RH6021, RH6023, and RH6024 leave that side as written.

The boundary, the same under both: `M(a,/* c */b);` is not reported, and `M(a ,b);` becomes `M(a, b);`. RH6002 is the only rule this is about.

## Internal choices

- **RH6003-001, RH6011-001, RH6012-001, RH6008-001:** the old text reported a run that "follows code … on the same line", the new one a run that "directly follows the token". They differ for a form feed in the gap: `M(a, b)\f ;` is reported today and would no longer be required. Nobody asked for that. Recommend "when that run follows code on the same line" for the first three, and today's text without its comment clause for RH6008-001; nothing visible then changes besides comments.
- **Change doc:** add the two `/** */` commas above to its RH6002 "before" and "after" blocks, whose *Before* shows only `/* */`. Same requirement, no new output under A.
- **Boundary check (question 12):** SHARED-SPACING-001 is stated by its cause, what the whitespace next to the token ends at, and covers every cell above. RH6002-004 restates it as "a comment stands on the comma's line between …"; the two agree on every cell. Keep both.
- **Deferred register:** `squad/deferred/rh6003-semicolon-behind-line-starting-comment.md` asks whether RH6003 should report `delegate void D()⏎    /* c */ ;`. Answer 1A decides it, and both sightings go with it. The run should delete the entry.
- **Code owners `—`:** acceptable for the draft; it has to name the shared type once there is one (*Architecture findings*).

## Issue goals

- "Matching the formatter, which keeps that whitespace": drop as a reason (*Premise*). No visible output changes.
- "None of the inputs is reported", "still reported and fixed" without a comment, "a regression test for each input": keep. For the third, the input is the one with the comment at the start of its line, not the same-line cousin (FC-034).
- The two comments of the issue are agent text; 1A and 2A replace them.

## Architecture findings

One decision, "does the whitespace next to this token end at a comment", would be needed at about twelve places (table under *Mechanism and candidates*), seven of them private copies of one loop over spaces and tabs. Adding the check to each copy makes one rule with that many statements (FC-015, FC-016). The class is analyzer code, so refusing is not the question: recommend one shared decision that the analyzers and the three two-sided fixes read. The implementation stays free. `squad/deferred/horizontal-whitespace-skip-copies.md` lists copies of the same loops, but not these seven; whatever the run removes from its list, it removes from the entry.

## Follow-up candidates

_None._
