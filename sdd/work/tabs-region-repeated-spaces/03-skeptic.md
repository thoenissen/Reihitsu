Role: skeptic
Commit: 4ba23726
Verdict: output question

The change itself should proceed as answered. Two of the author's output questions stay open, the first with new facts; one is new. One spec requirement was missed (FMT-PIPE-037, *Spec findings*). The prompt carried no intended fix.

`→` marks a tab. "Run" means `scripts/apply-fix.sh`, `scripts/format.sh`, or `scripts/compile-fixture.sh` on fixtures outside the repository.

## Premise

Real for all five rules, and reachable: each is an ordinary analyzer run (`dotnet build`, IDE) over text a user can write. No regression is claimed.

- **RH5601**: 19 fixtures with a tab in front of a later `///` line give no diagnostic. `FormattingTextAnalysisUtilities.GetReportedTabs` leaves out every comment trivia as a whole, and a run of `///` lines is one trivia when documentation comments are parsed.
- **The verdict depends on the project today**, now run and not only read: `GetReportedTabs` on the same files parsed with `DocumentationMode.None` returns every one of these tabs, those of output question 1 included; with `Parse` and `Diagnose` it returns none.
- **RH6004** matches the text `#region`/`#endregion`; **RH7302** cuts seven characters off the directive's text. `# region Fields` is reported by both.
- **RH6005** accepts any whitespace trivia; **RH6021** reads the one character next to the colon.

The author's claim about a no-break space holds: `operator<U+00A0>-` compiles, RH6005 is silent today, RH6021 reports the same character next to its colon, and the formatter writes one space for both.

## Mechanism and candidates

_N/A._ (Behavior change.)

## Breaking inputs

Classes that reach the change: FC-001, FC-002, FC-003, FC-007, FC-008, FC-013, FC-015, FC-016, FC-019, FC-031, FC-032, FC-046. "None" means no existing test found by search.

**RH5601, dispatch: `GetReportedTabs` → `GetCodeSpans` (the exterior marker trivia of a `///` comment)**

| Candidate | Expected | Existing test |
|---|---|---|
| Later line, in `None`, `Parse`, and `Diagnose` | reported, the same in all three | `None` only as a withheld fix (`NoFixIsOfferedForATabInFrontOfALaterDocumentationCommentLineThatIsNotParsed`, RH5404) |
| Spaces and a tab mixed, two tabs, in front of a later `///` | each tab reported | none |
| Later line inside an attribute value (`<param name="x⏎→/// ">`), inside `<code>`, inside CDATA, and in an element without an end tag | marker's tab reported | none |
| Tab behind the `///` on the same line (`→///→x`) | only the first is reported | none |
| Comment on lines of its own in front of a statement, an argument, a `}`, a namespace, the end of the file (no final line break), behind an attribute list, behind a `#pragma`, and in a hole of an interpolated string | reported | none |
| Earlier `///` comment detached by a `//` comment, both with tabs | reported in both | none |
| Comment behind code that documents the declaration below: field, enum member, behind `/* a */` | reported | none |
| Comment behind a type's `{` that documents the first member | reported | none |
| Later line of `/** */` and `/* */`; disabled text | not reported | `FixIsOfferedForATabRH5601DoesNotReport` (RH5103) |
| CRLF; Fix All over several later lines | as LF | none for a later line |
| Many later `///` lines with tabs in one comment (FC-046) | linear | `ReportedTabCheckCostTests` covers ordinary comment lines, not one long `///` run |

`TabReplacementPhaseTests.TabInFrontOfDocumentationCommentContinuationLineIsKept` and `PhaseColumnOwnershipTests.TabInFrontOfDocumentationContinuationLineIsReplacedByTheIndentationPhase` pin what the formatter's first phase does with the marker's tab; answer A to question 1 can touch them. The final output they pin does not change.

**RH6005, gap axes**

| Candidate | Expected | Existing test |
|---|---|---|
| Binary, unary, `true`/`false`, `checked`, conversion, `static abstract`, explicit interface implementation, `operator  +=`, an operator in an `extension` block; each with two spaces | reported; all compile, none reported today, the formatter writes one space in each | none |
| One form feed, one no-break space, and `U+2003` as the whole gap; one space plus one of them | reported, fix writes one space | none (RH6002 has the form feed) |
| Two spaces, then a line break; then `///`, `//`, `/* */`; a `#pragma` on the next line | not reported | with no or one space only |
| Two reported operators on one line, Fix All (FC-008, FC-026) | both fixed | none |

**RH6021, gap axes** — each side × (none, one space, two spaces, space + tab, tab + space, one form feed, form feed + space, line break, comment) with the other side right and wrong

