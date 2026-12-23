Role: skeptic
Commit: a7d1ac896c353573c7d7eb3c28062dcc8118652b
Verdict: proceed

The rework holds, with one amendment before the tests: the formatter does **not** already remove every blank line that RH5022 will report. Behind `{ /** a */ // b` it keeps it, in front of every kind of content. FMT-BLANK-007 and answer 1 demand the removal, so nothing is open for the maintainer, but the change doc states the opposite and no example shows it (`Internal choices`, 1).

This handover adds to `02-skeptic.md`; what is not named here still holds. No prompt or handover carried an intended fix that I used.

A second correction reaches the maintainer: a rule that reports the comment behind the brace **exists** — RH5104, *Comments must be on their own line*, enabled by default, with a code fix. `00-lead.md` ("no rule reports a comment behind a brace"), the question behind answer 3B, follow-up F1, and the change doc say the opposite (`Premise`, `Follow-up candidates`).

## Premise

**RH5104 reports `{ // note` and `{ /* a */` today** (`scripts/apply-fix.sh --diagnostics-only RH5104`, LF and CRLF alike):

```csharp
class C
{ {|RH5104:// note|}
    int _x;

    void M(int a)
    { {|RH5104:/* a */|}
        a--;
    }
}
```

Its fix moves the comment above the brace, for `{ /* a⏎b */` as well:

```csharp
class C
// note
{
    int _x;
}
```

It does not report `{ /// a` and `{ /** a */`; behind `{ /** a */ // b` it reports a comment without offering a fix. The fix leaves the blank line below the brace, `{⏎⏎#region R`, which RH5022 reports already on `main`; so the two rules do not work against each other in either order, and answers 1, 1A, and 2C stay right. What is wrong are the statements of fact:

- change doc, *What*: "The comment behind the brace itself is not reported and not moved" — true only of RH5022 and the formatter;
- change doc, *The comment behind the brace gets a rule of its own*: a rule for `//` and `/* */` is there; only `///` and `/** */` behind a brace are unreported;
- `00-lead.md`, answers and F1.

The rest is settled (`00-lead.md`). Two more claims of the rework were checked by running them:

- **Wrong:** "In front of anything but a region directive it already removed it" (change doc, *What*), "The formatter removed it everywhere but in front of a region directive" (*Why*), and the matching sentence in `02-skeptic.md`, *Premise*. See `Mechanism and candidates`.
- **Right:** RH5404 is the one type-level fix whose result changes. RH5110 on a type with the blank line or without it, and RH5404 on the type around such a type, leave the gap below the nested or untouched brace as written, exactly as for `{`.

Conflicts, checked on 504 formatted files (24 brace contexts x 21 comment shapes, no blank line below the brace in the input): RH5020, RH5021, RH5023, RH5029, RH5030, RH5032, RH5002, RH8301, and RH8303 report nothing, and the formatter inserts no blank line below the brace's line, except in front of a region directive (the behavior this run changes). So no rule or phase asks for the deleted line back. RH7102, RH7103, RH7109, and RH2001, which remove or move the first member below the brace, leave no blank line there.

## Mechanism and candidates

**The formatter keeps the blank line when an ordinary comment follows a delimited documentation comment on the brace's line.** The documentation comment is leading trivia of the next token, so the removal behind an opening brace, which stops at the first trivia that is no blank line, does not reach the blank line, and the removal behind a documentation comment stops at the ordinary comment.

`scripts/format.sh --force`, two passes, stable. Input and output are the same:

```csharp
class C
{ /** a */ // b

    int _x;
}
```

Today RH5022 and RH8302 both stay silent here. After the change RH5022 reports it, so the formatter's output would carry a diagnostic that its own run never clears (FC-013, against SHARED-DIAG-010). Without the blank line in the input, the formatter inserts none.

Class, axes comment shape x content below x kind of brace:

