# Run static-constructor-private-group

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1448 (`agent-filed`) |
| Branch | `claude/zealous-gates-k30tyo` |
| Pull request | thoenissen/Reihitsu#2472 (draft) |
| Lane | behavior-change |

**Lane reason.** The issue asks to move a diagnostic from one rule to another, a visible output change that needs a change doc for SHARED-DOC-002, RH8017-001, and RH8018-001.

**Roles.** Spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a follow-up candidate is marked `issue`. None skipped.

**Intake check.** The goal does not hold yet. `scripts/apply-fix.sh --diagnostics-only` on an undocumented `static I()` in an interface and `static C()` in a class: RH8017 reports `I`, RH8018 reports `C`, under LF and CRLF.

**Background.** The issue cites question 4 of thoenissen/Reihitsu#1037. The comment recording that answer carries the agent footer, so it is a proposal, not a recorded maintainer answer; the visible change is asked as an output question. thoenissen/Reihitsu#1092 (partial types) stays outside the run.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Do RH8017-001 and RH8018-001 name union bodies too? | Yes | It writes down what the code already does | No output changes | fea5c8e |
| 2 | Spec author | Does SHARED-ORDACC-003 change? | No | Ordering may leave a member uncompared; a documentation pair must check every constructor by one rule | No ordering output changes | fea5c8e |

## Follow-up candidates

_None yet._

## State

Spec author done (`01-spec-author.md`, change doc is a draft). Skeptic running. Next: the output-question batch (interface static constructor; `public static C()`), then the test implementer.
