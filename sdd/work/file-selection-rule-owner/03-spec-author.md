Role: spec author
Commit: 51688c8
Verdict: change doc written

This pass amends `sdd/changes/2026-12/file-selection-rule-owner.md` to the lead's decision 5 and sets `Status: Accepted`, as the lead accepted it. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decisions, which this pass carries out.

Changes to the change doc:

- *What* now names two restatements: the CLI's own two checks and the trivia-free measurement in `Reihitsu.Tooling`. The architecture-tests bullet is removed.
- *Why* no longer cites the architecture tests' case-insensitive comparison as drift. It cites the measurement's contract in `scripts/README.md` instead.
- *Visible output changes* no longer mentions the architecture tests.
- The decision *The owner lives in `Reihitsu.Cli`* now names only `InternalsVisibleTo` for `Reihitsu.Tooling`, not `Reihitsu.ArchitectureTests`.
- These two decisions are removed: *The architecture tests take the CLI's case sensitivity* and *The owner decides a single directory name too*.
- A new decision, *The architecture tests keep their own helper*, gives the reason from decision 5. The PR can point to it for the departure in decision 6.
- Alternatives considered:
  - *Leave the architecture tests' case-insensitive comparison* is removed.
  - *The architecture tests call the owner too* is added, rejected.
  - *One source file linked into both projects* (the skeptic's option) is added, rejected.

The code-owner cells (decision 4) are not changed in this pass. Today they name `GeneratedFileUtilities`, and whether they need an edit depends on the owner type the implementer creates or renames. They stay for my later pass after the implementer.

## Changed requirements

_None._ CLI-006 and CLI-007 are unchanged.

## Examples for the tests

CLI-006, CLI-007. The existing tagged tests must pass unchanged.

## Examples checked

No example was added or changed. `scripts/test.sh --project architecture` passed with the amended change doc: 331 of 331.

## Output questions

_None._

## Internal choices

1. The architecture tests' exclusion is recorded as a positive decision with its reason, not only as a rejected alternative. That way the change doc states the departure from the issue's goal. Alternative: list it only under *Alternatives considered*.

## Follow-up candidates

_None_ beyond C1 and C2 already in `00-lead.md`.
