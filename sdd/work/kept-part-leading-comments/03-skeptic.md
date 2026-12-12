Role: skeptic
Commit: d6b1842
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I checked the spec diff and the change doc against `origin/main` (merge base dc12bb4), the handovers 00 to 02, and the issue thoenissen/Reihitsu#2181 with its one comment. That comment carries the agent footer, so it is agent text and no maintainer clarification. I did not reopen the shape answers 1A and 2A. The findings below are amendments to the draft and candidate inputs for the tests. None of them blocks the run, and none needs a new answer from the maintainer.

## Premise

Real, and a caller reaches it. The caller is the RH5404 code fix, run in the IDE through the analyzer package. `RH5404ElementMustNotBeOnSingleLineCodeFixProvider` passes the type declaration as the target and its members as parts to `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`. The lines above a member are the leading trivia of the member's first token, and the phases lay that trivia out. The fixes of RH5403, RH5417, and RH5305 reach the same case in the same way. CLI and whole-document formatting do not reach it, because they have no layout-only mode, and their output does not change.

Measured on this branch (d6b1842, no production change) with `scripts/apply-fix.sh RH5404 /tmp/sk2181/rh5404`: 20 fixed, LF and CRLF identical. The issue's input `a01_issue.cs`:

```csharp
class K
{
    /// <summary>x</summary>
    int _a; }
```

gives today:

```csharp
class K
{
    /// <summary>
    /// x
    /// </summary>
    int _a;
}
```

This matches the intake check in `00-lead.md` and the issue's "Today's output". It is a behavior change, not a bug. Before this change, FMT-PIPE-035 (*A part's code*) explicitly gave the trivia in front of a part to the phases, so today's output follows the spec.

### Severity (question 9)

The issue's own example is a rare input by the repository's definition (`sdd/policy.md`, *Special cases do not grow the source*). A one-line summary breaks another rule. `scripts/apply-fix.sh --diagnostics-only RH8305 /tmp/sk2181/after5204` reports `b03_issue_after.cs(3,9)-(3,29): RH8305: Summary element must span at least three lines` on the result 1A gives, and RH8305 has a Fix All fix. Today the RH5404 fix corrects RH8305 as a side effect. Under 1A, the user runs the RH8305 fix as a second step.

Most other visible differences are also on lines that another rule already reports:

- A comment line in column 0 above a member that RH5204 checks: `/tmp/sk2181/r5204b/h01.cs(4,1)-(4,14): RH5204`.
- A misplaced `#region`: RH5204 and RH7304.
- A misindented comment above a member that starts with a modifier: RH5204-002.

The difference is real and not rare in these cases:

- A comment line in another column than its part, above a part whose line RH5204 does not check. That covers an element of a collection expression, an expression statement such as `x--;`, and a member without a modifier. `int _a;` and `void M() { }` were not checked in `/tmp/sk2181/r5204/c03.cs` or `/tmp/sk2181/after5204/b01_a02_after.cs`.
- An indented directive other than a region directive, such as `#pragma`. RH5204 does not report it (`h01.cs`, line 8).

Where a comment line already stands in its part's column, 1A and today give the same output. For RH5305, the existing test `VerifyFixLeavesNoBlankLineAboveTheFirstCommentOfTheCollectionExpression` pins that: `// first` moves with `1`, the same as today.

So the change is narrower in effect than the issue's framing suggests. The maintainer chose 1A and 2A after seeing the issue's example, and the reason they gave ("the fix changes only the code its diagnostic is about") does not depend on how rare the input is. I recommend going ahead. The PR's review notes can state that the headline example is an RH8305 case.

## Mechanism and candidates

_N/A._ This is a behavior change. The dispatch that decides the reach of the change is the set of code-fix providers that call `ConstructPartsCodeFixUtilities` (from `rg -l ConstructPartsCodeFixUtilities src`): RH5101, RH5102, **RH5107**, **RH5109**, RH5303, RH5304, RH5305, RH5306, RH5307, RH5308, RH5403, RH5404, RH5417.

