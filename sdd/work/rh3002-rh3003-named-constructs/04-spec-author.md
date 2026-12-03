Role: spec author
Commit: 24d72e4
Verdict: spec written

This round carries out the maintainer's batch 2 answers (all A), Decisions 4 and 5 from `00-lead.md`, and sets the change doc `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md` to `Status: Accepted`, as the lead decided. The prompt carried no intended fix or hoped-for verdict. `sdd/specs/analyzer/RH3003.md` needed no change: no batch 2 answer and neither decision touches it. The rule pages stay unchanged (Decision 3). Two requirements are new, RH3002-011 and RH3002-012. Both are in `sdd/specs/requirement-ids.txt`. `sdd/specs/README.md` is unchanged because no code owner changed.

## Changed requirements

- RH3002-001 — Parentheses around a whole expression are reported — changed:
  - Named attribute arguments (`name:` and `Name =`) are now explicit.
  - The deconstructing `foreach` and `await foreach` are now explicit.
  - A new coverage sentence leaves every other whole-expression position unspecified, with examples, and points directive conditions to RH3002-011.
  - The deleted negative example `throw (c ? … : …)` is restored.
  - The example gains `[Obsolete(("x"), error: (false), DiagnosticId = ("D"))]`, `await foreach (var y in (ys))`, and `foreach (var (p, q) in (ps))`.
- RH3002-002 — Parentheses around a receiver or an operand are reported only around a primary expression — changed:
  - Adds "unless RH3002-012 applies".
  - States that the left operand of `is` is an operand whatever pattern follows (B2-2A).
  - Points directive conditions to RH3002-011.
  - The coverage sentence also names the postfix operand and the condition of `?:` as unspecified.
  - The examples gain `(xs)?[0]` (B2-3A), `await (default(ValueTask))` (B2-1A), `(o) is string t`, `(o) is not null`, and `(typeof(int)) == ($"{a}").GetType()`.
  - The negative block gains `(s?.Length)?.ToString()`.
- RH3002-006 — Of nested pairs, one stays — changed: the second bullet also names the operand of a prefix `-` of RH3002-012.
- RH3002-011 — Parentheses in the condition of a preprocessor directive — added (B2-4A):
  - In an `#if`/`#elif` condition, an operand pair of `!`, `&&`, `||`, `==`, or `!=` around a name, `true`, `false`, or a kept pair is reported.
  - A pair directly inside another pair is reported, as today.
  - The pair around the whole condition is not reported.
  - No code fix is offered.
- RH3002-012 — Parentheses that keep the negated literal 2147483648 a `long` are not reported — added (Decision 4):
  - Covers a prefix `-` operand whose content, through pairs, is an unsuffixed integer literal of value 2147483648, in decimal, hex, or binary notation, with or without separators.
  - Both sides are shown: a nested inner pair, suffixed `L`/`U`, `-(1)`, `+(…)`, and binary `a - (…)` are reported.

Change doc:
- `Status: Accepted`. `Affected requirements` adds RH3002-011 and RH3002-012.
- *What* adds bullets for both new requirements and the batch 2 scope.
- *Visible output changes*:
  - The "pending" notes are removed.
  - The whole-expression, operand, and receiver sections mirror the spec examples.
  - Two sections are new: the directive condition and the negated literal 2147483648.
- *Decisions* gains three sections:
  - batch 2, answers 1–4;
  - RH3002-012, which follows from the rule's unchanged definition;
  - the coverage of positions.
- *Alternatives considered* gains four rejected options.

## Examples for the tests

- RH3002-001: the second example block with its fix result, which now includes the named attribute arguments, `await foreach`, and the deconstructing `foreach`; and the restored throw negative block.
- RH3002-002: the further-contents block (now with `?[]` and `await`) and the operands block, both with their fix results, and the negative block.
- RH3002-011: the reported block, which is reported with no fix offered, and the negative block.
- RH3002-012: the not-reported block, and the reported block with its fix result.

`scripts/test.sh --project architecture` fails only on `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH3002-011 and RH3002-012, because no test covers them yet. The test implementer tags the new tests with these IDs. The other 281 tests pass.

## Examples checked

Every `csharp` block of `RH3002.md` (29 blocks) and of the change doc (20 blocks) was extracted with the markup stripped, into `/tmp/sa/fx/spec` and `/tmp/sa/fx/cd`.

- `scripts/compile-fixture.sh`: 29 of 29 compile, and 20 of 20 compile.
- `scripts/apply-fix.sh RH3002` on `main`, LF and CRLF:
  - RH3002-001 restored throw block: `no-diagnostic`, which matches.
  - RH3002-001 new example and RH3002-002 new examples: `no-diagnostic`. These are the new positions, not built yet, and the result blocks compile.
  - RH3002-011 reported block: `no-fix-offered` on `main`. Today only the inner pair of `((DEBUG))` is reported, so the other marks are new. The negative block `#if !(DEBUG && TRACE)` gives `no-diagnostic`, which matches.
  - RH3002-012 not-reported block: `no-diagnostic`, which matches. In the reported block, `main` fixes only the inner pair of `-((2147483648))` into `-(2147483648)`. That matches the requirement's line; the other marks are new operand positions.
  - Change doc: the directive input gives `no-fix-offered`, and the negated-literal input gives `fixed` with only `-((2147483648))` changed. Both match their "Before". Every other input gives `no-diagnostic`, which also matches.
- The remaining blocks (RH3002-001 first block, RH3002-003 to RH3002-010) are unchanged since `02-spec-author.md` and give the same results.

## Output questions

_None._ The maintainer settled batch 2, and Decision 4 settled the int-edge case.

## Internal choices

- **New requirements instead of sentences in RH3002-002.** The directive condition (RH3002-011) and the 2147483648 exception (RH3002-012) are separate requirements, because each is its own decision with its own `Why:`. The alternative was to add both as sentences to RH3002-002.
- **Suffixed literals stay reported.** RH3002-012 is drawn by its cause, a literal without a suffix. With a suffix, `-(2147483648L)` and `-(2147483648U)` keep their type when the pair goes, so they are reported under RH3002-002, as batch-1 answer 2A gives for every literal operand. The alternative was to exempt every literal of value 2147483648, which would add the suffixed forms.
- **The `Why:` of the unreported whole directive condition.** RH3002-011 says the pair is the directive's counterpart of the parentheses an `if` statement requires. The `Why:` for withholding the fix says the fix rewrites expressions of code, not directive lines, and that a diagnostic without a fix is a supported end state.
- **`#elif` is included.** RH3002-011 applies to `#elif` as well as `#if`, as the skeptic's question 2 listed. The example's `#elif` line is written without `DEBUG` defined, so the `#elif` condition is evaluated. It is not verified on a build that has this change.

## Follow-up candidates

No new ones. The candidates already in `00-lead.md` stand:
- the other whole-expression and operator positions, which both coverage sentences name as unspecified;
- an RH3002 fix inside directive conditions;
- the RH3001-004 `Why:` note.
