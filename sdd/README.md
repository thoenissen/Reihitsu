# Spec Driven Development

This file is the current rulebook for Spec Driven Development (SDD) in Reihitsu. It applies to agents and humans alike. Change docs under `changes/` explain why a rule exists; this file states the rule. When a change doc changes a rule, update this file in the same PR.

Specs under `specs/` describe the intended behavior of every shipped surface — analyzer rules, formatter, CLI, Playground, and the policies they share. A bug is a difference between the code and a spec.

## Layout

```
sdd/
  README.md              this rulebook
  templates/             templates for a spec, an analyzer spec, a change doc, and a follow-up issue
  specs/
    README.md            index: spec → ID prefix → code owners
    requirement-ids.txt  ledger of every requirement ID ever issued
    analyzer/RH####.md   one spec per rule
    formatter/
      pipeline.md        phase order and cross-phase invariants
      <phase>.md         one spec per pipeline phase, or per part of one
    shared/<behavior>.md behavior specified once and used by more than one spec
    cli/                 CLI specs
    playground/          Playground specs
  changes/
    yyyy-mm/<slug>.md    change docs, by the month the change is merged
  work/
    <slug>/…             temporary working docs; never merged
```

- Specs follow behavior, not projects. `Reihitsu.Core` gets no spec of its own.
- Behavior that more than one spec relies on is specified once under `shared/` and referenced by ID, whichever surfaces share it: analyzer and formatter, analyzer and code fixes, every code fix, or several rules of one kind. A shared spec states the behavior in terms every user of it shares ("the statement", "the rule's naming style"); each spec that uses it names the requirement IDs under `Uses` and states only what is its own.
- A spec specifies behavior, never an implementation. A base class or helper that implements shared behavior is a code owner of the shared spec; no requirement demands that a rule derive from it, and a rule may stop using it without a spec change.
- A policy that a formatter phase owns and an analyzer rule checks may stay in that phase's spec; the analyzer spec references its `FMT-…` ID instead of restating it.
- `Reihitsu.Tooling` is internal and gets no spec.
- Every spec file is listed in `specs/README.md`. Add the row when you add the spec.
- Analyzer rules without a spec get one in planned batches, grouped by the behavior they share, in the squad's *specs and tests for existing behavior* lane. A bug fix on a rule without a spec does not have to write it.
- A follow-up issue is drafted in the format that [`templates/follow-up-issue.md`](templates/follow-up-issue.md) picks for it. That file also names the cases that use a public form under `.github/ISSUE_TEMPLATE/` instead.

## Specs and user documentation

- `documentation/rules/RH####.md` is end-user documentation: what is reported, why, how to fix it, one example. It carries no implementation detail.
- A spec is the technical source of truth. It may name types, corner cases, and code-fix boundaries.
- User documentation is derived from the spec. When both change, change the spec first; a PR that changes one keeps the other consistent.

## Spec format

Start from [`templates/spec.md`](templates/spec.md), or from [`templates/analyzer-spec.md`](templates/analyzer-spec.md) for an analyzer rule.

