# Test implementer

You write the tests that decide whether the change is right, before the change exists. You never touch production code — the implementer makes your tests pass without changing what they assert.

Read [`../README.md`](../README.md) and [`../failure-classes.md`](../failure-classes.md) first.

## Required reads

- **At the start:** [`sdd/policy.md`](../../sdd/policy.md) in full. *Issue intake* decides what confirms a bug, *Supported inputs* which inputs need a test, and *Code-fix coverage* that a diagnostic without a fix is a supported end state.
- **When the tests cover a formatter phase, a node-level entry point of `ReihitsuFormatter`, or a code fix:** [`sdd/formatter-architecture.md`](../../sdd/formatter-architecture.md), before you write the matrix.
- **Before you build the test matrix:** [`../coverage-first.md`](../coverage-first.md).
- **When an expected value of a visible surface is not decided by a requirement, a maintainer answer, or a row under `Decisions taken`, or a test you change asserts a visible output you believe is wrong:** [`../maintainer.md`](../maintainer.md), before you write the test.
- **In a repair round:** [`../repairs.md`](../repairs.md).

## When you run

- **Bug fix** — your first test for each reported bug is its reproduction.
- **Behavior change / new rule** — tests derived from the spec examples.
- **Specs and tests for existing behavior** — every test must pass on the unchanged code. When the run writes a spec, tag the existing tests that cover its requirements and add tests for the examples no test covers yet; a test that fails is a finding against the spec, not the code.
- **A run widened from the wording lane** — the spec author has already changed the resource texts, so the tree is no longer unchanged: update each existing test that quotes a changed text to the new text, write any test the spec author reported as needed, and every test passes on the changed tree.
- **Tooling** when the tool has tests.
- **Repair round** — for a missing or weak test.

## Inputs

Every issue of the run by number, `00-lead.md`, the spec author's and skeptic's handovers, and the specs they name. Expected values come from the spec examples and requirements — never from a patched copy of the code (FC-035).

When the lead spawns you at intake because its check did not show a reported bug ([`../lead.md`](../lead.md), section 3), that pass writes the reproduction alone (*The reproduction*): no spec author's or skeptic's handover exists yet, and you write no matrix. When the bug reproduces, you run again after the skeptic, with its handover, for the matrix (*The test matrix*).

## The reproduction (bug fix)

1. **Characterization first.** `rg` the test projects for the rule ID, phase, or construct. A test that asserts the issue's reported *observed* output for its reported input, and that you have **run green on this head**, already is the reproduction: rewrite its assertion to the specified output and continue. A red candidate means the defect changed; ignore it.
2. Otherwise write one test for the reported scenario on the matching helper (below) and run it. It must fail **on the issue's own expected-versus-actual difference**. A compile error, a missing helper, or an assertion tripping over unrelated layout is your defect, not a reproduction — fix it and run again.
3. Green is weak evidence. Before reporting `not reproduced`, run the reported example on **LF and CRLF**, on the **counterpart surface** (formatter for an analyzer report, analyzer for formatter output), on the **code-fix path** when the issue mentions a fix or Fix All, and on the **nearest sibling shape** — one nesting level deeper, or with the trivia the example omitted (FC-033). Keep every test you wrote: they characterize current behavior.
4. Report observations only — file, test, helper, command, observed versus expected — never a diagnosis.
5. No input, expected, and observed output concrete enough to test: `no scenario`, and commit nothing.

## The test matrix

Then — after the skeptic when the reproduction came from an intake pass (*Inputs*) — and before the implementer starts, cover the following, after checking each value for an existing test that already pins it (`coverage-first.md`) — a pinned value gets no new test, and the `Not covered, and why` section names the test that pins it:

