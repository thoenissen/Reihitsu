# Run documentation-tag-casing — CI repair

- Issue: thoenissen/Reihitsu#1356; PR thoenissen/Reihitsu#2480, published; branch `claude/sweet-pascal-f7rzxn`; lane behavior change.
- Final commit db64797: every CI check green except `sonarcloud`.
- This is repair round 2. Worklist: 01-lead-ci-finding.md.
- Audit of the repair passed at 811c4bb6bd786c9c9aa8a96e4a265f62427e5a23 (05). Next: validator (06), then publish.
- Order: implementer (02), cleaner (03), spec checker and auditor on the repair, validator; then the note, deletion of this folder, and a push whose last commit carries no `[skip ci]`.
- Behavior and every maintainer answer (change doc, *Decisions*) stay as they are.

## Decisions taken

- Spec checker and auditor of this repair run at the same time: both only read, and the repair touches no document. The spec checker runs no build or test, so the two do not collide.

- The validator runs the default set as its complete list of projects in two concurrent lanes instead of one call, a departure from *Run* in its role file: same projects, same filters, less waiting. A failure is confirmed by a run of that project alone.

## Follow-up candidates
