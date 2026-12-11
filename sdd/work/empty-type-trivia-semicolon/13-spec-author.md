Role: spec author
Commit: 887b34c74b32e5e5b2213858269c9451007c6400
Verdict: spec written

Repair round 1: findings #1 to #3 of `12-auditor.md`, under decisions 15 to 17 in `00-lead.md`. I worked from those files, the SHARED-EMPTY spec, and the accepted change doc. I re-derived the auditor's suggestions instead of copying them. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decisions in `00-lead.md`. `⏎` is a line break below.

## Changed requirements

- SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon — clarified: the list of withholding requirements now reads SHARED-EMPTY-007 to SHARED-EMPTY-011.
- SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration — clarified, for finding #1. The withholding list now names SHARED-EMPTY-007 to -011. *Behind the semicolon* now states that what stood behind the semicolon on its line is read from the text, the same in every documentation mode: a `///` or `/** */` comment there counts as a comment behind the semicolon, whether the parse makes it the semicolon's trailing trivia or the next token's leading trivia. The bullet now names SHARED-EMPTY-011 next to SHARED-EMPTY-009.
- SHARED-EMPTY-009 — No fix where the removal puts the containing declaration's closing brace at the start of a line — clarified, for finding #1 (decision 15). The old text did not settle the auditor's inputs `s02`/`s03`. Read literally, it already offered both: in `; /** x */ }` the comment is what the removal puts at the line start, and in `; /// x⏎}` the brace already starts its own line. But it said nothing about the documentation mode, and the code disagreed in Parse mode. The requirement now says the closing brace is "the token behind the semicolon on its line" only when nothing but whitespace stands between them. A comment between them, ordinary or documentation, stays in front of the brace and is what the removal puts at the line start. This is decided from the text between the `;` and the next token, the same in every documentation mode. It has a new positive example with three cells.
- SHARED-EMPTY-010 — No fix for a region directive between the closing brace and the semicolon — added, for finding #2 (decision 16).
- SHARED-EMPTY-011 — No fix where the declaration's line does not begin with a member — added, for finding #3 (decision 17). Its condition refers to SHARED-FIX-007, *The line begins with a member*, and does not restate it.
- Spec header *Uses*: FMT-UNSUP-023 added. `sdd/specs/requirement-ids.txt`: SHARED-EMPTY-010 and -011 added.
- Change doc `sdd/changes/2026-12/empty-type-trivia-semicolon.md`: I updated these parts.
  - *Affected requirements*: -010 and -011 added.
  - *What*: the withheld list names -010 and -011.
  - The "stay without a fix" block of *Visible output changes* gained a region input (`class U`) and a line-begins-with-other-code input (`namespace V { class W …`).
  - The -009 decision gained a paragraph on the comment cell and documentation-mode independence.
  - Two new decisions, *No fix for a region directive in the gap* and *No fix where the declaration's line does not begin with a member*, both marked as not maintainer answers.
  - Two rejected alternatives: asking the precheck about the rebuilt declaration, and taking the column from the formatter's indentation.

Rule pages: unchanged. Every change is a withheld fix for a rare class (role step 4).

## Examples for the tests

Pin or retag these, in RH5412 unless noted:

- **SHARED-EMPTY-009**, new example "in every documentation mode" (namespaces `N`/`O`/`P`): all three are **offered**, with the outputs the spec shows. Pin each cell in **None, Parse, and Diagnose**, LF and CRLF (decision 15).
  - `N`: `; /* x */ }` gives `    class A; // note⏎    /* x */ }`. This is the auditor's `s01`; no test pins it today.
  - `O`: `; /** x */ }` gives `    class B; // note⏎    /** x */ }`. This is `s02`; it is withheld under Parse today.
  - `P`: `; /// x⏎}` gives `    class C; // note⏎    /// x⏎}`. This is `s03`; it is withheld under Parse today.

  The existing SHARED-EMPTY-009 withholding tests (`A`/`B`/`C` with `; }`) stay. Per decision 15, add the None and Diagnose modes to them if the test implementer finds the mode axis uncovered.
