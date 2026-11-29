# Lead — rh2001-auto-property-only

- Issue: thoenissen/Reihitsu#1299 — `agent-filed` (goals are proposals; its *Decision* section records maintainer answers from an earlier round, see below)
- Slug: `rh2001-auto-property-only`
- Branch: `claude/intelligent-heisenberg-oxde5c` (session-designated); draft PR #2035
- Lane: **behavior change** — the issue narrows which properties RH2001 reports (field-keyword properties only when an auto-property can replace them without losing logic; attributed properties exempt). That changes diagnostics and needs a change doc. Bug part (attributed properties reported against the rule page) is covered by the wider lane.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Maintainer clarifications (from the issue's Decision section, summarized)

- Earlier output round (issue #1251, Q4, option A, maintainer 2026-10-20): RH2001 should report a property that uses the `field` keyword only when the property can be replaced by an auto-property without losing any logic.
- Same round, Q5, option A: properties decorated with attributes are exempt, as the RH2001 rule page already states.
- Issue lists instances: `int P { get => field; set => field = value * 2; }` not reported; `int Other { get => field; }` and `int Plain => field;` reported only when an auto-property replaces them without losing logic; `[field: NonSerialized] private int Cache { get; set; }` not reported; `int Q { [ExcludeFromCodeCoverage] get; set; }` not reported.

## Maintainer answers

- Batch 1 (before test implementer), maintainer answered "as recommended":
  - Q1 → **1A**: `get => (field);`, `get => field!;`, `set => field = @value;` are NOT reported; only the exact forms (`get => field;`, `{ return field; }`, `set => field = value;`, `{ field = value; }`, accessors without a body, and `=> field;` expression body) count as no logic.
  - Q2 → **2A**: RH2001 never reports a `partial` property.
- Batch 2 (after audit 1), Q3 — setter assigning `@value` / `\u0076alue` (SHARED-DIAG-002 conflict with 1A). Maintainer first asked whether `@value` is a field; lead explained it is the setter's own parameter and that a field named `value` is reached only via `this.value` (logic, never reported). Maintainer answered "then as recommended" → **3B**: `set => field = value;`, `set => field = @value;`, `set => field = \u0076alue;` are all reported (no fix). `(field)` and `field!` stay not reported (1A unchanged for them).
- Change doc accepted by the lead after the skeptic (decision 5).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | New requirements RH2001-013/014 plus broader RH2001-002 vs. rewriting RH2001-001 | New requirements, as proposed | Keeps existing test tags valid | Spec structure only | c24faf4 |
| 2 | Spec author | Judge "no logic" from accessor syntax only | Accepted | Cheap syntactic check per policy | Internal mechanism; visible boundary is asked as output question 1 | c24faf4 || 3 | Skeptic | Partial properties: follow-up or in-run question | Ask in this run as output question 2 (shape); removed from follow-up candidates | The run's new check decides partial outcomes either way | Visible part is asked | — |
| 4 | Skeptic | Change doc wording "auto-property" vs maintainer's "field" | Use the maintainer's wording; no input differs | Skeptic found no differing output | No output differs | — |
| 5 | Spec author | Accept the change doc | Accepted, with amendments for 1A and 2A | Skeptic ran, maintainer answered | Visible changes answered by maintainer | — |
| 6 | Spec author | Keep the partial-exemption paragraph on the rule page despite create-rule-doc's guidance | Keep | The page already lists its exemptions (maintainer's Q5 relies on that); 2A is a new exemption of the same kind | Content follows the maintainer's answer 2A | 353f84d |
| 7 | Spec checker | Finding 1: rule page carries the partial exemption and the exact-`field`-forms sentence against create-rule-doc's guidance | Confirm decision 6, keep both; no repair round | The rule page's Description must say what RH2001 flags; the maintainer's Q5 answer relies on the page listing exemptions; maintainer was told about the paragraph and did not object | Page content follows answers Q4/Q5, 1A, 2A | 353f84d |
| 8 | Audit 1 | Finding #2 FC-015 copy also exists in the code fix's `IsSupportedPropertyShape` | Take in as adjacent fix: switch it to `SyntaxNodeUtilities.IsAccessorWithoutBody` too | One-line cleanup in the counterpart, existing code-fix tests pin it | Same decision, no output change | fff7603 |
| 9 | Audit 1 | Departure of `(field)`/`field!` from SHARED-DIAG-005 per 1A | RH2001-013 states the departure and why; `Uses` names SHARED-DIAG-002 and -005 | Auditor option A for that part; the maintainer's 1A answer decides it | Answered by maintainer | f8bc9c4 |

## Follow-up candidates

(none — partial case moved into the run, decision 3)

## Open output questions (batch before test implementer)

- Q1 (spec author): do `get => (field);` and `get => field!;` count as adding no logic? Recommended A: only the exact forms count, neither is reported. Skeptic adds neighbour `set => field = @value;`.
- Q2 (skeptic, shape): trivial partial property (defining `private partial int P { get; set; }`, implementing `{ get => field; set => field = value; }`). A never report partial properties (recommended), B judge by implementing part, report once on defining part.
- Change doc visible output changes 1, 2, 4 are covered by the #1251 Q4/Q5 answers; change 3 is unchanged behavior.

## State

- Audited SHA: —
- Last step finished: spec author (01, change doc written, c24faf4)
- Last: skeptic (02, proceed, 55a6abc)
- Batch 1 answered (1A, 2A)
- Spec author amendment done (03, 353f84d, Status: Accepted)
- Test implementer done (04, 2ddb9c7 tests, 27 failing as expected)
- Implementer done (05, 7c4e5ec production, all tests green)
- Cleaner done (06, clean)
- Spec checker done (07, one finding decided by decision 7)
- Audit 1 (08) on 6676e782 vs main 9be4ad2: findings #1 high (@value vs SHARED-DIAG-002, undecided visible output → output question 3 asked), #2 medium FC-015 (use SyntaxNodeUtilities.IsAccessorWithoutBody), #3 low rule page omits init / `=> field;` forms
- Audited SHA: 6676e782ecf36562777e310f71e08e8f0b89ad6c
- Q3 answered 3B
- Repair 1: spec author done (09, f8bc9c4); test implementer running (10)
- Repair 1: implementer done (11, fff7603)
- Repair 1: cleaner (12) clean, spec checker (13) consistent
- Repair audit (14) on c9c1cee: pass, findings #1–#3 closed
- Audited SHA (final): c9c1cee323c9e3ca2051ed1a8a4345efe2dd04e1
- Next: validator, then publish
