Role: spec author
Commit: eb886e1
Verdict: spec written

Clarification only (bug-fix lane, `00-lead.md` decision 2). No requirement is added, changed, or retired, and no change doc is written: nothing visible changes. The skeptic's probe (`01-skeptic.md`) shows the removal path is reached only by three isolated phase tests, so formatter output through every caller stays the same. My prompt carried no intended fix or verdict.

## Changed requirements

_None._ Two text edits outside requirements:

- `sdd/specs/formatter/switch-case-braces.md`, *Non-goals*: the bullet "Removing braces from a section" stays. Its second sentence said "The phase contains a removal path …", which becomes false once the path is removed. The new sentence gives the reason no braces are removed: a switch without a multi-line section is left unbraced (FMT-SWITCH-001). An existing block never reaches the phase on one line, because the line-break phase puts its braces on their own lines first (FMT-BREAK-008, already in `Uses`). So the block makes its section multi-line and the switch braced (FMT-SWITCH-008).
- `sdd/formatter-architecture.md`, phase-ownership row `SwitchCaseBracePhase`: dropped `BraceTokensCarryCommentsOrDirectives` from the guard list. `PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` would fail once the method is gone. Also changed "uniformly braced or unbraced" to "braced uniformly or left unbraced", so the row no longer suggests the phase removes braces.

FMT-SWITCH-001 to FMT-SWITCH-017, FMT-SWITCH-008, and FMT-INDENT-027 are unchanged. No rule page is involved.

## Examples for the tests

_None._ No new or changed examples.

## Examples checked

None added. `scripts/test.sh --project architecture` after the edits: Passed 331, Failed 0. The new non-goal sentence references FMT-SWITCH-001, FMT-SWITCH-008, and FMT-BREAK-008. The guard name still resolves at this commit, because the method has not been removed yet. The test passes either way after its removal.

## Output questions

_None._

## Internal choices

- Kept the non-goal bullet and wrote down the reason, as the skeptic recommended. The alternative was to drop the bullet. The issue asks that removal stay a non-goal.
- Reworded "uniformly braced or unbraced" in the architecture row as well as dropping the guard name. The alternative was to drop only the name. "Unbraced" as one of the phase's outcomes could be read as removal.

## Follow-up candidates

_None._