- **The list is incomplete.** RH5107 and RH5109 are missing from the change doc's paragraph on which rules reach the change, and from the "complete list" of `01-spec-author.md`. Neither reaches the case. RH5107-004 and RH5109-004 withhold the fix for any comment or directive in the parameter list, including one in front of a parameter. The change doc's statement that the list is complete is still wrong. Amend the change doc to name RH5107 and RH5109 next to RH5101 and RH5102. This is internal, and no output changes.
- **Rules that do reach it:** RH5305, RH5403, RH5404, RH5417, with SHARED-FIX-013 carrying the rule. RH5303 and RH5304 are the stated exceptions.

## Breaking inputs

Failure classes that reach the change: FC-001, FC-002, FC-003 (both sides of every boundary in FMT-PIPE-037), FC-004 and FC-005 (no line above may be dropped or relocated, and a guard for comments is not a guard for directives), FC-007 (another RH diagnostic in the fixed span, see the first row below), FC-010 and FC-017 (LF and CRLF, convergence after one application), FC-019 to FC-021, FC-033 (the harness must not normalize tabs or line endings), FC-035 (expected values from the requirements, not from a patched run), FC-040 (documentation mode), and FC-044 (the tab guard must not predict the shift).

The matrices that apply:

- **Trivia in a gap**: the change moves trivia in the gap in front of each part.
- **Documentation-comment ownership**: the change moves a declaration's leading trivia with it. The positions inside the part (between attribute lists, between attributes and modifiers, between modifiers) are part code that the change does not touch. Its cells are: `///` and `/** */`, in front of the first attribute list and in front of a declaration with no attributes or modifiers, with the comment parsed as structured trivia and not parsed.
- **Parents of the handled node**: the parts are members, statements in an `if`/`else`/`try` block or an accessor body, and elements of a collection expression.

"Today" means measured on d6b1842 (fixtures under `/tmp/sk2181/`). "1A" means the output FMT-PIPE-037 gives. Every row is to be checked under LF and CRLF.

