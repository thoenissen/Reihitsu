Role: spec author
Commit: 289037d (production code as on 1787428)
Verdict: spec written

Amends the draft of `02-spec-author.md` for batch 2 of the maintainer's answers (`1A, 2A`) and decisions 5, 6, and 7 of `00-lead.md`. Change doc: `sdd/changes/2026-12/rh5104-comment-kinds.md`, now `Accepted`. This handover lists the requirements and examples of the whole draft and replaces `02-spec-author.md`.

## Changed requirements

- RH5104-001 — A comment that shares a line with code is reported — changed: every ordinary comment (SHARED-COMMENT-001); a comment in front of or behind an interpolated string is outside it. Amended: the string example now holds a comment in front of the string behind other code, one that starts the string's line, one inside, and one behind.
- RH5104-002 — Documentation, comments on lines without code, of directives, and in multi-line interpolations are not reported — changed, title extended: documentation comments, and the string exemption by position
- RH5104-003 — The diagnostic is on the comment — changed: one diagnostic per `///` line (SHARED-COMMENT-003)
- RH5104-004 — The fix moves the comment above its line — changed: names RH5104-008, covers `///` and `/** */` that document nothing
- RH5104-006 — The fix is withheld when the line starts inside a literal or a comment — statement unchanged; examples for a comment behind and in front of an interpolated raw string. Amended: a comment that starts the string's line inside an argument list
- RH5104-008 — The fix is withheld when the moved comment would document a declaration — added. Amended: `Why` and an example pair for the first top-level statement (decision 6)
- RH5104-009 — A comment that starts with `/***` is a `/* */` comment — added (answer 2A, decision 5); it writes down today's behavior
- `Uses` gains SHARED-COMMENT-001 and SHARED-COMMENT-003; non-goals for RH8401 and RH8303 (the latter now names `///` only)

Change doc, amended: *Why* and *Before* state which comments next to the string are reported today, and what RH8303 reports is corrected (decision 7); both answers are in *Visible output changes* and *Decisions*.

## Examples for the tests

RH5104-001, RH5104-002, RH5104-003, RH5104-004, RH5104-006, RH5104-008, RH5104-009. RH5104-005 and RH5104-007 are unchanged.

- What is reported: every example with a `///`, `/** */`, or `/***` comment holds in the documentation modes `None`, `Parse`, and `Diagnose`.
- What the fix does: test in `Parse` and `Diagnose` (decision 8).
- RH5104-008 and RH5104-009 have no covering test yet. RH5104-009 already holds in today's code, so its tests pass before the implementation.
- The top-level example of RH5104-008 needs a compilation with the output kind `ConsoleApplication`.
- Further inputs are in the table *Inputs for the tests* of `03-skeptic.md`. Its rows for questions 1 and 2 are now decided: every comment outside the string is reported, the fix is offered in front of it and not behind it; `/***` and `/***/` comments are reported and moved.

## Examples checked

All 25 blocks of the spec and all 11 of the change doc, one file per block with the markers removed.

- Compile: `scripts/compile-fixture.sh` — 34 compiled. The two blocks of the top-level example of RH5104-008 give only `CS8805: Program using top-level statements must be an executable`, because the script compiles a library; built as executables, both compile.
- RH5104-008, top-level statement, built with a documentation file: CS1587 on `/// first` before and after the move. Before, the documentation file is empty; after, it holds `first` under `T:Program`, as the `Why` says.
- RH5104-009 (all blocks) and the change doc's three-star case, run as written with `scripts/apply-fix.sh RH5104`: both comments reported, the fix writes exactly the shown result under LF. `/***/ void M() { }` is reported and moved as well. The two-star block is not reported. The script parses documentation comments; the mode `None` was checked by the skeptic, not again here.
- RH5104-001 (third block) and the change doc's string case, as written: today only `/* first */` is reported and moved, as the change doc's *Before* says.
- `/* e */` in RH5104-006 and `/* second */` in the change doc, with a plain `"""` in place of `$"""`: moved as shown; `/* behind */` is reported and gets no fix.
- Every other block, through twins with `///` written as `//` and `/**` as `/*`, because the new decisions are not built: the reported spans are the marked ones up to the shorter delimiter (RH5104-001 first two blocks, -003, -004, -005, -006, -007, -008; in RH5104-006 the twin of the documentation comment is reported too), and `apply-fix.sh` writes the shown results (RH5104-004 both pairs, -005, -008 both pairs, first change-doc pair). The twins do not show the new decisions: which `///` and `/** */` comments are documentation, and where RH5104-008 withholds the fix.
- RH5104-007: its example shows one step of the fix; `apply-fix.sh` runs on to the end.
- What RH8303 reports, with `scripts/apply-fix.sh RH8303`: `int _a; /// tail` and `A, /// b` are reported and moved above the next declaration; `class C { /// brace` and `int _b; /** c */ int _c;` are not reported.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH5104-008 and RH5104-009, until the test implementer's tags exist.

## Output questions

_None._

## Internal choices

- The three-star answer is a requirement of its own, RH5104-009, because it has its own reason and applies to RH5104-001, RH5104-002, and RH5104-008 alike. Alternative: a sentence in RH5104-001, which the skeptic proposed. RH5104-009 says that it holds also where the text clause of SHARED-COMMENT-001 would decide otherwise; the shared clause is unchanged (decision 5).
- RH5104-009 is stated by its cause, the compiler's reading while it parses documentation comments, not by a list of delimiters.
- Choices of `02-spec-author.md` that still stand: RH5104-008 is stated by the first token of the comment's line; documentation comments are left out by reference to SHARED-COMMENT-001 inside RH5104-002; of a `///` run behind code, only the first line is reported and moved; `//// note` and `/**/` are ordinary comments; the rule page stays unchanged.
- No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Follow-up candidates

_None_ beyond the two that `00-lead.md` already records.