- **Header table:** `ID prefix`, `Status` (`Active`), `Code owners`, and `Uses` — exactly the requirement IDs of other specs that the spec references outside its header and its non-goals, `—` when none. A pointer in a non-goal is not a use, and a range such as "SHARED-STMT-001 to SHARED-STMT-003" names only its ends; name every ID the spec relies on.
- **Code owners** are type names only — never file paths or line numbers. Every named type must exist; `—` when no single type implements the behavior. A type is a code owner of at most one spec: a rule's analyzer and code-fix provider belong to the rule's spec, a type that implements shared behavior to that shared spec, and a general-purpose utility to none. What decides is the behavior a type implements, not who calls it: a type whose behavior a spec specifies belongs to that spec even when code outside that spec calls it, and the spec of each such caller lists the requirement IDs it relies on under `Uses`. A general-purpose utility is a type whose behavior no spec specifies, such as a syntax or trivia helper.
- **Non-goals** list only deliberate exclusions — what the spec does not cover by decision, never a case whose intended behavior is undecided or a known defect. Extending behavior into a non-goal is a behavior change and needs a change doc. An open question is never written into a spec, neither as a requirement nor as a non-goal (see [Open questions](#open-questions)).
- **One requirement per heading:** `### <ID> — <short title>`. A requirement is one decision with its own `Why:`. Two decisions with different reasons are two requirements; the qualifiers of one decision stay in it, each with an example on either side.
- **Claim only what is verified.** A requirement states the inputs it decides. It does not claim that no other input behaves otherwise — "only", "no other", "every form", "adds no parentheses anywhere else" — unless the code that dispatches on the input shows the list is complete. Where the set of inputs is open-ended, the requirement names the decided ones and states its reach in a coverage sentence, such as "This requirement specifies the outcome only for the forms it names and leaves every other form unspecified."; a form left out that looks wrong is an open question for the maintainer (see [Open questions](#open-questions)).
- The **normative sentence comes first** and uses MUST, MUST NOT, or SHOULD.
- **`Why:`** follows — short, but always present. It is what decides an edge case the requirement does not spell out.
- **`Example:`** gives concrete cases where behavior is visible, in the shape of the surface the behavior is on. Examples are the seed for tests.
  - Where the behavior is code, the example is before/after C# blocks. An input in another language that the code works with — a `reihitsu.json`, an XML file an `<include>` names, a Razor file — is a block in that language, and code whose whitespace a `csharp` block cannot show, such as a tab, is a `text` block whose sentence names the character that stands for it.
  - Where the behavior is a CLI option, exit code, or message, or a Playground control or display state, the example takes the shape that [*Surfaces that are not code*](asking-the-maintainer.md#surfaces-that-are-not-code) gives: a command line in a `shell` block, or in the sentence when it is short; text the user sees verbatim quoted exactly, in a `text` block when it spans lines; an exit code and a control's state in words; and code the case starts from or ends in still in a `csharp` block.
- A rule that a shared policy already states is referenced by its ID, never restated.
- **Examples** are minimal and neutral: `class C`, `void M()`, no namespaces or names taken from test projects. When one block mixes diagnostics that get a fix with diagnostics that do not, the second block shows the result.

### Analyzer specs

- The header adds `Category`, `Severity`, `Enabled by default`, and `Code fix` (`Fix All`, `Without Fix All`, or `None`), which state the rule's descriptor and code-fix provider.
- The requirements state only what is specific to the rule, in this order: what is reported, what is not, where the diagnostic is, what the fix produces, and when the fix is withheld. Behavior every rule or every code fix shares — generated and inactive code, comments and directives that block a fix, one-pass convergence, Fix All, the line endings of inserted text — is specified under `shared/` and only referenced. [`shared/diagnostics.md`](specs/shared/diagnostics.md) and [`shared/code-fixes.md`](specs/shared/code-fixes.md) apply to every rule and every code fix whether or not the rule's spec lists them; a requirement ID of theirs that the spec's text references is still listed under `Uses`, like any other.
- A Fix All requirement exists only where the rule's Fix All differs from the shared behavior, for example when it skips colliding renames. No requirement states that no code fix is offered; the header says so.
- The diagnostic message and the code-fix title are not written into requirements; the resources and the rule page own them.
- Examples mark each reported span as `{|RH####:…|}`, as the verifier markup does. A requirement about what is reported has one block; a requirement about the fix has the code before and after it. A single block followed by "is not reported" or "no code fix is offered" states a negative case. An input that is not C#, such as `reihitsu.json`, states the reported problem in prose after the block.

## Requirement IDs

- Format: `<PREFIX>-<NNN>`, for example `RH3202-001`, `FMT-BLANK-007`, `SHARED-ORDER-002`, `CLI-004`. Analyzer specs use the rule ID as prefix.
- IDs are immutable and never reused once they are on `main`. New requirements take the next free number in their spec; when `main` takes that number first, the branch renumbers its own requirement. Until the merge, a branch that drops one of its new requirements closes the gap.
- The specs that divide one phase by area, such as `formatter/line-breaks.md` and its area specs, share the phase's prefix: a new requirement takes the next free number of the prefix across all of them, and a requirement keeps its ID when it moves between them.
- Every ID ever issued is listed in [`specs/requirement-ids.txt`](specs/requirement-ids.txt), one per line, in ordinal sort order. Insert the ID of a new requirement at its sorted position in the same PR; never remove or move a line, retired IDs included.
- A dropped requirement is retired, not deleted: it keeps its heading and ID, gets a `Status: Retired` line under the heading with the reason, and stays in its file so every link keeps resolving.
- Specs, change docs, tests, and PR descriptions refer to requirements by ID.

## Tests and requirements

- A test names each requirement it covers with `[Requirement("<ID>")]` on its test method, one attribute per ID, the ID written as a string literal. A test that verifies a requirement only incidentally does not tag it.
- A test derived from a requirement — from its example, its normative sentence, or a condition it states — tags that requirement from the start. A bug's reproduction tags the requirement the bug violates.
- A test is not required to carry a tag. A test that verifies no requirement, such as an architecture or tooling test, carries none and needs no exemption.
- The attribute is declared in `Reihitsu.Analyzer.Test`, `Reihitsu.Cli.Test`, `Reihitsu.Core.Test`, `Reihitsu.Formatter.Test`, `Reihitsu.Playground.Test`, and `Reihitsu.SelfHosting.Test`; another test project declares it when its tests are first tagged.
- The attribute is a test category, so `scripts/test.sh --project <project> --filter "TestCategory=<ID>"` runs every test of one requirement in that project.
- `FixAllCorrectsEveryDiagnostic` in `BatchCodeFixTestsBase` carries the shared Fix All requirements. A test class overrides it only to tag a Fix All requirement of its own rule that differs from them.
- Every active requirement of an **enforced** spec is covered by at least one test. Coverage is opt-out: every spec is enforced unless `RequirementCoverageTests` exempts it, and each exemption names one spec file under `specs/` by its path relative to that directory, such as `formatter/cleanup.md`, and states why. An exemption that names no spec file — a misspelled, renamed, or removed path, a directory, or the index `specs/README.md` — exempts nothing and fails the check. The goal is an empty exemption list; it is empty today. A requirement of an exempted spec, wherever that spec lies, stays enforced when a spec that is not exempted lists it under `Uses`; only a requirement that no spec or only exempted specs list under `Uses` is released by its spec's exemption. A PR that adds a requirement to an enforced spec adds its covering test in the same PR.
- A retired requirement is never tagged; the tests that covered it tag the requirement that replaced it, or no requirement.

## When a change doc is required

A change doc is required **only when intended behavior changes**: a requirement is added with new behavior, changed, or retired; or a rule, phase, or surface is added or removed.

Not required:

- a PR that touches no spec;
- a change with no observable behavior — removing unused `using` directives, a comment edit, a documentation edit that changes no requirement, a refactoring that keeps every output, even one that changes production and tooling paths together — since no intended behavior changes;
- a bug fix — the code is brought back to the spec;
- a clarification — the spec gains a requirement that writes down behavior that already exists, for example a gap a bug fix exposed. Add it in the same PR.

When in doubt, the author of the change decides and states the reason in the pull request; in a squad run, the lead decides ([`squad/maintainer.md`](../squad/maintainer.md#decisions-taken)).

## Change docs

Start from [`templates/change.md`](templates/change.md).

- Written **before** implementation and checked in with the PR that implements it.
- Records **what** changes in intended behavior and **why**, the visible output changes, the decisions taken, and the alternatives rejected.
- `Visible output changes` lists every change of what an end user sees — on a visible surface that [`squad/maintainer.md`](../squad/maintainer.md#what-reaches-the-maintainer) lists — as an input with its output before and after, or states that none changes. Each listed change is the maintainer's to decide, except where a squad run decides it in another way that [`squad/maintainer.md`](../squad/maintainer.md#what-reaches-the-maintainer), *Ask unless an example decides it*, names. The doc's `Decisions` section records the answer, or what else decides the change; everything else in the doc is decided by its author.
- Header: `Status`, `Date`, `Affected requirements` (IDs, the specs a new surface creates, or `none — process change`), and `Depends on` when it builds on another change doc.
- Status is `Draft` while under discussion and `Accepted` once every visible output change it lists is decided as the bullet on `Visible output changes` states; a change doc needs no approval of its own. In a squad run, the lead sets `Accepted`. Set it before the PR is marked ready for review.
- File: `changes/yyyy-mm/<slug>.md`, by the month the change is merged.
- A change that declares a shape unsupported adds a `Special cases` section with `Deleted` and `Checked and kept` (`sdd/policy.md`, *Special cases do not grow the source*).
- No task lists and no implementation plan — they are noise once the change is merged.
- Change docs are history. Once merged, they are not edited to track later changes; a later change gets its own doc.

## Open questions

A spec describes current behavior. When the real output looks wrong while a spec is written or extended, the intended behavior is an open question. The maintainer answers it, because it decides what an end user sees; in a squad run, the lead decides one where [`squad/maintainer.md`](../squad/maintainer.md#what-reaches-the-maintainer), *Ask unless an example decides it*, says that it is not asked:

- A question about a case within the run's issues is asked in the form of [`Output questions`](asking-the-maintainer.md#output-questions): input, today's output, and the output of each reading — as C# for code, and in the shape of [*Surfaces that are not code*](asking-the-maintainer.md#surfaces-that-are-not-code) for any other surface — with a recommendation. The questions of a run are batched; in the squad workflow, the lead asks them before the tests are written and again before the final audit, and a question that blocks writing a test stops the run at once ([`squad/maintainer.md`](../squad/maintainer.md#what-reaches-the-maintainer)). Two readings that give different output for the same input are such a question too.
- A question about a case outside the run's issues is not asked in the run. It becomes a follow-up candidate carrying the question in the same form. When it passes the [follow-up filter](policy.md#follow-up-filter), it is filed as an issue labeled `agent-filed` when an agent writes it, and the run that takes the issue asks it in its own chat; otherwise it goes to the deferred register, [`squad/deferred/README.md`](../squad/deferred/README.md).
- A question that changes no visible output — spec wording, a requirement's scope, which spec owns a rule — is not an open question; the author of the change decides it.
- The answer decides what happens. A bug fix or a clarification within the run's issues is done in this run: a bug fix brings the code in line with the spec, a clarification adds the current behavior as a requirement. A different intended behavior needs a change doc (see [When a change doc is required](#when-a-change-doc-is-required)), whose `Decisions` section records it. "Leave it unspecified" records nothing.
- While a question is undecided, the case never goes into a spec — no requirement, no non-goal, no note — and its behavior is not changed. A question or its answer is never recorded only in a PR description, which nobody reads after the merge; what is recorded is the outcome: a spec change, a change doc, a follow-up issue, or an entry of the deferred register.
- A rule that stays silent where the formatter rewrites is not an open question about the formatter; [The formatter may do more than the analyzers (P11)](#the-formatter-may-do-more-than-the-analyzers-p11) says what it is instead.

## The formatter may do more than the analyzers (P11)

The formatter may do more than the sum of the analyzer rules. When a run finds the formatter rewriting a construct that no rule reports, the formatter's behavior is intended, and the case is not an open question about the formatter. It is one of two kinds, decided by the construct, and a case outside the run's issues becomes a follow-up candidate, which the [follow-up filter](policy.md#follow-up-filter) decides:

- **The rule's own gap.** The construct is the one the rule names, and the rule skips only a form of it. That gap belongs to the rule: a bug against the rule's spec when the spec already covers that form, otherwise a behavior change of the rule, which adds diagnostics and needs a change doc. Example: RH5110 names generic type constraints, yet it did not report the constraint below, which the formatter moves to its own line — reporting it was a behavior change of RH5110 ([RH5110 reports the constraint clauses of a record struct](changes/2026-12/rh5110-record-struct.md)).

  ```csharp
  record struct S<T> where T : class;
  ```

- **A new-rule candidate.** The construct is a different one that the formatter also handles. A rule is not widened to it only because the formatter handles it and the rule roughly fits; that construct gets its own, specialized rule. Example: RH5101 names the argument lists of calls and object creations and is silent on the attribute argument list below, whose first argument the formatter moves onto the line of the opening parenthesis — attribute argument lists are a different construct, so this was a candidate for a new rule, not a change of RH5101, and RH5126 now reports it.

  ```csharp
  [A(
      1)]
  class C
  {
  }
  ```

This section settles only the direction in which the formatter does more than the analyzers. A layout rule that does not report a shape the formatter deliberately keeps is not a gap of either kind: that silence is what [SHARED-DIAG-010](specs/shared/diagnostics.md) (P31) asks for. Any other disagreement between a rule and the formatter is an open question, handled as described under [Open questions](#open-questions).

## Temporary working docs

- Plans, task lists, handovers, and working notes for a run live under `work/<slug>/` on the PR branch.
- Commit them to the branch: sessions are disposable, and a later step may run in a different session.
- Delete `work/<slug>/` before the PR is marked ready. A PR that still contains `sdd/work/` is not mergeable.
- A change doc or spec keeps the facts a run found, never a pointer to where they were written: no path into a concrete run's `work/<slug>/`, and no handover named by its number, such as `handover 05`. Both point at nothing once the folder is deleted. Describing the folder in general, with placeholders such as `sdd/work/<slug>/<nn>-<role>.md`, stays allowed.

## Checks

`SpecConsistencyTests` in `Reihitsu.ArchitectureTests` enforces the mechanical part of these rules and runs in CI with the other architecture tests:

- every type named under `Code owners` is declared in a production project under `src/` (a Razor component counts by its file name);
- every requirement ID heads exactly one requirement across all specs;
- every ID in the ledger still heads a requirement, active or retired, and every requirement ID is in the ledger exactly once.

`SpecStructureTests` in the same project checks the structure rules that keep many specs consistent:

- every requirement ID is its spec's prefix followed by a three-digit number;
- the index lists every spec once, with its header's prefix and code owners;
- `Uses` lists exactly the active requirements of other specs that the spec references outside its non-goals;
- the ledger is sorted;
- the numbers of every requirement prefix, and the rule IDs of every range (`RH51##`), start at 1 and leave no gap; the test lists the rule IDs that shipped and were retired, which are never reused;
- a type is a code owner of at most one spec;
- no two analyzers share a rule ID;
- every analyzer spec is named after an existing rule, its `Category`, `Severity`, `Enabled by default`, and `Code fix` rows match the rule's descriptor and code-fix provider, and it names the rule's analyzer and code-fix providers as code owners.

The CI workflow also fails a pull request that removes a line from the ledger, so a requirement cannot be deleted together with its ledger entry.

`RequirementCoverageTests` in the same project reads the `[Requirement]` attributes from the sources of every test project and fails the build when:

- an attribute names an ID that heads no requirement, names a retired requirement, has an argument that is not one string literal, or sits on a method that is not a `[TestMethod]`;
- an active requirement has no covering test and is enforced: its spec is not exempted, or a spec that is not exempted lists the requirement under `Uses`;
- an exemption names no spec file, or states no reason.

For each exempted spec, it also writes the spec's uncovered requirements to the test output; that report never fails the build, so an uncovered requirement of an exempted spec fails only through the `Uses` case above. It does not check that every test carries a tag, since untagged tests are allowed; that the tests a run derives from a requirement carry its tag is checked by the squad's spec checker.

`WorkFolderPointerTests` in the same project reads every Markdown file below `changes/` and `specs/` and fails the build, naming file and line, when one holds a pointer into a run's working folder (see [Temporary working docs](#temporary-working-docs)):

- a path into a run's folder, `sdd/work/<name>` with or without a file after it, or a relative link whose target runs through `../` into `work/<name>`, where `<name>` starts with a letter or a digit;
- the word `handover` or `handovers`, in any case, followed by spaces or tabs and a number, such as `handover 05` or `Handovers 3`.

A placeholder in place of the run's name that starts with another character, such as `<slug>`, the folder `sdd/work/` alone, and the word handover without a number directly after it pass. A made-up name that starts with a letter or a digit, such as `sdd/work/example-run/`, is flagged like a real run's, so an example uses a placeholder in angle brackets.

## Keeping specs true

Every PR, in the same PR:

- updates each spec whose behavior or code owners it changes, and keeps `specs/README.md` in sync;
- tags the tests it adds with the requirements they cover;
- adds a change doc exactly when one is required;
- keeps the user documentation consistent with the spec;
- leaves no `sdd/work/` behind.