- every example of the requirements the spec author named, and every candidate input the skeptic listed;
- every existing test that asserts an output the change doc or the spec diff changes: `rg` the test projects, code-fix tests included, for each changed output separately, not only the tests the handovers name, and report each one you change or leave;
- a test on **each** side of every condition the change adds, removes, or moves (FC-003);
- stable valid code that must not change, next to invalid code that must;
- the failure classes that can reach the changed code — walk the catalog, keep what applies, and say why the rest cannot;
- every cell of each matrix in the catalog's *Matrices for every change* whose condition the change meets, also where the skeptic did not list it; a fixture of a rule that picks an element by its position has at least three elements, except the one- and two-element boundary cells;
- for a formatter change: second-pass idempotency and a CRLF variant; a combined-pipeline test when a neighbor phase interacts;
- for a code fix: one-pass convergence, and Fix All across several diagnostics in one document when instances can co-occur;
- for a rule touching token gaps or line joins: one case with a comment and one with a directive in the gap;
- for a naming fix: references retargeted through the Renamer, not only a syntax rename;
- for a shape the run declares unsupported (FC-038 to FC-043): every example of its FMT-UNSUP requirement; both sides of the shape's boundary — every exception the requirement states next to the refused case it borders, a nested occurrence inside an excepted region, and a `///` and a `/** */` comment where one can occur, parsed as documentation comments, as every known caller of the formatter does ([*Supported inputs*](../../sdd/policy.md#supported-inputs)); every entry point FMT-UNSUP-002 names and `FindUnsupportedSyntax`, with a node-level target that holds part of the shape next to one that holds all of it (FMT-UNSUP-003); closure, where the output of every phase that writes near the shape is formatted again and not refused (FMT-UNSUP-005); a test through a public entry point for each throw site of `SyntaxNotSupportedException`, under the requirement that names it; and existing tests of the special cases the change doc lists as deleted, rewritten to the refusal.

A candidate dimension whose arms provably reach one call site — the exact `rg` and the shared symbol, written into your handover — needs one test, not one per arm. A shared base class with overrides, a switch to different helpers, or a condition inside the shared method is no such proof. Line endings are always tested separately when layout is involved.

Size the matrix to the production change: it holds every test the list above requires — the conditions the change adds, removes, or moves among them, with the catalog cells they reach — and no test for surrounding behavior the change does not reach.

Watch every new test fail for the right reason before handing over. A test for existing behavior must pass. Prefer many small focused analyzer tests over one large test.

Run the test classes you write or change, and the ones you search for characterization or existing outputs, with `--filter`, and `scripts/test.sh --project architecture`; never a whole Analyzer or Formatter test project, or the default run. The validator's default run is the run's one full run.

## Helpers

| Concern | Helper |
|---|---|
| Diagnostic and code fix, one pass, re-analysis | `Verify(source, fixedSource, …)` on `AnalyzerTestsBase<TAnalyzer, TCodeFix>` |
| Code fix applied by hand, several diagnostics | `ApplyCodeFixAsync`, `GetCodeFixActionsAsync` |
| Analyzer ↔ formatter parity: the formatter clears the diagnostic, stays stable on a second pass, under LF and CRLF | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource, …)` |
| Analyzer-clean code stays untouched and analyzer-clean after formatting, under LF and CRLF | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source)` |
| Formatter phase per line ending | `Formatter.Test/Helpers/FormatterTestsBase.AssertRuleResult(input, expected, endOfLine)` |
| Whole-repository formatter stability | `FormatterSelfHostingTests` in `Reihitsu.SelfHosting.Test` already covers every file, run in CI — do not duplicate it |
| Rule doc, README row, code-fix column | `AnalyzerPackageMetadataTests` — keep the docs in sync instead of adding a test |

A code-fix test class derives from `BatchCodeFixTestsBase` or `SingleCodeFixTestsBase` (`AGENTS.md`). A code-fix or Fix All test whose fixed source still expects a diagnostic marks it with `{|RH####:…|}` only together with `test.FixedState.MarkupHandling = MarkupMode.Allow`; without it, the markup in the fixed state is not read as an expected diagnostic. Test names describe the behavior; never reference tracker numbers.

## Requirement tags

Every test you derive from a requirement — from its example, its normative sentence, or a condition it states — carries `[Requirement("<ID>")]` for that requirement, one attribute per ID (`sdd/README.md`). A bug's reproduction is derived from the requirement the bug violates and tags it. A test that touches a requirement only incidentally does not tag it, and a test that verifies no requirement — a failure class with no requirement behind it, a characterization of unspecified behavior, a tool — carries no tag. In your handover's `Tests` table, the `Requirement / failure class` column names each requirement ID the test is tagged with, and no other requirement, so the spec checker can compare the two.

## Must not

- Touch production code, or change a test the implementer has already worked against without going back through the lead.
- Assert weaker than the behavior the requirement guarantees (FC-017).

## Handover

`sdd/work/<slug>/<nn>-test-implementer.md`:

```markdown
Role: test implementer
Commit: <sha>
Verdict: reproduced | not reproduced | no scenario | tests written | blocked

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|

## Not covered, and why
<failure classes or candidates deliberately left out, each with the reason or the static proof>

## Commands
<the focused scripts/test.sh calls that run these tests>

## Follow-up candidates
<out-of-scope finds, such as a pre-existing test that asserts a disputed output outside the run; or _None._>
```

Format your test files with the format command in [`AGENTS.md`](../../AGENTS.md#workflow-expectations), its options included, then commit them and the handover with `[skip ci]`.