| Candidate | Expected | Existing test |
|---|---|---|
| `C<FF> : B` and `C<NBSP> : B` (other whitespace, then a space) | reported; today silent | none |
| `C<FF>: B` | stays reported and fixed | none |
| `struct`, `interface`, `record`, `record struct`, `enum`, primary constructor with base arguments, `: base(…)`, `: this(…)`, a base list in front of `where`; two spaces | reported; the formatter writes one space in each | single missing space only |
| `/* c */  :  B` | reported for the right side only; no fix, the comment shares the line | `VerifyACommentOnTheLineOfTheColonWithholdsTheFix` for a missing space |
| `:  ⏎B`, two spaces in front of a line break | not reported for that side | none |

**RH6004**: `# region` between members, in a method body, in a taken `# if`, and in a branch the compiler skips; `#→region`; `# nullable`, `# if`, `# endif`, `# pragma` stay reported. Existing: `VerifyRegionsDoNotProduceDiagnostics` without a gap.

**RH7302**: a gap of one and of several spaces; no description; `# region // values`; description with spaces around it; `#if false`; `# region` paired with `#endregion` and the reverse; `#→region` (fix withheld). Existing for a gap: `PrescribedNameBehindWhitespaceIsNotReported` only. The fix is right today for every gap run, `#  endregion   //   members` and a disabled branch included.

`# region` in RH7301, RH7304, RH7306, RH7307, RH7308, and RH7311 gives the same result as `#region` (run on one file in both spellings), so SHARED-REGDESC-001's new sentence states what the code does; RH7309 and RH7303 reported nothing in that file.

**Matrices.** *Trivia in a gap*: covered above for both spacing rules; a directive always has a line break in front of it, so it never stands in a judged gap. *Parents of the handled node*: the declaration kinds above. *Cost on the analyzer path*: the last RH5601 row. The other matrices do not apply: nothing removes a token, moves a declaration, or builds nodes.

**FC-007, unchanged by this run.** In `:base(1,⏎      2)` the RH6021 fix moves `base(` and leaves the wrapped `2)` in its column, today as after the change. RH6021-004 states "that side only", so it is specified; the wider report only reaches it more often. No action.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `GetReportedTabs` (`Reihitsu.Core`) | must change; the only definition, read by the analyzer, its fix, and the withholding of every other fix |
| RH5601 fix | must stay; it follows the analyzer |
| RH8304 fix | must change: one space for the copied tab |
| RH8305, RH8307 fixes | must stay: run on six comments whose first line begins inside a `/* */` comment or a verbatim string, neither offers a fix, as the change doc says |
| RH6005 analyzer and fix | must change; the fix inserts today and has to replace the gap |
| RH6021 | must change in `DetermineLineBreakTolerantSpacing`, whose only two callers are RH6021's analyzer and fix |
| RH6004, RH7302 analyzers | must change; their fixes stay |
| Formatter | must stay, except under answer A to question 1 |
| Rule pages | RH6005 (question 2); the other four are right as they stand |
| Resources, package README | question 3 only |

## Spec findings

1. **FMT-PIPE-037 is stale and missing from the diff** (`sdd/specs/formatter/pipeline.md`, line 2366): it says the whitespace in front of a line above a part holds a tab only inside a comment or disabled text, and that the whitespace in front of a later line's `///` "is such a place". Under answer 1A that tab withholds the caller's fix. Three of the RH5404 tests that change are tagged with it.
2. **RH6005-001 and RH6021-001 state the cause and then a list that misses members**: "anything other than exactly one space: no whitespace at all, more than one space, or a tab". A gap of one form feed or one no-break space is none of the three. The cause is "whitespace other than exactly one space character, or none"; the list should read as examples. RH6005-004 and RH6021-004 already say "the whole gap".
3. **RH5601-001 and SHARED-DIAG-003 name two kinds of `///` comment** ("starts its line or documents a declaration"). The cause is the marker: every later line starts with a `///` of its own. The one member the list leaves out is output question 1; under A both become "every line of a `///` comment".

## Refuse option

- **All five rules, unchanged**: costs nothing and was rejected by the maintainer.
- **RH5601, later lines**: withholding only its fix saves nothing; the other fixes would stay withheld with no way out.
- **RH6005/RH6021 for a gap of other whitespace** (rare): leaving it unreported saves nothing, since judging "not exactly one space" is the shorter check. `FormattingTextAnalysisUtilities.IsOperatorGapViolation` looks like the owner but treats a form feed as no violation, so using it as it stands would drop a report RH6021 makes today.
- **Declaring unsupported, considered for question 1 and not available.** Shape: a `///` comment that documents nothing, starts behind code, and has a later line. The formatter itself writes the shape: `{ /// one`, a blank line, `/// two` becomes `{ /// one⏎/// two` (run), and sorting using directives can do it as well (FMT-USING-010). A shape a phase produces cannot be declared (`sdd/policy.md`; FC-038).

