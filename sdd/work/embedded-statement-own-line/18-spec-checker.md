Role: spec checker
Commit: 880819b8
Verdict: findings

Repair round 2: checked what changed since `03d196e8` (the repair up to `6506897a` and `72259c10`, and the merge `67a06a28` as far as it touches the run's documents) against `00-lead.md` (batch 5, decisions 10 to 12), `12-auditor.md`, and `13` to `17`. The prompt carried no intended fix, cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6 | `sdd/specs/analyzer/RH5120.md`, RH5120-009, last paragraph of `Why:` ("Where both readings fit one column ..."); `13-spec-author.md`, *Internal choices*, first bullet | A case with visible output is decided by the spec author and written into the spec; no maintainer answer shows it, and `00-lead.md` records neither an answer nor a decision for it. The answered reason (same body, same layout under every statement) and the other answer (a body aligned with its own first token moves as one piece) do not give the spec's output: under `while` the same body keeps its code. Change doc item 3 ("Whether a body is laid out does not depend on the statement it belongs to") does not list it. Input and outputs below. No test pins it | spec author (the lead decides whether it is asked) |

### Finding 1 — input and outputs

Run with `scripts/apply-fix.sh RH5120`; the output below is the CRLF arm. The later line of each call stands under the first argument.

```csharp
// input
do N(c+1,
        c); while (a);
while (a) N(c+1,
               c);
```

```csharp
// today, as RH5120-009 states it
do
    N(c + 1,
      c);
while (a);
while (a)
    N(c+1,
         c);
```

Under the other reading, the `do` gives the layout of the `while` and keeps `c+1`. The case needs the argument to stand exactly one or two levels right of the `do` (or of its line), so it is rare; `squad/maintainer.md` (*Ask unless an example decides it*) does not let rarity resolve it, and laying code out is not one of the two rare-class exceptions named there.

## The findings of `12-auditor.md`, as far as documents are concerned

1. Closed apart from finding 1 above. RH5120-009 states the condition, RH5120-004, RH5120-005, FMT-PIPE-035, and FMT-PIPE-045 agree with it and with `KeptPartLayout.IsWrittenFromOwner`, and the change doc's item 3, `Decisions`, and `Alternatives rejected` record batch 5 and decision 10.
2. Closed: both summaries name the RH5120 and RH5121 uses.
3. Closed: the `LineBreakPhase` row names both types.
4. Closed: `ReportedSingleLineCodeUtilities` is a code owner of RH5120 and in the index; RH5121 lists RH5120-008 under `Uses`.

## Checked
1. Change doc: ok (`Accepted`; `Affected requirements` names RH5120-009; batch 5 is in `Decisions`). See 1 for the output it does not list.
2. Specs against the diff: ok. The merge leaves the run's specs, ledger, index, and architecture row consistent (`17-spec-author.md`; decision 12).
3. IDs: ok (RH5120-009 is next in its spec and at its sorted ledger position).
4. Code owners: ok.
5. User documentation: ok (the repair changes no rule page, descriptor, or resource).
6. Open questions: finding 1. Decision 10 is recorded as an answered pattern in `00-lead.md` and the change doc.
7. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Requirement tags: ok. The tags of the added and changed tests match the table of `14-test-implementer.md`; RH5120-009 and FMT-PIPE-045 are tagged.
9. Nothing left behind: ok (only this run's `sdd/work/`).

`scripts/lane-check.sh behavior-change`: confirmed.
