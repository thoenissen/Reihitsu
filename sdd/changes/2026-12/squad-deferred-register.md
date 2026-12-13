# Follow-ups pass a filter by real-world occurrence; rare shapes and cleanups go to a deferred register

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — process change |

## What

This change applies thoenissen/Reihitsu#2311. It changes the squad's process files, the lane classification of `Reihitsu.Tooling`, and the architecture tests.

- **A filter before filing.** A follow-up candidate about code behavior becomes an issue only when at least one condition holds:
  - it damages user code: it drops, relocates, or alters code, comments, directives, disabled text, or literals, or a fix result does not compile;
  - the candidate names a file of the corpus that holds the shape: this repository's `src/` and `thoenissen/Scruffy`, the defaults of the trivia-free measurement;
  - the maintainer asked for it.

  A role that cannot name a corpus file treats the shape as rare and does not guess one. Process, tooling, and script follow-ups are not filtered. The filter applies after the existing reachability check (`sdd/policy.md`, *Supported inputs*). It is stated once, in the new section *Follow-up filter* of `sdd/policy.md`. Every role states the facts the filter reads for each candidate about code behavior and for each output question (`squad/README.md`, *Rules for every role*). The templates of the skeptic, the spec author, and the auditor name those facts as well. `AGENTS.md` names the section as a read before a role hands over a candidate or writes an output question.
- **A deferred register.** A candidate that fails the filter is not filed. It goes to `squad/deferred/`, one Markdown file per shape or cleanup, named by a slug of the shape or cleanup. `squad/deferred/README.md` defines the entry form: kind (rare shape or cleanup), component or rule, a minimal input, today's output observed by running the code, an optional question with its readings, and a list of sightings (date, run, pull request). A run that meets a shape already in the register adds a sighting instead of a new file. When the notes are evaluated, the register is reviewed too (`squad/notes/README.md`). An entry becomes an issue when a corpus file holds its shape, when a run of another issue sights it again, or when the maintainer asks for it. Its file is deleted in the same change. The other entries stay; no entry is dropped without the maintainer.
- **The lead writes the entries.** The lead writes them, from the facts in the handovers, in the commit that writes the run's note, in a run of any lane. When no handover ran the input, the lead runs it with `scripts/format.sh` or `scripts/apply-fix.sh`. `squad/lead.md`, *Follow-ups*, now marks each candidate in `00-lead.md` as `issue` or `register`. The issue manager receives only the candidates marked `issue`, and it checks the filter again on the facts the handover states. The proof that nothing changed since the audit (`squad/lead.md`, section 8) now also excludes `squad/deferred`.
- **The register is text for the lane check.** `LaneClassifier` classifies `squad/deferred/**` as text, like `squad/notes/**`, so every lane admits the lead's entries. The rest of `squad/**` stays tooling. The lane-check table in `scripts/README.md` names the folder.
- **Entries are never referenced.** No file outside `squad/deferred/` names an entry. Entries may name each other, and a run's temporary documents (its working docs under `sdd/work/` and its note) may name the entries the run wrote. The register's README may be named. The new `SquadDeferredReferenceTests` in `Reihitsu.ArchitectureTests` enforces the rule. It shares one scan, `SquadFolderReferences`, with `SquadNoteReferenceTests`, which now calls it instead of its own copy. An entry is a permanent document for every other scan, so it names no note.
- **Rare-shape output questions are decided by the lead.** An output question whose case only a shape that fails the filter holds is not asked. The lead takes the option the raising role recommends, without stopping. It records the choice where a maintainer answer would be recorded, adds a row under *Decisions taken*, and names the case in the pull request's `Review notes` with its input and its output before and after. Such a question is never filed as an issue. The following are still asked: a question whose shape a corpus file holds, a question whose answer changes the output of code people commonly write, and declaring a shape unsupported (escalation 10). The rule is stated once, in `squad/maintainer.md`, *What reaches the maintainer*, which now also counts this as a way an output question is resolved. `squad/lead.md`, section 5, takes such questions out of a batch before sending it. An open question about a case outside the run's issues becomes a follow-up candidate, and the filter decides between an issue and the register (`sdd/README.md`, *Open questions* and P11; `squad/roles/spec-author.md`).
- **Cleanups are not follow-up issues.** A duplicate, a private copy of a shared helper, or a rule stated in more than one place goes to the register as a cleanup. This includes the structural change after a narrow fix under *Architecture findings*. A later run that changes that code anyway does the cleanup as an adjacent fix and deletes the entry. When the copies already behave differently and that causes a defect, the defect is a follow-up candidate, and the filter decides it. A cleanup of the process, the scripts, or the tooling is a follow-up as before. `squad/findings.md`, *Architecture findings*, states the rule once.
- **No `Backlog` for new rare cases.** `sdd/policy.md`, *Formatter completeness*, no longer sends trivia in an unusual gap to the milestone `Backlog`. Such a find passes the filter or goes to the register. The coordinator's placement rule (`.claude/commands/coordinator.md`) says a rare case takes no milestone.