| Comment behind the brace | Formatter, blank line below, not in front of a region directive |
|---|---|
| none, `// a`, `//// a`, `/* a */`, `/* a */ // b`, `/* a⏎b */`, `/* a⏎⏎b */`, `/* a⏎b */ // c` | removed |
| `/** a */`, `/** a⏎b */`, `/* a */ /** b */`, `/* a⏎b */ /** c */`, `/** a */ /** b */` | removed |
| `/// a`, `/** a */ /// b` | removed |
| `/** a */ // b`, `/** a */ /* b */` | **kept** |
| `/** a⏎b */ // c`, `/** a */ /* b⏎c */` | **kept** |
| `/* a */ /** b */ // c` | **kept** |

The five failing shapes fail in every context run: field, method, member with an attribute, member with a `///` comment, own-line comment, `#if`, empty type; enum; accessor list; namespace in front of a class and of a using directive; statement, `if`, declaration, own-line comment, and empty block; switch statement and switch expression; array and object initializer; lambda body. In front of `}` (`{ /** a */ // b⏎⏎}`), RH5024 already reports the formatter's output today.

Dispatch for the exemption of region directives: the formatter reads the line above the directive from the trivia (`BlankLineEditor.EnsureBlankLineBeforeRegionDirectives`), RH5031 and its fix from the text (`GetLineIndicesEndingWithToken`). Every comment shape of the table keeps or gets the blank line in front of a region directive today, on both surfaces, and all of them become exempt; the two exceptions are the `///` shapes in front of a member (below).

RH7303 and RH7310, blank line left below the brace: `02-skeptic.md` left RH7310 partly unrun. Run now, both fixes fail for exactly the same shapes: `/* a⏎b */`, `/* a⏎⏎b */`, `/* a⏎b */ // c`, `/* a⏎b */ /** c */`, `/** a⏎b */`, `/** a⏎b */ // c`, `/** a */ /* b⏎c */`. Every shape whose comments stay on the brace's own line holds.

## Breaking inputs

Failure classes added to those of `02-skeptic.md`: FC-012 (removal behind a brace against insertion in front of a region directive), FC-013 (above), FC-031 (the XML texts of `RegionDirectiveBlankLineUtilities` and `BlankLineEditor` say "with no comment behind it").

Of the table in `02-skeptic.md`, rows 1 to 13 and 17 to 20 hold. Rows 14, 15, 16, and 21 are replaced by rows 22 to 27. `⏎` is a line break; every row under LF and CRLF.

