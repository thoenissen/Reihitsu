Role: spec author
Commit: ebc8ed4 (production code as on `main` at 1787428)
Verdict: change doc written

Amendments of the draft, decisions 3 to 7 of `00-lead.md`. This file names only what changed since `01-spec-author.md`; read both. Where they differ, this one holds. The change doc `sdd/changes/2026-12/directive-line-end-whitespace.md` is `Accepted`: no amendment adds a visible output change without a recorded answer.

## Changed requirements

- FMT-CLEAN-011 — No whitespace at the end of a directive line — added by 01, amended:
  - whitespace the compiler reads as part of a directive token's own text stays as written (`#pragma foo "a···`, inactive `#:package x···`); the end of a message is removed, inactive `#!abc···` included. The sentence that left `#!` and `#:` undecided is gone; one example pair is new;
  - at node level, the whitespace at the end of a region line "is not removed" instead of "as written", because a tab there still becomes four spaces;
  - the write-back of the target's leading trivia cites FMT-PIPE-018 instead of FMT-PIPE-017.
- FMT-PIPE-037 (*Text*) — the directive line above a part loses the whitespace as FMT-CLEAN-011 removes it, so a token's own text stays there too; region lines worded as above.
- RH5602-001 — Whitespace before a line break is reported — clarified: the whitespace on every directive line is reported, whatever the last character belongs to; one example is new. Its `Why:` names the one class formatted code still reports. The analyzer does not change.

Change doc: the list of affected code fixes is replaced by its cause; the reference and the region wording are corrected; the token-text refusal and the RH5602 clarification are recorded as decisions. Decision 7 needed no further edit in the specs: the requirement already states the cause and covers code fixes.

## Examples for the tests

In addition to 01:

- FMT-CLEAN-011: the token-text example. Carriers 8 and 9 of `02-skeptic.md` list more members: `#pragma warning disable "a···`, `#pragma foo @"a···`, `#pragma foo $"a···` stay.
- RH5602-001: the directive-line example. `VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective` gets the tag `[Requirement("RH5602-001")]`.

## Examples checked

- FMT-CLEAN-011, both token-text blocks: `scripts/compile-fixture.sh`: compile. `scripts/format.sh`, twice, the second run changes nothing: the output of the input block differs from the example only by the whitespace behind `#!abc`, as intended before the change is built. The fixtures' line break at the end of the file is removed, which the blocks do not show.
- RH5602-001, the directive-line block: `scripts/compile-fixture.sh`: compiles. `scripts/apply-fix.sh --diagnostics-only RH5602`: six diagnostics under LF and CRLF, on exactly the marked spans, none behind `// note`. `scripts/apply-fix.sh RH5602`: `fixed` under LF and CRLF.
- The change doc's examples and the other examples are unchanged since 01.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-CLEAN-011, expected until its tests exist.

## Output questions

_None._

## Internal choices

- **An example for the RH5602-001 clarification**, beyond the one sentence the decision names, so the directive kinds, the `//` comment, and the unclosed string have a seed for a test. Alternative: the sentence alone.
- **FMT-PIPE-037 is amended as well**: its unconditional "MUST lose the whitespace" contradicted the token-text condition. Alternative: leave it; rejected, two requirements would disagree on `#pragma foo "a···` above a part.

## Follow-up candidates

_None._ The RH5602 candidate of 01 is done here.
