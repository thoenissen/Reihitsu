Role: spec author
Commit: c8aa214
Verdict: spec written

The draft follows the maintainer's answers under `Maintainer answers` in `00-lead.md` (batch 1: Q1 B, Q2 B) and decision row 1 (`out var` and pattern variables are non-goals). Change doc: `sdd/changes/2026-12/deconstruction-local-declaration.md`, `Status: Draft`.

## Changed requirements

- SHARED-BLANK-009 — A deconstruction that holds a declaration is a local declaration — added (`sdd/specs/shared/blank-line-spacing.md`; ledger updated). It is the one definition: a local declaration statement, or an expression statement whose simple assignment `=` has a declaration expression on its left (`var (b, c)`, `var (_, _)`) or a tuple expression holding one, directly or nested (`(int e, int g)`, `(var h, f)`, `(f, (var i, _))`). It is decided by the left side's syntax, not by what is designated, so `(var _, f) = t;` counts too. `(a, f) = t;`, `(_, _) = t;`, and `a = 1;` do not. The spec's intro and non-goal now say this one piece of the statement-kind rules is shared. FMT-BLANK-002 was added to its `Uses`.
- RH5029-001 — changed: it reports a local declaration as SHARED-BLANK-009 defines it, and a new example shows deconstruction declarations on both sides of the boundary. RH5029 non-goals gained `out var` and pattern variables (decision row 1).
- RH5029-002 — changed: the first token can also be the `(` of a tuple deconstruction declaration.
- RH5021-001 — changed: it reports an expression statement that is not a local declaration and follows one, including a deconstruction declaration. It does not check a deconstruction declaration itself. A new example was added. RH5021 non-goals gained `out var` and pattern variables.
- RH5021-002 — changed: the exemption covers an assignment that is not a local declaration, including a deconstructing assignment without a declaration such as `(b, c) = (c, b);`. A new negative example was added.
- FMT-BLANK-002 — changed: it uses SHARED-BLANK-009, and a new before/after example was added.
- The other examples the change made stale were updated in their outputs. No requirement text changed in them:
  - FMT-SPACE-024's example in `formatter/horizontal-spacing.md` now has a blank line after `var (u, w) = s_t;`.
  - FMT-BREAK-056's example in `formatter/line-breaks-joins.md` no longer has the blank line between `var (a, b) = t;` and `var q`.
  - Searched with `rg` for every deconstruction statement in `sdd/specs` and `documentation`. The others (RH4115, RH4117, RH4125, RH6002, and FMT-UNSUP's refused input) show only their own rule's markup, or are refused unchanged, so they are not stale.
- Rule pages `documentation/rules/RH5029.md` and `RH5021.md`: each description gained one sentence saying that a deconstruction which declares variables counts as a declaration. I made this edit because what is reported changes for normal code: a user would otherwise read `var (x, y) = pair;` as RH5021's exempt assignment. The added text is quoted in the change doc's visible output changes, so the lead can drop it if the maintainer disagrees.

## Examples for the tests

SHARED-BLANK-009 (formatter before/after), RH5029-001 (second example), RH5021-001 (second example), RH5021-002 (second example), FMT-BLANK-002 (second example). The first-token location of `(` and of `var` in RH5029-002 is shown by the RH5029-001 example. The RH5029 and RH5021 fixes on the new diagnostics follow SHARED-STMT-004. The specs show no fix output for them, but the formatter examples give the expected layout.

## Examples checked

Each example was extracted with markup stripped into `/tmp/sa-ex/<name>/exN.cs` and run on the current tree (behavior not built yet):

- **SHARED-BLANK-009, FMT-BLANK-002, RH5029-001, RH5021-001, RH5021-002, and the change doc's second input** (`/tmp/sa-cd`): `scripts/compile-fixture.sh` compiles all of them.
- **Formatter examples** — SHARED-BLANK-009, FMT-BLANK-002, FMT-SPACE-024 (`hs`), FMT-BREAK-056 (`lbj`):
  - Each input was formatted twice with `scripts/format.sh`; the result is idempotent.
  - Each result differs from the spec's output only in the blank lines next to the deconstruction declarations, which is exactly what the change makes.
  - Every other line matches today's output.
- **Analyzer examples** (`scripts/apply-fix.sh --diagnostics-only`):
  - RH5029 today reports only `var d` in the RH5029-001 example, which the change stops reporting, and nothing else.
  - RH5021 reports nothing in either RH5021 example today. Every diagnostic shown is a deconstruction case that the change adds.
- **Change doc's second input**: today, not reported and left unchanged by the formatter, as its *Before* says.
- **FMT-SPACE-024 example** (pre-existing fragment): parsed only. The errors are CS9401 (`unsafe` without `/unsafe`) and CS0103 (`N` is not declared), in both the input and the output.
- **Code fixes that lay out a block through the formatter**: the RH5417 and RH5403 fixes (`/tmp/sa-cf`) insert no blank line between a block's statements, for a local declaration statement as for a deconstruction declaration. The change doc therefore lists no changed fix result beyond RH5029 and RH5021.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed. The failure is the expected one: `RequirementCoverageTests` reports "SHARED-BLANK-009: no test covers it", which the test implementer's tagged tests close. The other spec-structure checks pass (`Uses`, ledger, index, code owners).

## Output questions

_None._ The two shape questions were answered (batch 1).

## Internal choices

- `(var _, f) = t;` and `(int _, f) = t;` count as local declarations. They follow the answered pattern of batch 1 Q2: the declaration form decides, not whether a variable is declared. This is stated in SHARED-BLANK-009 and in the change doc's decisions. The lead should record it as following that answer, or ask if it disagrees that the reason gives exactly one output.
- The definition sits once in `shared/blank-line-spacing.md` (SHARED-BLANK-009, owner `BlankLineSpacingPolicy`), not in each of RH5029, RH5021, and FMT-BLANK-002. The alternative was to state it in FMT-BLANK-002 and reference that from the analyzers.
- Rule pages: I added one sentence each (see above). The alternative was to leave the pages alone.

## Follow-up candidates

_None._