| # | Surface | Input | Expected | Existing test |
|---|---|---|---|---|
| 22 | RH5022 and fix | `{ // note⏎⏎#region R`, `{ // note⏎⏎#endregion // R`, `{ /* a⏎b */⏎⏎#region R`, `{ /** a */⏎⏎#region R` | reported; the fix deletes the line; RH5031 reports nothing on the result | none found |
| 23 | RH5022 and fix | `{ // note⏎⏎⏎#region R` | reported once by RH5022, the run goes in one application; RH5023 reports the second line | none found |
| 24 | RH5022 | `{ // note⏎// own⏎⏎#region R`, `{⏎// own⏎⏎#region R` | not reported | none found |
| 25 | RH5031 | `{ // note⏎#region R`, `{ // note⏎#endregion // R`, `{ /* a⏎b */⏎#region R`, `{ /** a */ // b⏎#region R` | not reported | `VerifyTrailingBraceCommentRemovesExemptionAndDisabledDirectivesAreNotReported` and `VerifyFixInsertsEmptyLineAboveDirective` pin the opposite; both change |
| 26 | RH5031 and fix | `{ // note⏎// own⏎#region R`, `{ /* a */ int _x;⏎#region R`, `{ /* a⏎b */ int _x;⏎#region R` | reported; the fix inserts the line | none found |
| 27 | RH5022, RH5031 in `Parse` **and** `None` | `{ /// a⏎⏎#region R` reported by RH5022; `{ /// a⏎#region R` silent; `{ /// a⏎/// b⏎⏎#region R` silent; `{ /// a⏎/// b⏎#region R` reported by RH5031 | the same in both modes | none found |
| 28 | Formatter | `{ /** a */ // b⏎⏎int _x;`, and the four other failing shapes of the class table; one context each for a block, an enum, an accessor list, and an initializer is enough, the kind of brace is one token test | blank line removed; second pass and RH5022 silent | none found; no test holds a documentation comment with an ordinary comment behind it on a brace's line |
| 29 | Formatter | `{ /** a */ // b⏎⏎}` | blank line removed; RH5024 silent | none found |
| 30 | Formatter | `{ /** a */ // b⏎⏎// own⏎int _x;` and `{ /** a */ // b⏎// own⏎int _x;` | both give the second form | none found |
| 31 | Formatter | the comment shapes `// a`, `/* a */`, `/* a⏎b */`, `/** a */`, `/** a⏎b */`, `/** a */ // b` in front of `#region R`, with 0, 1, and 2 blank lines | no blank line in all three; second pass unchanged; RH5022 and RH5031 silent | `EmptyRegionBelowBraceWithTrailingCommentGetsBlankLine` and the `{ // comment` test of `BlankLineRegionTests` pin the opposite for `//`; both change |
| 32 | Formatter | the same in front of `#endregion`, and in an enum and a namespace | as row 31 | none found |
| 33 | Formatter | `{ // note⏎// own⏎#region R`, `{ // note⏎/** own */⏎#region R` | exactly one blank line above the directive | none found with a comment behind the brace |
| 34 | Formatter | `class C { // note⏎⏎#region R` | the brace moves to its own line, then no blank line | none found |
| 35 | Formatter | `{ /// a⏎#region R⏎⏎int _x;` | `{⏎/// a⏎⏎#region R`, as today: the comment moves to a line of its own first | none found |
| 36 | Formatter | `{ /// a⏎⏎#region R⏎⏎#endregion // R⏎}` (no member, so the comment stays) | no blank line in front of `#region` | none found |
| 37 | RH5404 fix | `{ // note⏎⏎#region R` and `{ // note⏎#region R` in the reported type; the same in a type nested in it | reported type: no blank line in both; nested type: as written | none found |
| 38 | RH7303 and RH7310 fixes | the seven shapes listed above; other side `{ // note⏎// own⏎⏎#region R` | blank line gone; other side: stays | none found |

Row 26, third input, is the multi-line form the spec's `G` example leaves out: the last line of the comment holds code, so the brace does not end its line.

The spec author's list of tests whose expected values change is complete for the region cells: a multi-line search of `tests/` for a comment behind `{` followed by a region directive, blank and comment lines between them allowed, finds those four tests and `KeepsRegionDirectlyBelowCommentedOpeningBraceOfRewrittenFirstMember`, which keeps its value. No existing test pins the kept blank line of row 28.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5022 analyzer | must change |
| RH5022 fix, Fix All | must stay |
| RH5031 analyzer and fix | must change, through the shared decision; `02-skeptic.md` said must stay, which answer 1A overturned |
| RH5032, RH8302, and their fixes | must stay |
| Formatter, insertion in front of a region directive | must change |
| Formatter, removal below the brace | must change: in front of a region directive behind a documentation comment, and rows 28 to 30; no handover named the second part |
| RH7303, RH7310 fixes | must change |
| RH5404 fix | must stay; its result follows the formatter |
| RH5110, RH7101, RH7102, RH7103, RH7109, RH7309, RH2001 fixes | not involved; RH7309 withholds itself for a comment in the body outside a region block |
| `Reihitsu.Core` | must change: the shared decision |
| Rule pages, resources, CLI | must stay |

## Refuse option

For the class of row 28: leave the blank line and except the shape in RH5022. It is not cheaper — RH5022 would need a predicate for "documentation comment, then ordinary comment" — and it contradicts answer 1, which names "several on the line". Declaring the shape unsupported deletes no special case. Neither is recommended. The shape is rare (no hit in `src/`; `thoenissen/Scruffy` was not searched), and the removal is a cheap check of the trivia on the brace's line.

