# Deferred register

The register keeps the follow-up candidates that do not become issues: the rare shapes that fail the [follow-up filter](../../sdd/policy.md#follow-up-filter) in `sdd/policy.md`, and the cleanups that [`../findings.md`](../findings.md#architecture-findings), *Architecture findings*, sends here. An entry records what a run saw, so a later run can add to it and a shape that turns out to matter is found again. A candidate the lead drops ([`../lead.md`](../lead.md#follow-ups), *Follow-ups*) is not kept here. An entry is not a decision about intended behavior: the specs and change docs hold that.

## Rules

- **One file per shape or cleanup**, `squad/deferred/<slug>.md`, where the slug names the shape or the cleanup, never the run. One file per entry keeps parallel runs from conflicting.
- **The lead writes the entries.** In a squad run, the lead writes them from the facts the handovers carry, in the commit that writes the run's note ([`../lead.md`](../lead.md#follow-ups), *Follow-ups*), in every lane. When no handover ran the entry's input, the lead runs it itself, with `scripts/format.sh` for the formatter's output or `scripts/apply-fix.sh` for a diagnostic or a code fix, on a fixture outside the repository. Another session that meets a candidate the filter keeps out writes the entry in the same form.
- **Search before writing.** `rg` the register for the component and the shape first. A run that meets a shape or a cleanup the register already holds adds a line under `Sightings` instead of writing a new file, and corrects `Output today` when the output has changed.
- **Reviewed with the notes.** When the squad's notes are evaluated ([`../notes/README.md`](../notes/README.md)), the session reviews the register too. An entry becomes an issue when at least one holds: a corpus file holds its shape, a run independent of the one that wrote it — a run of another issue — sighted it again, or the maintainer asks for it. The session has the issue filed, labeled `agent-filed`, and deletes the entry's file in the same change. Every other entry stays.
- **A cleanup is done, not filed.** A later run that changes the code a cleanup entry names does the cleanup as an adjacent fix ([`../findings.md`](../findings.md#scope), *Scope*) and deletes the entry in the same run.
- **No entry is dropped without the maintainer.** An entry is deleted only when it becomes an issue, when its cleanup is done, or when the maintainer drops it.
- **Never referenced.** No file outside `squad/deferred/` names an entry: not a spec, change doc, role file, playbook, script, or source file. Entries may name each other, and a run's temporary documents — its working docs under `sdd/work/` and its note under `squad/notes/` — may name the entries the run wrote. An entry is permanent until it is deleted, so it names no note and no working doc. `SquadDeferredReferenceTests` in `Reihitsu.ArchitectureTests` enforces this.
- **Text for the lane check.** The lane-check table in [`scripts/README.md`](../../scripts/README.md#the-lane-check) classifies the register as text, so every lane admits the lead's entries.

## Form

````markdown
# <the shape or the cleanup in one line>

| | |
|---|---|
| Kind | rare shape, or cleanup |
| Component | <the rule ID, formatter phase, code fix, or shared helper> |

## Input

<for a rare shape: the minimal input, in a `csharp` block; for a cleanup: the files and symbols that hold the copies>

## Output today

<for a rare shape: the output of running the input, in a `csharp` block (or in the shape *Surfaces that are not code* in `sdd/asking-the-maintainer.md` gives), and the command that produced it; for a cleanup: whether the copies agree today, and how that was checked>

## Question

<only when the candidate carried an output question: the output each reading gives and the recommendation, in the form of *Output questions* in `sdd/asking-the-maintainer.md`; otherwise remove the section>

## Sightings

| Date | Run | Pull request |
|---|---|---|
| yyyy-mm-dd | <run slug, or the session's topic> | #<N> |
````