## Why

Since late October, every closed issue has produced about one new follow-up issue: between 0.95 and 1.5 per closed issue per month, traced through the pull-request bodies. So the open count stays near 200, although about 60 pull requests merge per week, and every open issue is agent-filed. Of 291 agent-filed issues since 2026-11-16:

- about 24 % are output questions on a single shape;
- 16 % concern comments, directives, or trivia in unusual gaps;
- 9 % are "has one owner" cleanups.

90 % of 732 questions to the maintainer were answered as recommended. A measurement of 1,851 real files, from this repository's `src/` and `thoenissen/Scruffy`, found no correctness defect. The rules filed almost every find: *Supported inputs* drops only a case no caller reaches, and every C# text reaches the formatter through the CLI. A filter by real-world occurrence keeps the tracker for what users meet. The register keeps the rest findable, so a shape that keeps coming back still surfaces.

## Visible output changes

None — no output an end user sees changes. The change is to the squad's process files and its tooling.

## Decisions

### The lead writes register entries in the note commit, in every lane

The issue manager never touches the repository, so it cannot write entries. A run of any lane can meet a candidate. The entries therefore have to be text that every lane admits, as the run's note is, and they are written in the commit that already writes the note.

### The register is not a temporary document

An entry stays until it is promoted, its cleanup is done, or the maintainer drops it. So it is permanent for every other scan, unlike a note. The notes rule keeps applying to it, so an entry names no note. The two reference rules differ only in the folder they guard and in which referenced names they report, so they share one scan instead of keeping two copies.

### An independent sighting is one from a run of another issue

A run that meets its own shape twice adds no evidence that people write it. A sighting from a run of another issue does.

### Process, tooling, and script cleanups stay follow-ups

The filter exempts process, tooling, and script follow-ups. The issue's figures concern the follow-ups about code behavior. A cleanup of the squad's own files or scripts is taken up by the sessions that work on the process, which read the tracker, not the register. So the cleanup rule applies to the same code the filter applies to.

### A rare-shape question within the run is recorded where an answer would be

`sdd/README.md`, *Open questions*, forbids recording a question's outcome only in a pull-request description. The auditor's check *Visible output is decided* accepts an expected value only when it is resolved as `squad/maintainer.md` states. Recording the lead's choice where a maintainer answer would be recorded meets both rules. The pull request's `Review notes` keep the choice reversible.

### Existing issues are not migrated here

The issue names a separate session for moving existing `Backlog` issues and open issues without a milestone to the register. This change only states the rules and creates the register.

## Alternatives considered

- **Keep filing every reachable find, and park rare ones in `Backlog`.** Rejected: the open count does not fall, and the milestone mixes rare shapes with planned work.
- **Drop rare shapes without a record.** Rejected: a rare shape that keeps coming back could not be noticed, and no entry is dropped without the maintainer.
- **One register file for all entries.** Rejected: parallel runs would conflict on it, as they would on one notes file.
- **Let the issue manager write entries.** Rejected: it does not touch the repository, and splitting that duty would give the issue manager a second kind of output.