- **SHARED-EMPTY-010**: the negative example (`A` region in the gap, `B` `#region` in the gap with `#endregion` behind the `;`, `C` `#endregion` in the gap with `#region` in front of the declaration) is reported with no fix. **Retag** `VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix` from SHARED-FIX-010 to SHARED-EMPTY-010, and cover cells `B` and `C` if it does not hold them. The positive example (`#region R⏎class D⏎{⏎} // note⏎;⏎#endregion` gives `#region R⏎class D; // note⏎#endregion`) is offered.
- **SHARED-EMPTY-011**: the negative example (`namespace N { class A⏎{⏎} // note⏎; class E;⏎}` and `namespace O { class B⏎{⏎} // note⏎; // tail⏎}`) is reported with no fix. Both are offered today with `class E`/`// tail` in column 0, so the test goes red until the guard exists. The positive example (`namespace N { class A⏎{⏎} // note⏎;⏎}` gives `namespace N { class A; // note⏎}`, and `    [Serializable] class B⏎    {⏎    } // note⏎    ; class E;` gives `    [Serializable]⏎    class B; // note⏎    class E;`) is offered.
- SHARED-EMPTY-006: no new example. Its documentation-mode sentence is pinned through the SHARED-EMPTY-009 cells `O` and `P`.

`scripts/test.sh --project architecture` reports SHARED-EMPTY-010 and -011 as not yet covered by a tagged test (`EveryRequirementOfAnEnforcedSpecIsCovered`). That is expected until the tests above exist; the other 281 tests pass.

## Examples checked

The fixtures are in `/tmp/sa13`, `/tmp/sa13o`, and `/tmp/sa13d`, outside the repository. Each spec block was extracted verbatim from the spec file, with the markup removed. I ran `scripts/compile-fixture.sh <dir> --lang-version 12` and `scripts/apply-fix.sh RH5412 <dir> --lang-version 12`, which parses in Parse mode. `apply-fix` has no documentation-mode option.

- SHARED-EMPTY-009, new example. Input and output: both compile.
  - `N`: matches the shown output on the head, LF and CRLF.
  - `O` and `P`: not offered on the head. That is the Parse-mode defect of finding #1, which the implementer fixes. Their outputs follow `N`'s and are not verified by a run.
- SHARED-EMPTY-010, negative example: compiles, reported, `no-fix-offered`, LF and CRLF. Cells `A`, `B`, `C` were also run one per fixture: each gave `no-fix-offered`. `scripts/format.sh` on each refuses with "unsupported syntax: a region directive inside a member. The file was left unchanged", which confirms the *Why*.
- SHARED-EMPTY-010, positive example: compiles, matches the shown output, LF and CRLF.
- SHARED-EMPTY-011, negative example: compiles. The head offers it (`class E` and `// tail` in column 0), as expected before the guard.
- SHARED-EMPTY-011, positive example: input and output compile, and the output matches on the head, LF and CRLF (2 iterations, one per diagnostic).
- Change doc's extended "stay without a fix" block: compiles, `no-fix-offered`, LF and CRLF.

## Output questions

_None._ SHARED-EMPTY-010 and -011 withhold the fix for rare classes, and their output equals `main`. The SHARED-EMPTY-009 cells `O` and `P` come from the same requirement under answers 3A and 2A (decision 15).

## Internal choices

- Findings #2 and #3 got two new requirements, -010 and -011. The alternative was to fold them into -007 or -009, but each has its own cause: a region directive is refused by FMT-UNSUP-023, and a line without a member's column leaves 3A with no single output. -007 is about other builds, and -009 is about the containing brace's column.
- SHARED-EMPTY-011 reuses SHARED-FIX-007's *The line begins with a member* definition, including "or of a member in front of it in the same member list". The alternative was "the line's first token is the declaration's own first token". I chose the reuse because decision 17 names the existing check and one definition keeps FC-015.
- SHARED-EMPTY-011 withholds only when the removal puts a member or comment at a line start. With nothing behind the `;` the fix stays offered (positive example). The alternative was to withhold every such declaration with a gap, which gives away safe ground (`sdd/policy.md`, *Code-fix coverage*, guard scope).
- SHARED-EMPTY-010 withholds for a region directive in the gap wherever its partner stands, because every such directive is leading trivia of the `;` and makes the formatter refuse the file. The alternative was to withhold only a pair inside the gap, which would offer `B` and `C` in files that formatting refuses.
- I did not add the SHARED-EMPTY-009 cells `N`/`O`/`P` to the change doc's *Visible output changes*. They are instances of the column decision (batch 2, question 3) already shown by `class H … ; // tail`, and decision 15 records them as the same requirement. The lead may list them under PR Review notes as answered patterns.

## Follow-up candidates

_None._