| # | Candidate input | Today | Required by the spec draft | Existing test that pins it |
|---|---|---|---|---|
| 1 | RH5404, comment already in the right column, member misindented (`/tmp/sk2181/m2/rh5404/d03_comment_ok_member_off.cs`: `class K⏎{⏎    // c⏎      private int _a; }`) | `// c` col 4, member col 4. RH5204-clean | `// c` col 2 (shift −2). RH5204 then reports `// c` (checked on `/tmp/sk2181/r5204/c01.cs`). Before the fix, RH5204 reported the member (`c02.cs(4,7)`). FC-007: the fix moves another rule's diagnostic from the member to the comment | none found |
| 2 | RH5404, `#region` in the right column, member misindented, `#endregion` above the next member (`d01_region_ok_member_off.cs`) | `#region` col 4, blank line inserted below it, `#endregion` col 4 | `#region` col 2, `#endregion` col 4 (shift 0). RH5204 and RH7304 report the `#region` (same class as row 1, checked on `b04_a10_after.cs`) | none found |
| 3 | The issue's input (`a01_issue.cs`) | summary over 3 lines | kept on one line. RH8305 reports it after the fix | `FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers` (RH5404 tests, line 3321) pins today's 3-line spread above `[System.Obsolete] int  _y;` and **must be updated, not duplicated** (`coverage-first.md`) |
| 4 | Doc comment `///` over several lines above a member that moves (`a05_doc_multiline.cs`) | every line col 4 | every line moves by −6 (decided on its own marker), so col 4. Not "later line of a comment that spans lines" | none found |
| 5 | `///` in column 0 above a member that moves (`a09_doc_col0.cs`) | moved to col 4, spread over 3 lines | keeps col 0 and one line (SHARED-FIX-007 decides on its own marker) | none found |
| 6 | Row 5 with the documentation mode `None` (FC-040) | — | same output as row 5: a `//`-style comment in column 0 keeps col 0 | none found |
| 7 | `/** */` doc comment over two lines above a member that moves (`a04_doc_delimited.cs`) | first line col 4, later line keeps col 11 | first line col 4 (−6), later line keeps col 11. Here 1A and today agree | none found |
| 8 | `/* c */ /// <summary>x</summary>` on one line above a member (`d02_banner_doc.cs`) | split into `/* c */` and a 3-line summary (FMT-DOC-002) | kept as one line, moved by −6. See *Internal choices* 2 | none found |
| 9 | `#if NEVER` / disabled text / `#else` / `#endif` above members that move (`a03_if_disabled.cs`) | directives col 0, disabled text keeps col 8 | the same, because directives and disabled text keep their column. The boundary cell where nothing changes | `VerifyDirectiveInABodyWhoseFirstMemberSharesTheOpeningBraceLineIsKeptByTheFix` covers `#if X`/`#endif` already in column 0 with shift 0 only |
| 10 | `#region` above one member and `#endregion` above the next, both shifted (`a10_region_pair_members.cs`) | both col 4 | both col 6 (−6). Not "in front of the closing brace" | none found |
| 11 | `#pragma` with a **tab between its tokens** above a part (`/tmp/sk2181/tab/t01.cs`) | moved to col 0, tab replaced by 4 spaces | keeps col 4 **and its tab** (*Text*: kept as written, although FMT-TAB-002 replaces it elsewhere). It does not withhold the fix, because the tab is not in front of the line | none found. A part's own `#pragma⏎warning` keeps its tab today (same fixture, line 5) |
| 12 | Comment line above a member, end-of-line comment on the line in front (`a08_eol_comment_prev.cs`) | `// t` stays behind `int _a;`, `// c` col 4 | `// t` unchanged (trailing trivia), `// c` col 6 | none found |
| 13 | Comment above an attribute list that starts the member (`a07_attr.cs`) | col 4 | col 6. The part's first token is `[` | none found |
| 14 | RH5403, comment above `else` and comment above the statement in the else block (`/tmp/sk2181/m2/rh5403/e01_comment_above_else.cs`) | `// c` col 8 with a blank line in front, `// d` col 12 | `// c` above `else` (a token of the target) as today. `// d` above `x--;` keeps col 16 | `VerifyFixKeepsTheColumnOfACommentInAnotherColumnThanTheStatement` pins a comment above the **construct** (target leading trivia) |
| 15 | RH5417, comment above `set` and comment above a statement of the setter (`/tmp/sk2181/m2/rh5417/f01_comment_above_set.cs`) | `// c` col 8 with blank line, `// d` col 12 | `// c` as today, `// d` keeps col 16 | none found |
| 16 | RH5303, `#pragma` above an element (`/tmp/sk2181/m2/rh5303/g01_pragma_above_element.cs`) | `#pragma` col 0 | as today (RH5303-005 lays out every line above) | none found |
| 17 | RH5303 or RH5304, a tab in front of a comment above an element | fix offered | still offered. The new tab withholding applies only "where the lines above the parts stay with them" | none found |
| 18 | Tab withholding (SHARED-FIX-013), both sides. Moving lines with a tab: `//` comment, `///` line, first line of `/* */`, `#region`. Lines that keep their column: column-0 comment, `#pragma`/`#if` line, later line of `/* */`, disabled-text line, blank line with a tab. Also a tab after a `///` written behind code (not a line above, so withholds nothing), and a tab in the target's own leading trivia (FMT-PIPE-017, withholds nothing) | offered for all | withheld for the first group only, whatever the shift (shift 0 included, change doc 8). The guard decides by the kind of line, not by a shift it would have to predict (FC-044) | `FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab` (RH5403) pins the part-internal case only |
| 19 | Comment already in its part's column, part moves (RH5305 `[⏎    // first⏎    1, 2]`) | comment follows the element | same | `VerifyFixLeavesNoBlankLineAboveTheFirstCommentOfTheCollectionExpression` |
| 20 | Comment above a member whose first token stands behind a comment on its own line (`a06_comment_before_token_same_line.cs`: `            // c⏎          /* d */ int _b; }`) | `// c` col 4, `/* d */ int _b;` col 4 | **not decided**. FMT-PIPE-037's coverage sentence leaves it open. See *Internal choices* 1 | none found |
| 21 | The FMT-PIPE-037 *land left* boundary: a moving line above a part exactly at the indentation of the target's line, one column left of it, and a line that keeps its column left of it (column-0 comment, `#pragma`), which does not trigger the fallback | — | as the spec states | none found |
| 22 | Fix All on a type nested in a reported type, with comments above the inner members (SHARED-FIX-002) | — | equals the single fixes in sequence | none found |