For the rest of the rework: none; the answers are given.

## Output questions

_None._ The class of row 28 is decided twice: FMT-BLANK-007 on `main` demands the removal of "every blank line directly after an opening brace", and answer 1, for every comment kind behind the brace, gives exactly this output. The lead records it as an answered pattern, and the PR lists it with input and output, because it is a change of formatter output the maintainer was told does not exist ("the formatter already removes exactly the reported lines", question 1).

## Internal choices

1. **The change doc misses the formatter change of row 28.** Correct the two sentences quoted under `Premise`, list the shape under *Visible output changes* (before: unchanged; after: blank line removed), and add it as an example to FMT-BLANK-007, whose statement already covers it. FMT-BLANK-010 needs no change: the line behind the documentation comment continues, so it does not decide the blank line.
2. **FMT-BLANK-010 does not say on which lines "directly below an opening brace with the comment behind it" is read.** Read on the input, `{ /// a⏎#region R⏎⏎int _x;` would get no blank line; the formatter first moves the comment to its own line and then writes `{⏎/// a⏎⏎#region R` (row 35). The spec's introduction ("on the lines the output keeps") decides it. Recommendation: add half a sentence or the example of row 35, so nobody reads the exemption of SHARED-BLANK-010, example `E`, into the formatter's output. No visible output changes.
3. **Boundaries stated by cause (question 12):** SHARED-BLANK-010 states the cause — the first line break behind the brace outside a delimited comment — and covers every shape run here. SHARED-BLANK-005, SHARED-FIX-007, RH5022-001, and RH8302-002 refer to it. The list "code, a comment, or a directive" in RH5022-001 is illustrative. No restatement needed.
4. **Change doc on the comment itself:** name RH5104 instead of a new rule, in the two places quoted under `Premise`.
5. **Moving "directly below" into SHARED-BLANK, RH8302 staying silent in front of a region directive, unchanged rule pages:** agree with all three.

## Issue goals

As in `02-skeptic.md`; the region exception named there is overturned by answer 1A.

## Architecture findings

Extends decision 2 of `00-lead.md`, no new finding of its own. Inside the formatter, "what stands directly below the brace" is read in two places that disagree today: the removal (`BlankLineTokenCleanupRewriter.VisitToken` with `RemoveLeadingBlankLines` and `RemoveBlankLinesAfterDocumentationComment`), which looks at the first leading trivia, and the insertion in front of a region directive (`BlankLineEditor.EnsureBlankLineBeforeRegionDirectives`), which looks at the brace's trailing trivia only. Neither sees a documentation comment on the brace's line as part of that line. Both have to give SHARED-BLANK-010's answer; if only the insertion changes, row 31 fails for `{ /** a */ // b⏎⏎#region R`, where the author's blank line stays. The input that shows the disagreement is rows 28 and 31.

## Follow-up candidates

**F1 must not be filed as recorded.** RH5104 already reports `//` and `/* */` behind an opening brace and moves them. Answer 3B was given on the wrong fact, so the lead corrects it to the maintainer; what is left of F1 is whether `///` and `/** */` behind a brace are to be reported too, and which rule would do it. This does not block the run: answer 3B limits it to the blank lines either way.

A new one, same mechanism in front of another token, outside the run's issue: a documentation comment with an ordinary comment behind it on the line of a **statement**, in front of a closing brace. The formatter leaves this unchanged, and RH5024 reports the blank line (LF and CRLF), against FMT-BLANK-007:

```csharp
class C
{
    void M(int a)
    {
        a++; /** d */ // b

    }
}
```

It damages no user code; no corpus hit in `src/`; `thoenissen/Scruffy` was not searched. For the filter: rare shape, so the deferred register, unless the implementer's change for row 28 closes it anyway; then a test for it belongs in this run.
