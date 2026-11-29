Role: spec author
Commit: 227e528
Verdict: #973: spec written; #1298: spec written; #1300: change doc written; #1350: spec written; #1452: change doc written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It summarized the maintainer's answer and the decisions; I worked from `00-lead.md` (answer 2, *Decisions taken*), `01-spec-author.md`, and `02-skeptic.md`.

All five change docs now have `Status: Accepted`, and each records its answers of answer 2 under `Decisions`. Rejected readings moved from "open" to "rejected by the maintainer" under `Alternatives considered`. No requirement ID was added, so `sdd/specs/requirement-ids.txt` is unchanged.

## thoenissen/Reihitsu#973

### Changed requirements

- RH1003-001 — A non-constant chain of three or more parts is reported — changed (answer 2A, the skeptic's S1). The head is judged by its own type, the result type of its `+`, as RH1003-005 defines it, whatever type the chain is then converted to. A chain assigned to `object`, or passed to an `object` parameter, is reported. The `Why:` gives the reason, and a second example shows the converted chains.
- Change doc `sdd/changes/2026-11/rh1003-non-string-addition-one-part.md`: the title, What, and Why now cover the `object` case. A new visible-output block shows S1's before and after. The Decisions record 1A and 2A, and the Alternatives record option B of S1 as rejected.
- Rule page `documentation/rules/RH1003.md`: unchanged. It says "chains with three or more parts", which stays true.

### Examples for the tests

RH1003-001 (the new `object` example), and RH1003-005 as before.

### Examples checked

- RH1003-001 `object` example: `scripts/compile-fixture.sh` says it compiles. The harness (`scratchpad/harness/run.cs`) on today's code reports only the `string s = …` line. The spec marks all three lines for after the change.

### Output questions

_None._

### Internal choices

- 2A is written into RH1003-001's head condition, with the definition of "own type" borrowed from RH1003-005. The alternative was a requirement of its own. I chose RH1003-001 because the case is the head condition of the same requirement, and the reason is the same.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1298

### Changed requirements

- SHARED-DEBUG-003 — clarified (decision 3). A conditional or `switch` expression none of whose branches or arms produces a value, because every one is a `throw` expression, has no branch that decides. SHARED-DEBUG-003 does not apply to it, so it is treated as having text and stays unreported, as it is today. The example gains two unmarked lines, `value switch { _ => throw … }` and `flag ? throw … : throw …`.
- Change doc `sdd/changes/2026-11/debug-message-no-text-forms.md`: the What adds the sentence, an "Unchanged as well" block was added, and the Decisions record 3A and 4A plus the all-`throw` decision, marked as the lead's with nothing visible in question. A rejected alternative was added.
- Rule pages RH2006 and RH2007 are as drafted (3A), with no further edit.

Correction to decision 3 as worded: decision 3 names only the all-`throw` `switch`. A conditional with two `throw` branches also compiles. `scripts/compile-fixture.sh` accepts `Debug.Assert(condition, flag ? throw new InvalidOperationException() : throw new ArgumentException())`, because the conditional is target-typed. The vacuous reading would report that conditional too, so the sentence covers both forms. Neither is reported today, so nothing visible changes.

### Examples for the tests

SHARED-DEBUG-003 (the two new unmarked lines), plus SHARED-DEBUG-002 and SHARED-DEBUG-003 as before.

### Examples checked

- SHARED-DEBUG-003 example (markup stripped), and the change doc's "Unchanged as well" block: `scripts/compile-fixture.sh` says both compile. The harness on today's code reports nothing in either. The two new lines stay unreported after the change, and the marked lines are the change.

### Output questions

_None._

### Internal choices

- Widen decision 3 to the conditional with two `throw` branches. Alternative: cover the `switch` only, which leaves the conditional open to both readings. See above.

### Follow-up candidates

_None new._ The F2/F3 candidates of `00-lead.md` stand.

## thoenissen/Reihitsu#1300

### Changed requirements

_None._ Change doc `sdd/changes/2026-11/rh2002-explicit-interface-implementations.md`: the Decisions record 5A and that the lead dropped the "withhold the fix" goal (decision 2).

### Examples for the tests

RH2002-006, unchanged.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1350

### Changed requirements

- RH8501-004 — The IDE's placeholder is no justification. The `Why:` changed (decision 6) and the normative sentence is unchanged. The `Why:` now names two sources of `<Pending>`:
  - the trimming analyzer's code fix in dotnet/runtime (`UnconditionalSuppressMessageCodeFixProvider`), which writes the English `<Pending>` in every display language;
  - the source of the translation list: `src/Features/Core/Portable/xlf/FeaturesResources.<language>.xlf` at dotnet/roslyn commit `e164690274becbc5c503382ad1897efc21012bf2` (`main`, 2026-11). The list is complete for that version.
- Change doc `sdd/changes/2026-11/rh8501-unconditional-and-placeholder.md`: the Why carries the same provenance. The Decisions record 6A and 7A: exact `<Pending>` plus the 13 translations, no case or white-space folding. The Alternatives record options B and C as rejected.

Verified for the `Why:` by fetching the sources:
- `src/tools/illink/src/ILLink.CodeFix/UnconditionalSuppressMessageCodeFixProvider.cs` on dotnet/runtime `main` calls `syntaxGenerator.LiteralExpression("<Pending>")`.
- `git ls-remote` gave the Roslyn `main` SHA.
- The `Pending` target of all 13 `FeaturesResources.<lang>.xlf` files on Roslyn `main` matches the spec's list exactly.

### Examples for the tests

RH8501-001 and RH8501-004 as before.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1452

### Changed requirements

_None._ Change doc `sdd/changes/2026-11/rh2109-functions-blocks.md`: the Decisions record 8A and 9A, and the Alternatives record keeping the old title as rejected. The resource texts, the README row, and the rule page were already written on 9A in 01 and stay as they are.

Still open for the implementer: the XML doc summary of `RH2109RazorCodeBlocksShouldNotBeUsedAnalyzer` quotes the old title.

### Examples for the tests

RH2109-001, unchanged.

### Examples checked

No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 280 passed, 1 failed. The failure is the same as in 01: `EveryRequirementOfAnEnforcedSpecIsCovered`, for the five new IDs that no test covers yet.
- Fixtures: `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/fx03/`.