Rows 1 and 2 follow the answered patterns 1A ("moves with the part by its shift") and 2A (`#region` moves with the member). Each of those reasons gives exactly one output, so neither row is in question (`maintainer.md`, *answered pattern*). Neither is among the change doc's *Visible output changes*. The maintainer's both-sides example for 1A showed a comment that was already off its member's column. I recommend adding row 1 to the change doc, so the accepted change doc shows that the fix can leave behind a diagnostic of another rule, RH5204, that today's fix does not leave. Leaving another rule's diagnostic behind is outside the spec (`shared/code-fixes.md`, *Non-goals*). SHARED-FIX-004 is not affected: the RH5204 fix moves `// c` to col 4, and RH5404 is then no longer reported.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5404, RH5403, RH5417, RH5305, RH5303, RH5304 | must stay: no reporting condition changes |
| Code fixes RH5404, RH5403, RH5417, RH5305 | must change: ask for the lines above, plus the new tab withholding |
| Code fixes RH5303, RH5304 | must stay: they do not ask. Rows 16 and 17 pin that |
| Code fixes RH5101, RH5102, RH5107, RH5109, RH5306, RH5307, RH5308 | not involved (each withholds or does not report). See *Mechanism and candidates* |
| `ConstructPartsCodeFixUtilities` (the shared tab guard and the parts call) | must change |
| `ReihitsuFormatter.FormatNodeInDocumentAsync` layout-only mode (`KeptParts`, `KeptPartLayout`, the phases that skip kept parts: documentation comments, indentation, preparation for row 11) | must change |
| Whole-document formatting and the CLI | must stay (no layout-only mode). Their output does not change |
| Fix All | must stay: the same mechanism (row 22) |
| `Reihitsu.Core` | not involved |
| Rule pages | not involved (agree with `02-spec-author.md`) |
| Tests | new: FMT-PIPE-037 and the rows above. Updated: the RH5404 test named in row 3 |

## Refuse option

- **Withhold or leave as today.** Keeping today's output, where the phases lay out the lines above, is option C of question 1 and B of question 2. The maintainer rejected both (1A, 2A). It costs nothing in production. The requested change costs a caller flag on the layout-only mode, a definition of "line above a part", column rules across the documentation-comment phase, the indentation phase, and the preparation phase, the *land left* fallback, a wider tab guard, and an exception for RH5303/RH5304. As *Severity* shows, the class where the output differs is partly rare: one-line summaries and misplaced regions, which other rules report. It is not rare for misaligned comments above parts that RH5204 does not check, or for indented `#pragma` lines. The maintainer has decided, so I do not recommend refusing.
- **Declaring a shape unsupported.** Not an option worth escalating. The shape would be "a comment or directive line in the leading trivia of a member, statement, or element". That refuses almost every file people write, and it deletes no special case, because today's code needs none for these lines. I am naming it only because the role requires it. Not recommended.
- **Narrower options.** Keep only the text (option B of question 1), which the maintainer rejected. Or apply FMT-PIPE-037 to RH5404 alone. That would leave RH5403, RH5417, and RH5305 following two rules for the same trivia, against the answer, which named all of them. _None_ worth raising.
- **Existing helper.** The classification of a line that keeps its column already exists for SHARED-FIX-007 (*Moved code*) and FMT-PIPE-035 (*The later lines of a part*). FMT-PIPE-037 refers to it instead of restating it, which is right (FC-015). Searching `src/Reihitsu.Core` found no helper that decides "lines above a part".

## Output questions

_None new._ The two open questions in `02-spec-author.md`, RH5303/RH5304 and *land left*, are the lead's for the next batch. I checked both:

