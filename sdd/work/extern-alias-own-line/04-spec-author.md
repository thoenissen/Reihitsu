Role: spec author
Commit: d5732e4fd2558dd4b782e6696dac943bafdfc1d8
Verdict: spec written

Amended for batch 2 and for decisions 1 and 2: `sdd/specs/analyzer/RH5119.md`, `sdd/specs/shared/using-directive-ordering.md`, and `sdd/changes/2026-12/extern-alias-line-rule.md` (now `Status: Accepted`). The rule page, the package README, the specs index, and the ledger need no change. No prompt or handover carried an intended fix.

## Changed requirements

- RH5119-003 — The fix moves the directive onto its own line — changed: the indentation is that of SHARED-USING-010 (batch 2, 1A); two fix examples added, one result corrected
- SHARED-USING-010 — A split-off directive takes the scope's indentation — changed: also covers the RH5119 fix, and says what the block is for each kind of directive; what it asks of the RH5114 fix and the formatter is unchanged

RH5119-001, -002, and -004 are unchanged (decision 2). The change doc now records that the first answer named two sources of the indentation, that the maintainer was asked again, and the answer; the texts and severity; and the two rejected options that were missing (split line's indentation; RH5114 behind an opening brace).

## Examples for the tests

RH5119-001 to RH5119-004, and SHARED-USING-010 for the RH5119 fix. SHARED-USING-010's clause about a line that begins inside a comment has no example block, and the RH5119 fix reaches it: with `  /* a⏎      b */ extern alias X;⏎    extern alias Y; extern alias Z;` the comment is not in the gap in front of Z, and Z goes to two spaces, the indentation of the line on which the comment starts.

## Examples checked

All C# blocks of the spec and the change doc (46) were extracted again, without the markup.

- RH5119-001 to -003 and the change doc — `scripts/compile-fixture.sh`: parsed only; the one remaining error is CS0430 (unknown alias).
- RH5119-004 and its change-doc input — `scripts/compile-fixture.sh`: parsed only; CS0430, and CS1022 for the `)`, which the example needs.
- RH5119-003, the examples whose indentation is in question (opening brace, differently indented line, wrapped first directive, opening brace with a second line) — RH5119 does not exist yet, so the blocks ran as using aliases through `scripts/apply-fix.sh RH5114` (LF and CRLF): every result is the one the spec and the change doc show, and is reached in one iteration. The comment input above gives two spaces.
- `scripts/apply-fix.sh --diagnostics-only RH5204` on the extern alias blocks: the moved line is reported in both opening-brace results, and not in the other two.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed, all because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._

## Internal choices

- SHARED-USING-010 stays in the using-directive spec under its ID, although it now covers extern alias directives too. Alternative: a new shared spec, which would retire an ID for no gain.
- The outcome for the comment clause of SHARED-USING-010 follows from answer 1A ("as the RH5114 fix writes it"), so it is not asked.

## Follow-up candidates

_None._

## Note for the lead

The change doc lies under `2026-12`, the month of the merge. If the pull request is merged in January, the file moves to `2027-01` and its `Date` row and relative links change.