## Output questions

### 1 · RH5601 · Tab characters must not be used, and the formatter — a tab in front of a later line of a `///` comment that starts behind code and documents nothing

The author's question 1 (`02-spec-author.md`) stands, with these corrections before it is asked:

- *Before* is now measured: where the project does not parse documentation comments, RH5601 **does** report this tab today; where it does, it does not.
- The list "a comment that starts behind code and documents the declaration below it is decided" needs its other side. This comment stands in front of a declaration and still documents nothing, because a `//` comment detaches it, so it belongs to the question:

```csharp
class C
{
    int _a; /// one
→/// two

    // x
    /// <summary>
    /// S
    /// </summary>
    int _b;
}
```

After, A: the tab is reported; the fix and the formatter write four spaces. After, B: not reported, and the formatter leaves it. After, C: reported and fixed as in A, and the formatter leaves it.

Recommendation: **A**, more firmly than the author. B makes RH5601 silent where it reports today in a project that does not parse documentation comments, or keeps the verdict dependent on that setting, which is what the maintainer's answer to the first question removed. C lets the formatter keep what RH5601 reports, which SHARED-DIAG-010 forbids. A costs a small addition to the formatter's tab replacement, which already runs before every phase that reads a column; it changes FMT-DOC-003, FMT-TAB-003, and FMT-PIPE-019. Complete list of places seen: behind a statement, a using directive, an element of a list, a chain link or a clause, a `/* */` comment, a method's `{`, the last `}` of the file, and in an interpolation hole.

### 2 · The rule page of RH6005 — *How to fix it*

The author's question 2. Recommendation: **A**, as drafted.

### 3 · RH6005 · Operator keyword must be followed by space — the message for repeated spaces

Input:

```csharp
class C
{
    public static C operator  -(C a, C b) => a;
}
```

Before (`main`): not reported. The rule's title and message are `Operator keyword must be followed by space`.

After, A (recommended): reported, and the title and message of the rule, also on its page, read for every report:

```text
Operator keyword must be followed by exactly one space
```

After, B: reported with the text unchanged:

```text
Operator keyword must be followed by space
```

Why A: the keyword is followed by space here, so the old text names no fault; it is the reason the author gives for changing the page's *How to fix it*. RH6021's text, `Colons must be spaced correctly`, fits both cases and stays.

Raised because the author states that no diagnostic text changes, while the newly reported inputs make this one wrong. A touches the two resource entries, the rule-page heading, the package README row, and the headings of the specs that quote the title.

## Internal choices

- **"Exactly one space" also covers other whitespace** (decision 2 in `00-lead.md`): confirmed by the runs above. Consequence of the narrower reading: RH6021 would stop reporting `C<FF>: B`. Keep the wide one.
- **Changing the requirements in place, without new IDs**: agreed.
- **`general-notes.md`, *Files with tab characters***: "A tab inside a string or a comment does not matter" can be read to include the space between two `///` lines. It is not false, and RH5601 marks the tab. Leave it.
- **What identifies a region directive in RH6004**: the directive's kind or the text behind `#`. They differ only for a misspelled `#regionfoo`, which does not compile (CS1024). Use the kind.

## Issue goals

- Every goal serves the purpose and none is dropped.
- The issue's *Preferred Compliant Example* and its reasoning "agree with the formatter" are out of date for `# region`: the formatter writes `#region` (FMT-REGION-007). After this change, `# region Fields` is clean for RH6004 and RH7302 and the formatter still changes it. That is the allowed direction (P11), and the gap behind `#` is a different construct than the indentation RH6004 judges and the name RH7302 judges, so neither rule is to be widened for it. No visible effect on this run.
- Its change-doc list is incomplete (RH6004-001, RH6005-004, RH6021-004, the shared specs); the draft has them.

## Architecture findings

- **The description of a region is read in two places.** RH7302's analyzer cuts it out of the directive's text at a fixed offset, while its own fix, its prescribed-name check, and RH7301, RH7306 to RH7309, and RH7311 read `RegionDirectiveUtilities.GetRegionDescription`. Input that shows the disagreement: `# region Fields`, reported without a fix. This is the cause of the issue's RH7302 part; reading the owner removes the copy and is smaller than repairing the offset.

## Follow-up candidates

- The author's `startIndex cannot be larger than length of string` candidate: no user code damaged, no corpus hit; a sighting for `squad/deferred/doc-comment-in-lambda-in-nested-interpolation-hole.md`. Reproduced with `scripts/format.sh`; the same comment in a hole of a `$"…"` string formats without an error.
- None of its own.