- **Q1 (RH5303/RH5304): I agree with A.** SHARED-INIT-001 judges only comments. A directive above an initializer element (row 16) is laid out as today under A, so A puts no new output in question for directives. Under B, the comment line goes to the element's column. For `//` and `/* */` that output is identical to A, as the spec author says.
- **Q2 (land left): I agree with A.** Under A, a part's code never depends on a comment.

Rows 1 and 2 follow the answered patterns, see *Breaking inputs*. If the lead prefers to show the maintainer a both-sides example of 1A, row 1 is the one: a correctly indented comment above a misindented member ends two columns left of the member.

## Internal choices

1. **Row 20, a part whose first token stands behind a comment on its line, is left undecided by FMT-PIPE-037.** The coverage sentence decides only parts "whose first token starts its line, as written and in the result". The fix reaches this case (`a06`), so an undecided output invites an audit finding, and an implementation that changes it would change a visible output that no requirement covers. **Recommendation: decide it in the spec.** The answered pattern 1A gives one output: the lines above move by the part's shift, the shift of the first token as FMT-PIPE-035 measures it, so `// c` goes from col 12 to col 6. The alternative is "as today", which changes nothing visible. Both are internal: the first is covered by the answer, the second changes nothing. I prefer 1A's output, because it removes the restriction instead of adding a case ("Special cases do not grow the source"), unless the "in the result" half of the restriction needs it. None of the four rules that reach the change joins a part onto the line in front (rows 13 to 15, RH5305 elements), so that half looks vacuous. The spec author should confirm it or name the rule that joins.
2. **Row 8 (`/* c */ /// …` above a part).** FMT-PIPE-037 keeps the line, and the answered pattern agrees: a line with only comments above a part. The *Why* of FMT-PIPE-037, however, excludes a `///` written behind code because it is "a shape the formatter relocates (FMT-DOC-001)", and that reason applies to row 8 as well (FMT-DOC-002). The two reasons conflict. Recommendation: keep the output, and tighten the *Why* so the boundary rests on where the comment stands: a `///` written behind code stands on the line of the code in front, so it is no line above the part. Spec wording only.
3. **FMT-PIPE-037 *Columns*: wording.** "a line of a `///` comment, decided on its own marker" appears in the list of lines that move, while a `///` line in column 0 keeps its column through the first list. Recommendation: "a line of a `///` comment whose marker does not start in column 0". Wording only.
4. **Change doc completeness.** Name RH5107 and RH5109 among the rules that do not reach the change, and add row 1 to *Visible output changes* (see *Breaking inputs*).
5. **Caller flag versus always on.** The flag exists only for RH5303/RH5304. Keeping the lines above for every fix and withholding the RH5303/RH5304 fix whenever a comment above an element is off its column would remove the flag. But it would withhold a fix for comments inside initializers, which is common code and therefore an escalation, not a lead decision. Recommendation: keep the flag, as drafted.

## Issue goals

- "The maintainer has chosen" is met (1A, 2A).
- "With A, the covering tests state that a documentation comment in front of a part stays as written" is kept, but too narrow as a goal. The tests should cover the matrix above, not only the documentation comment. Changing this goal changes no visible output.
- The issue's "Affected" list is a proposal and is wrong in two ways. It names rules that never reach the case (RH5101, RH5102, RH5306, RH5307, RH5308), and it omits RH5107 and RH5109, which do not reach it either. Under Q1 A, RH5303 and RH5304 do not take part. This changes no visible output. The PR should say which fixes change: RH5305, RH5403, RH5404, RH5417.
- The issue's *Why A* ("the comment above a member is not part of what RH5404 reports") holds for RH5404 and fails for RH5303 and RH5304. Q1 handles that.

## Architecture findings

_None._ The column rules for lines above a part refer to the one classification in SHARED-FIX-007 and FMT-PIPE-035 instead of restating it. The tab guard decides by the kind of line, not by a predicted shift. Whether a structural cause appears depends on the implementation, which the auditor checks.

## Follow-up candidates

_None._ The RH8305 interaction (row 3) and the RH5204 and RH7304 interaction (rows 1 and 2) are consequences of the answered patterns, not defects. Leaving another rule's diagnostic behind is outside the spec (`shared/code-fixes.md`, *Non-goals*).
