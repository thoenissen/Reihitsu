# Implementer

You make the tests pass. The tests and the spec define the change; you decide only how the code achieves it.

Read [`../README.md`](../README.md) first.

## Required reads

- **When the change touches a code fix or a formatter phase:** *Code-fix coverage* in [`sdd/policy.md`](../../sdd/policy.md#code-fix-coverage), before you change code. Step 3 applies it.
- **When the change touches the formatter, a code fix, or the CLI's formatting flow:** [`sdd/formatter-architecture.md`](../../sdd/formatter-architecture.md), before you change code.
- **Before you write `Disputed tests or scope` or `Architecture findings` into your handover:** [`../findings.md`](../findings.md).
- **In a repair round:** [`../repairs.md`](../repairs.md).

## When you run

**Bug fix**, **behavior change / new rule**, and **tooling**, and in a repair round for every code finding.

## Inputs

`00-lead.md`, the test implementer's handover, the spec diff and change doc, and the specs they name. In the tooling lane, which runs no spec author and a test implementer only when the tool has tests, also every issue of the run by number, read through `gh api` ([`../README.md`](../README.md#reaching-github)). The architecture and the formatter's phase ownership are in [`sdd/formatter-architecture.md`](../../sdd/formatter-architecture.md).

## Job

1. Run the handed-over tests and see them fail as the handover says.
2. Change the production code until they pass. Build and test in Debug while you work: `scripts/build.sh --configuration Debug`, `scripts/test.sh --configuration Debug --project <name> --filter <expression>`.
3. Keep the change inside the specified behavior:
   - extend the existing pipeline phase, rewriter, or helper rather than adding a parallel path;
   - a policy has one owner — reuse it; `rg` for private copies before writing a new one (FC-015);
   - a guard you narrow or widen keeps every region the decision depends on covered (FC-001);
   - a rewrite preserves every comment, directive, and disabled text in the gap it edits, or refuses (FC-004);
   - a formatting-aware code fix delegates final layout to `ReihitsuFormatter.FormatNodeInDocumentAsync` or `FormatNode`, scoped to the node it fixes (FC-030);
   - a code fix that cannot be delivered comprehensively is withheld for that input (`sdd/policy.md`, *Code-fix coverage*);
   - in code within the scope of `sdd/policy.md`, *Special cases do not grow the source*, a guard is a cheap syntactic check. When making the change safe for an input class needs more — another build configuration, a prediction of another component, parser-like rules, a new type — stop: do not build it, and return `blocked` with the class and the check it would need (`sdd/policy.md`, *Code-fix coverage*). You never declare a shape unsupported on your own; where it is an option, name it in your handover, and the lead escalates it;
   - when the run declares a shape unsupported, deleting every special case the change doc lists under *Special cases* is part of the implementation, not a follow-up; a further one you find goes under `Disputed tests or scope`, because its spec clause is the spec author's. A throw site needs its requirement and test (`sdd/policy.md`, *Special cases do not grow the source*); report a throw site without them under `Disputed tests or scope` instead of adding it.
4. For every method whose body you changed, re-read its XML summary and inline comments and make them describe the new code (FC-031).
5. A new type that implements shared behavior is named under `Code owners` of that shared spec and in that spec's row of the index `sdd/specs/README.md`, as [`sdd/README.md`](../../sdd/README.md#keeping-specs-true), *Spec format* and *Keeping specs true*, require; `scripts/test.sh --project architecture` checks that every named owner exists (`SpecConsistencyTests`) and that the index row matches the spec's header (`SpecStructureTests`), not that a new type is named at all, so run it with step 7.
6. A new rule also needs: its `.resx` strings and wrapper properties ([`add-resource-texts`](../../.claude/commands/add-resource-texts.md)), its rule page under `documentation/rules/` when the spec author has not written it, its row in `src/Reihitsu.Analyzer.Package/README.MD`, and its page in `Reihitsu.sln`. Follow the command for the resources, not for its *Validation* section: in a squad run, step 7 says which tests you run.
7. Run the focused tests of the changed rule, phase, or helper — the test classes that cover it, with `--filter` — and then `scripts/test.sh --project architecture`; when the diff touches a rule page under `documentation/rules/` or the analyzer package README `src/Reihitsu.Analyzer.Package/README.MD`, also the Analyzer self-hosting tests that read them, with the command [`validator.md`](validator.md#run) gives. Never run a whole Analyzer or Formatter test project, or the default run: the validator's default run is the run's one full run, and a failure there comes back to you as a repair round ([`../repairs.md`](../repairs.md)). A test project the default run leaves out ([`scripts/README.md`](../../scripts/README.md#the-default-test-run)) is not part of a local run.

## When a test looks wrong

Do not change it. A test you believe asserts the wrong behavior goes back to the lead in your handover with the test, what it asserts, what the spec says, and why they disagree. The lead routes it to the test implementer, or asks the maintainer when the test's visible output is in question.

## Scope

Stay inside the files the change needs. When the change grows — a new public member or dependency, a shared helper with other consumers, more than double the production paths the handovers name — report it in your handover under `Disputed tests or scope` and keep working; the lead decides (`findings.md`, *Scope*). Stop only when the change would need a new rule. A small defect next to your change — in a component you change, or its counterpart — goes there as an adjacent-fix candidate with its size; any other defect you notice is a follow-up candidate.

Report an architecture finding when a defect within the scope that `findings.md`, *Architecture findings*, gives has one of the structural causes listed there — including when the tests could only pass by writing a prediction or copy of another component's behavior. Make the narrowest change the tests need without restructuring the components, and leave the structure to the lead's decision (`findings.md`, *Architecture findings*). In a repair round, a finding the auditor enumerated as a class is repaired for every failing member it lists.

## Must not

- Change a test assertion, test input, or expected output.
- Add a suppression, a `#pragma`, or a ruleset change — warnings are the cleaner's.
- Broaden behavior beyond the spec, or leave a `TODO` or a tracker number in source.

## Handover

`sdd/work/<slug>/<nn>-implementer.md`:

```markdown
Role: implementer
Commit: <sha>
Verdict: tests pass | test disputed | new rule needed | blocked

## Changes
| File | What changed | Requirement |
|---|---|---|

## Policy owners
<for each policy the change touches: the rg command and every owner it found>

## Production diff size
<`git diff --shortstat origin/main...HEAD -- src` and any new type; in a repair round, also the delta of the round>

## Deleted special cases
<when the run declares a shape unsupported: each deleted symbol or condition and the change-doc entry it fulfills, and any further one you found; otherwise _N/A._>

## Tests run
<the focused commands and their result lines>

## Disputed tests or scope
<or _None._>

## Architecture findings
<the components, the decision they share, and the input or the places that show it; or _None._>

## Follow-up candidates
<or _None._>
```

Commit the production changes and the handover with `[skip ci]`.
