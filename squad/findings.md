# Scope and architecture findings

## Scope

The run implements the issues the prompt names, but its scope is not frozen. The lead may pull an adjacent fix into the run instead of filing an issue when all of these hold:

- it is a defect, or a cleanup the run's change touches anyway — a cleanup the [deferred register](deferred/README.md) holds included, whose entry the run then deletes;
- it is small — as a rule of thumb, a few lines — and cheaper in this run than as a run of its own;
- it is in a component the run already changes, or in that component's counterpart;
- it gets a test;
- it puts no visible output in question;
- the lane check still admits the diff.

Every other find becomes a follow-up candidate, unless no caller of the repository reaches it (`sdd/policy.md`, *Supported inputs*); such a find is dropped. The [follow-up filter](../sdd/policy.md#follow-up-filter) in `sdd/policy.md` decides whether a candidate becomes an issue or goes to the deferred register. Code within the scope of `sdd/policy.md`, *Special cases do not grow the source*, that only serves a rare input class is never scope the run takes in: that class is refused (`sdd/policy.md`, *Code-fix coverage*). Whether a new unsupported shape is declared in the run, in a change of its own, or not at all is the maintainer's answer to escalation 10; a shape to be declared in a change of its own becomes a follow-up, and [`lead.md`](lead.md#follow-ups), *Follow-ups*, states what it carries. A role that sees the change grow — a shared helper with other consumers, more than double the production paths the handovers name, or an adjacent fix — reports it in its handover and keeps working; the lead decides and records it. Only a new rule stops the run (escalation 5).

## Architecture findings

A defect whose cause is structural rather than local is an **architecture finding**:

- two components own the same decision — two pipeline phases, an analyzer and its code fix, a shared helper and a private copy of it;
- a component predicts or copies another's behavior — a formatter phase computes the column a later phase will produce, or replays a rule that another component applies;
- one rule is stated in more than one place, so the statements can drift apart.

A disagreement between an analyzer and the formatter (FC-013) is not by itself an architecture finding: [P11](../sdd/README.md#the-formatter-may-do-more-than-the-analyzers-p11) and [SHARED-DIAG-010](../sdd/specs/shared/diagnostics.md) define how the two surfaces relate. It stays an ordinary finding and is handled as an architecture finding only when it repeats the class of an earlier audit finding.

The escalation covers the defects that reach the run: a defect of one of the run's issues, a defect the change introduces, and a pre-existing defect the change newly depends on or exposes — the defects an audit finding may block on ([`roles/auditor.md`](roles/auditor.md), *Severity*). A structural defect unrelated to the run is not an architecture finding of the run; it is a follow-up candidate that names its structural cause. This section is the one statement of what an architecture finding is; the role files point here.

A role that finds one reports it in its handover under `## Architecture findings`: the components, the decision they share, and the input that shows them disagreeing or the places that state the rule. It finishes its own job without changing the structure. The lead decides before the next role starts, and records the decision under *Decisions taken*:

- **Refuse the class first** when the finding concerns a rare input class in code within the scope of `sdd/policy.md`, *Special cases do not grow the source*, or repeats the class of an earlier audit finding of the run: the fix is withheld for the class, or the formatter leaves the construct as written (`sdd/policy.md`, *Code-fix coverage*). It is routed to its owner like a repair and does not use up a repair round. In addition, where declaring the shape unsupported is an option (`sdd/policy.md`, *Special cases do not grow the source*), the lead escalates it (escalation 10); the declaration is never routed before the maintainer answers, and the run refuses the class locally in any case.
- **Change the structure in this run** only when refusing is not enough — the class includes code people commonly write, or the narrow fix would itself add a copy, a prediction, or a second statement of the rule — and the structural change stays within the components the run changes and their counterparts. It is routed to its owner like a repair, from the first role of the lane it affects, and does not use up a repair round. A structural change that adds more than about 100 production lines or a new type is escalation 9 when it lies within that escalation's scope.
- **Otherwise, fix narrowly** and hand the structural change over as a cleanup (below).
- A structural change that would put a visible output in question is an output question; one that needs a new rule is escalation 5.

**Refuse by the cause, not by the cells.** A refusal covers the whole class the skeptic or the auditor named, stated as a cheap check on the cause the findings share — a node kind, the presence of a comment or directive, a name — never as the list of cells an enumeration found; a list misses the next cell, and the next audit finds it. A guard that would have to model a result the compiler, the Renamer, or another build configuration computes — a binding, an interface mapping, a documentation expansion, an `#if` group, a column a later phase writes — is a refusal from the first finding (FC-044): it reads the computed result where an API returns it, or refuses the class by such a cheap check, and never models the result case by case.

Whether a structural defect gets a narrow fix is the lead's decision, never a role's.

**Cleanups are not follow-up issues.** A duplicate, a private copy of a shared helper, or a rule stated in more than one place that the run does not remove — the structural change after a narrow fix included — goes to the [deferred register](deferred/README.md) as a cleanup, not to the tracker. A later run that changes that code anyway does the cleanup as an adjacent fix ([*Scope*](#scope)) and deletes the entry. When the copies already behave differently and that causes a defect, the defect is a follow-up candidate like any other, which the [follow-up filter](../sdd/policy.md#follow-up-filter) decides. A cleanup of the process, the scripts, or the tooling is a follow-up as before. This paragraph is the one statement of the rule; other files point here.

**Failure classes, not instances.** When the skeptic or the auditor finds a defect, it enumerates the defect's class: the axes along which the failing shape can vary, and every member they span that one of the repository's own callers reaches (`sdd/policy.md`, *Supported inputs*) — for a column that two phases compute, the direction of the shift, what the varying character stands in front of, and whether another line is aligned to it. It traces or constructs every member and reports all failing members together in one finding, naming the members that hold. Where [`failure-classes.md`](failure-classes.md) carries a matrix for the class, the enumeration starts from it.

**A repeated class is an architecture signal.** Two findings are of the same class when they share their mechanism — the same decision, failing between the same components — and differ only in the input shape; a shared catalog ID alone does not make two findings one class. An audit finding of the same class as a finding of an earlier audit of the same run is handled as an architecture finding instead of another repair round: one enumeration already missed a member, and repairing one member per round only finds the next. Refusing the class ends that loop; more reasoning starts the next round of it.
