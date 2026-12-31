Role: spec author
Commit: 14d1888 (code as on `main` at 27e63c0)
Verdict: change doc written

The draft is amended with answer 20 (A). The change doc `sdd/changes/2026-12/header-blank-lines.md` stays `Accepted`; it also shows the cases of decisions 6 to 8 under the visible output changes and says that the maintainer confirmed them. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- SHARED-HEADER-001 — A header element needs a blank line behind it — changed: with documentation of the next element on the element's line, the element is reported only when the gap holds no blank line at all, and is not reported when it holds one anywhere (answer 20); three examples for it, and one for decision 7
- SHARED-HEADER-005 — Documentation written behind the element withholds the fix — clarified: the diagnostic is reported where SHARED-HEADER-001 asks for it

No requirement is added or retired. RH5050 to RH5053 refer to SHARED-HEADER-001 and need no edit; no rule page changes.

## Examples for the tests

Those `04-spec-author.md` names, with SHARED-HEADER-001 as it stands now. New: documentation on the element's line with the blank line below `#pragma warning disable`, below `// note`, and below `#region R` (not reported), and a blank line above a restoring directive with a region directive directly below that directive (reported).

## Examples checked

The new inputs and their fix results, without markup, in a fixture directory outside the repository:

- `scripts/compile-fixture.sh`: all six inputs compile.
- SHARED-HEADER-001, the three documentation examples: `scripts/apply-fix.sh RH8303` reports the comment in each, and its fix moves the comment below a blank line and changes nothing else. `--diagnostics-only RH5031` also reports the `#region` of the third. The change doc shows the same.
- SHARED-HEADER-001, decision 7: RH5031 reports the `#region` today. `scripts/format.sh` on the input gives the fix result the change doc shows, apart from the line break at the end of the file, which it removes, and leaves the blank lines of that result unchanged.
- Change doc, section 10, `namespace N;` example: RH5031 reports the `#region` today.
- Change doc, section 11, comment on its own line: RH5104 reports it, and the formatter refuses the file (FMT-UNSUP-026).
- Not run, because it is not built: what RH5050 to RH5053 report, and their fixes.
- `scripts/test.sh --project architecture`: 365 of 368 pass; the same three tests as in `04-spec-author.md` fail (`AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`), because the rules and tests do not exist yet.

## Output questions

_None._

## Internal choices

- "Blank line" in the documentation clause is the one of SHARED-BLANK-001, so an empty line inside a comment or inside disabled text does not count. Alternative: count such a line too, against the shared definition.
- The cases of decisions 7 and 8 are added to the visible output changes, not only to the decisions, so the list is complete. Alternative: the decisions only.

## Follow-up candidates

_None._
