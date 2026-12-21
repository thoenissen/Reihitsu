# Run rh8309-order-comment

- Issue: thoenissen/Reihitsu#1460 (`agent-filed`; no comments)
- Branch: `claude/youthful-hopper-r2tv1w`
- Lane: docs — the goal is the text of one source comment; no compiled behavior changes.
- Intake check: the goal does not hold yet on `main` (6890905). The comment is in `CreateReorderChanges` of `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` (the issue names the method `ReorderElements`, which no longer exists); it gives `<inheritdoc>`, `<seealso>`, and `<include>` as examples of unknown elements, while `XmlDocumentationElementOrderingUtilities.CanonicalElementOrder` lists all three.
- Roles run: spec author, spec checker, validator (the diff changes a file under `src/`, so it is not build-free).
- Roles skipped: skeptic, test implementer, implementer, cleaner, auditor — not in the docs lane.
- Maintainer clarifications: none.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.
