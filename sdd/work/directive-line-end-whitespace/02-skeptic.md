Role: skeptic
Commit: 3901086 (production code as on `main` at 1787428)
Verdict: #960: proceed; #1579: proceed

No output question is open. Five amendments of the draft, all internal, stand under *Whole run*, *Internal choices*. In every fixture, `···` stands for three spaces and `→` for a tab at a line's end. The compiler's trees below were read from Roslyn 5.13.0 (the repository's `RoslynVersion`) with a throwaway syntax dump.

## thoenissen/Reihitsu#960

### Premise

Real. The CLI reaches it. `scripts/format.sh --force <dir>` keeps the spaces on every one of these lines, and `#nullable enable→` becomes `#nullable enable` plus four spaces; a second run changes nothing. No file under `src/`, `tests/`, or `scripts/` holds the shape as a source line (`rg` for a directive line ending in a space or tab: no hit).

```csharp
#define X···
#undef Y···
#nullable enable···
#pragma warning disable CS0169···
#pragma checksum "a.cs" "{406EA660-64CF-4C82-B6F0-42D48172A799}" "ab"···
#line 5 "a.cs"···
#line default···
#line (1, 1) - (5, 60) 10 "p.cs"···
#line hidden···
#if X···
#elif Y···
#else···
#endif···
#warning a  b···
#warning···
class C
{
    int x;
}
```

Code fixes reach it too: RH5404, RH5205, RH5111, RH3202, RH2001, RH5408, and RH5412, each run with `scripts/apply-fix.sh` on a construct with a directive line behind its first token, are `fixed` under LF and CRLF and keep the whitespace on the directive line.

### Mechanism and candidates

_N/A as a bug._ For the class: the whitespace at a directive line's end never stands in front of an `EndOfLineTrivia` in a token's own list, because the directive is structured trivia of the next token, which `CleanupPhase` does not enter (`TokenRewriter`, `visitIntoStructuredTrivia: false`). The defining types are `DirectiveTriviaSyntax` and the part of it that carries the whitespace; the carriers are listed under *Whole run*.

### Issue goals

- "Message text of `#region`, `#endregion`, `#error`, and `#warning` stays as FMT-CLEAN-003 protects it": drop. FMT-CLEAN-003 is retired, region lines already end at their text (FMT-REGION-004, FMT-REGION-007), and #1579 with answer 7 of `sdd/changes/2026-11/region-directive-separator.md` ("trailing whitespace is always removed"; other directives are the follow-up) decides the rest. It changes visible output, and that answer covers it. I read the answer: it says what the spec author reports.
- The list of nine directives: replace by the cause, as the draft does. The list misses `#pragma foo bar···` and `#pragma···`.
- "Squad lane: bug fix": stale.

## thoenissen/Reihitsu#1579

### Premise

Real for `#warning` in every branch, and for `#error` only in a branch the build does not compile. An active `#error` is CS1029, so the CLI skips the file. `#if NEVER` / `#error no···` / `#endif` is formatted and keeps its spaces today.

The issue's explanation is wrong, not its result: the whitespace is not trivia of its own but the end of the `PreprocessingMessageTrivia` text (`'a  b   '`). Behind `#warning···` without a message it is whitespace trivia of the keyword.

### Mechanism and candidates

_N/A as a bug._ See #960 and the carriers under *Whole run*.

### Issue goals

- "the free text of other directives included": keep; the free text is what the compiler skips (`#pragma foo bar···`) and the `//` comment (answered, option A).
- "Affected surface: whole-document formatting and the CLI": too narrow. Code fixes change as well; that is answered (option A of the code-fix question).

## Whole run

### Breaking inputs

Failure classes that reach the change: FC-002 (region exclusion, target's leading trivia), FC-003, FC-010, FC-013, FC-016, FC-017, FC-027 (nested `#if`), FC-028 (entry points), FC-031, FC-035. FC-046 has one cell: a file with several thousand directive lines, because `ReplaceTokens`/`ReplaceTrivia` over a set grows with the square of the set, as the summary of `TokenRewriter` states. FC-004 and the gap matrices do not apply: no token or trivia is removed or moved across a gap. No matrix of *Matrices for every change* has its condition met, apart from the cost cell.

**Where the whitespace stands** (every member compiles, or parses without an error, and the CLI formats the file):

| # | Carrier | Input | Test today |
|---|---|---|---|
| 1 | whitespace trivia behind the last token | `#if X···`, `#line 5 "a.cs"···`, and the block under #960 | `WhitespaceBehindAnEndIfThatEndsTheFileIsKept` pins the old output for `#endif···` at the end of the file; otherwise none found |
| 2 | the same, with zero-width missing tokens behind it, so the token in front of the end-of-directive token carries nothing | `#pragma···`, `#pragma warning···` | none found |
| 3 | the message text | `#warning a  b···`, `#warning x→`, `#warning a // c···` (here `// c` is message text) | none found |
| 4 | whitespace trivia behind the keyword of a message directive without a message | `#warning···` | none found |
| 5 | trailing trivia of the last skipped token | `#pragma foo bar···`, `#pragma warning disable CS0169 /* c */···`, and in an inactive branch `#nullable enable x···`, `#line zz···` | none found |
| 6 | text of a comment behind the last token | `#if X // why···`, `#nullable enable //···` (becomes `//`), `#endif /// doc→·` (`///` is an ordinary `//` comment there) | none found |
| 7 | text of a comment behind the last **skipped** token | `#pragma foo bar // c···` | none found |
| 8 | the text of a token | `#pragma foo "a···`, `#pragma warning disable "a···`, `#pragma foo @"a···`, `#pragma foo $"a···`, and in an inactive branch `#:package x···` | none found; see internal choice 1 |
| 9 | the message text of an inactive `#!` | `#if NEVER` / `#!abc···` / `#endif` | none found; see internal choice 1 |

The other axes:

- **Branch:** active; inactive (`#if NEVER`); an `#if A···` / `#endif···` pair nested in an inactive branch. In an inactive branch, `#define Q···`, `#undef Q···`, `#error no···`, `#warning w···`, `#pragma foo···`, `#r "a"···`, and `#load "a"···` parse without an error and are formatted.
- **Line end:** LF; CRLF; end of the file (`…CS0169···`, `#warning a···`, `… // c·→·`, each without a line break).
- **Whitespace:** spaces; a tab (four spaces when it reaches the cleanup phase as trivia, a tab inside message and comment text); a form feed, U+00A0, U+3000. All of these are whitespace trivia behind a token, and part of the text behind a message or in a comment.
- **Entry point:** whole document; a target with the directive line inside; the directive line above the target (stays); a directive line above a part and one inside a part of the layout-only mode; the directive line below the target (stays). The RH5404 input below holds the last four.
- **Boundaries that keep their whitespace:** a disabled text line; `int y; // note···`; a line `#if X···` inside a raw string; a region line at node level.

RH5404 on the following input is `fixed` under LF and CRLF today. The whitespace stays on every directive line, and `#endregion→` becomes `#endregion····`:

```csharp
#pragma warning disable CS0169···
class C { int _a;
#if NEVER···
#:x···
#!y···
#pragma foo "a···
#endif // z···
    int _b;
#region R→
#endregion→
}
#pragma warning restore CS0169···
```

RH5404 on `class C { void M() {` with these body lines shows a part's inside: `int x;···` loses its spaces today, so the FMT-PIPE-035 wording for code lines is a clarification, as the spec author says; the directive lines keep theirs, and `#endif→` becomes `#endif····`.

```csharp
class C { void M() {
#pragma warning disable CS0168···
        int x;···
#warning a  b···
#if DEBUG // c···
        int y;···
#endif→
    }
}
```

**The region exclusion holds as a boundary.** I looked for a region line the region phase skips in a document the CLI formats. An unpaired region directive in an inactive branch (`#region` without `#endregion`, the reverse, and one in each of two `#if NEVER` groups) is CS1038 or CS1027, and the file is skipped. Pairs inside one branch are formatted and lose the whitespace. So no region line keeps it in a formatted document.

Existing tests that already pin a boundary: `KeepsDisabledTextAndLiteralsWhileCleaningTheCodeAroundThem` and `WhitespaceCleanupTests` (disabled text, literals, comments, FMT-CLEAN-004); `ReihitsuFormatterNodeRegionTests` (region lines at node level); `DirectiveOnlyFileIsUnchanged` (one directive line, no whitespace, no blank lines). For FMT-CLEAN-007, `#pragma warning restore CS0169···` followed by two blank lines loses the blank lines and keeps the line break today, as the draft now says.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `CleanupPhase` | must change; the only owner |
| `PreparationPhase/TabReplacement`, `RegionFormattingPhase` | must stay |
| Every other phase | must stay; the whitespace survives all of them today |
| Layout-only mode (`KeptParts`, `KeptLinesAbove`) | must stay: `FormattingPipeline.KeepParts` restores nothing behind the cleanup phase, so the kept lines do not bring the whitespace back |
| Entry points of `ReihitsuFormatter` | must stay; none has to predict anything, the target's leading trivia is written back from the document |
| Code fixes, Fix All | no code change; results change with the cleanup phase. No fix compares a directive's text with the formatter's output (the RH2001 comparison runs before formatting) |
| RH5602 | must stay. It reports every line of the class today, the `//` comment and carriers 8 and 9 included, so the change removes a standing diagnostic from formatted files (FC-013) |
| `Reihitsu.Core` | not involved. `TriviaListUtilities.RemoveTrailingWhitespace` in the formatter already removes whitespace trivia from a list's end; the deferred entry `trailing-whitespace-trim-copies.md` lists its copies, and this run should not add one |
| CLI, Playground | no code change |
| Rule pages, CLI README | not involved; none describes directive line ends |
| Tests | `WhitespaceBehindAnEndIfThatEndsTheFileIsKept` changes; `PipelineInvariantTests` compares directives trimmed and stays |

### Refuse option

Leave directive lines as written, which is today's non-goal: no code, but every formatted file with such a line keeps an RH5602 diagnostic. The input is not a rare construct — any directive line can end in whitespace — and the maintainer has decided for removal, so I do not recommend it. Removing only whitespace trivia, not the end of a message or a comment, is narrower and contradicts the answers. Declaring the shape unsupported would refuse whole files for invisible whitespace and delete no special case; it is no option. A refusal is right for carrier 8 alone (internal choice 1). I found no guard the change needs beyond the region exclusion.

### Output questions

_None._ The answers and answer 7 decide every reached case apart from carrier 8, which is a rare class left as written (`sdd/policy.md`, *Code-fix coverage*).

### Internal choices

1. **The third condition of FMT-CLEAN-011 is partly a list, and its reason is wrong.** It leaves `#!` and `#:` lines and unclosed strings undecided; the handover's reason is that the CLI skips such files. That holds for active `#!` (CS9314) and `#:` (CS9298) lines only. In an inactive branch both parse without an error, and the CLI formats the file:

   ```csharp
   #if NEVER
   #:package x···
   #!abc···
   #endif
   class C
   {
       int x;
   }
   ```

   `#pragma foo "a···` is also formatted. A caller reaches all of them, so the spec has to decide them. The cause the code sees is whether the whitespace lies inside a token's text. `#:package x···` is one (`StringLiteralToken 'package x   '`), an unclosed string is one, and `#!abc···` is not: its text is a message, as for `#warning`. Recommendation: drop the sentence about `#!` and `#:`, so the main statement covers `#!`; state that whitespace inside a token's own text **stays as written**, with the unclosed string and the text behind `#:` as examples; and name the class under `Review notes`. Consequence: RH5602 still reports those lines, and its own fix removes the whitespace. The alternative is to delete the condition and trim the token text as well; it is as good if it costs no code of its own.
2. **The change doc's list of affected fixes is incomplete.** It omits RH2001, RH5408, RH5412 to RH5416, and RH5418. All of them format through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` or its base class. Run and `fixed` with the whitespace kept today: RH2001 (a `#pragma`, an `#if X···`, and an `#endif // c···` line inside the property's `new List<int> { … }` value), RH5408 and RH5412 (`#pragma warning disable CS0169···` between two attribute lists). RH5413 to RH5416 and RH5418 share the base class of RH5412 and were not run. Recommendation: keep the sentence that states the cause and drop the list, or complete it. RH7101 is rightly absent: with a `#pragma` between two attribute lists it is `no-fix-offered`.
3. **Wrong reference.** FMT-CLEAN-011 and the change doc cite FMT-PIPE-017 for writing back the target's leading trivia as it stands. FMT-PIPE-018 states that; FMT-PIPE-017 only points to it. The `Uses` row of `cleanup.md` changes with it.
4. **"As written" is not exact for region lines at node level.** `#endregion→` becomes `#endregion····` there today (first RH5404 run above), because the tab replacement runs for every entry point; FMT-PIPE-028 and FMT-TAB-002 demand it, unchanged. FMT-CLEAN-011, *Not a region directive*, and the change doc say the lines stay as written. Recommendation: say that the whitespace at their end is not removed. No output changes.
5. **RH5602-001 in this run.** The change doc argues with "RH5602 reports the whitespace on every directive line", while RH5602-001 names only tokens "outside directives". Recommendation: take the spec author's follow-up candidate into this run as an adjacent clarification: one sentence, and the requirement tag on `VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective`. The analyzer does not change. `--diagnostics-only RH5602` confirmed the report for `#if X // why···`, `#endif /// doc→·`, `#pragma foo "a···`, `#pragma foo bar···`, `#warning a // c···`, inactive `#:package x···` and `#!abc···`, and `#region a···`, and none for disabled text and for `int x; // c···`.

Checked and right as drafted: the wording by cause of the main statement (carriers 1 to 7 are all covered), the changes to FMT-CLEAN-004, -005, and -007, FMT-TAB-002, FMT-PIPE-002, -015, -035, and -037, and SHARED-FIX-003. I found no other spec that keeps the whitespace at a directive line's end.

### Architecture findings

_None._ The region phase and the cleanup phase split the line ends by directive kind, and neither decides the other's.

### Follow-up candidates

_None_ of my own. The spec author's RH5602-001 candidate: internal choice 5.
