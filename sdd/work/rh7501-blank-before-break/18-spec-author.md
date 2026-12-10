Role: spec author
Commit: bc92607
Verdict: spec written

Architecture refusal after the round 2 audit: lead decision 15 of `00-lead.md`, finding #4 of `17-auditor.md` (members a-e). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that recorded decision.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed:
  - Fourth condition: "no `///` comment" becomes "no documentation comment of either form, `///` or `/** */`", in the same four places (behind the token in front of the `break` on its line, on a line that moves with the `break`, on the `break`'s own line, inside the `break` statement). A comment is a documentation comment by its text in every documentation mode, as SHARED-COMMENT-001 states for a parse that does not read documentation comments (`///` exactly three slashes; `/* */` starting with `/**`, not `/**/`) — the definition `CommentPositionUtilities.IsDocumentationComment` implements. The placement sentence now names both forms and both parsed placements (behind `;` -> leading trivia of `}`; behind the token in front -> leading trivia of the `break`).
  - `Why:` — the rarity reason no longer leans on RH8401 (which reports only `///` without XML; its non-goals leave `/** */` out): a documentation comment at a `break` documents nothing (SHARED-COMMENT-001).
  - Examples: the staying example gains `case 3` (`/** about A */` above a blank line stays, fix offered). New positive boundary example: the empty comment `/**/` behind `break;` moves with it, behind `A();` stays with it. New negative example, eight `/** */` cases: above the `break`; behind `A();` (member b); behind `{` of a block that holds only the `break` (member c); in front of the `break` on its line; inside `break /** exit */;`; behind `break;` (member a); multi-line behind `A();` (member e, now a stated withholding); multi-line behind `break;` (member d). The `///` negative example is unchanged.
  - Header `Uses` gains SHARED-COMMENT-001.
- Change doc `sdd/changes/2026-12/rh7501-blank-before-break.md`:
  - *What*: the `///` bullet covers both forms, names the misplacement behind the statement in front, and states that `/** */` above the `break` or inside its statement moved correctly until now and is withheld too.
  - *Visible output changes*: a sentence for `break; /** done */` (same *Before* as `/// done`, verified), and a new pair for `/** leave the section */` above the `break` (Before: moves correctly; After: no code fix is offered), with the other places listed and the `/**/` boundary.
  - *Decisions*: "A `///` comment at the `break` withholds the fix" becomes "A documentation comment at the `break` withholds the fix", by cause, with the earlier `///`-only draft named as what it replaces.
  - *Alternatives*: new rejected alternative "withhold only for `///`, or only where a documentation comment is misplaced today"; the last sentence of the single-`///` alternative says "every documentation comment".
- Rule page unchanged: a withheld fix in a corner case (role file, Job 4).

## Examples for the tests

RH7501-004: the staying example's new `case 3`; the `/**/` boundary example (`case 1`-`2`); the new `/** */` negative example (`case 1`-`8`), each case under `DocumentationMode.Parse` and `DocumentationMode.None`, LF and CRLF. Members a-e of `17-auditor.md` #4 map to cases 6, 2, 3, 8, 7.

## Examples checked

- Staying example `case 3` and `/**/` boundary example: `scripts/apply-fix.sh RH7501 /tmp/sa18/pos` on the head (Parse mode) — fixed under LF and CRLF, output equals the spec's after blocks exactly; the after file has no diagnostic (`no-diagnostic`, LF and CRLF).
- `/** */` negative (eight cases): `scripts/apply-fix.sh --diagnostics-only RH7501 /tmp/sa18/neg` — 8 diagnostics per ending (16 total). Not built yet: on the head the fix is still offered for cases 1-6 (`case 6` reproduces member a).
- Change doc `break; /** done */` *Before*: `apply-fix.sh` on `/tmp/sa18/cd` reproduces `/** done */` at column 0 in the block and `break;         }`, identical to the `/// done` pair. `/** leave the section */` *Before*: `apply-fix.sh` on `/tmp/sa18/cd2` reproduces the stated pair exactly.
- `scripts/compile-fixture.sh /tmp/sa18`: every input and output compiles.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Decision 15 records the withholding as a rare input class with no output in question. Note for the lead: it also withholds fixes that were correct until now (`/** */` above the `break`, in front of it on its line, inside its statement); the change doc lists them, and they fall under the same rare-class withholding.

## Internal choices

- **The definition follows SHARED-COMMENT-001's text rule in every mode**, so `/*** done */` counts as a documentation comment and withholds the fix, although the parser reads it as an ordinary comment (`17-auditor.md` lists it under *Holds*). This is what the shared `CommentPositionUtilities.IsDocumentationComment` decides, which decision 15 names; the alternative, following the parser in Parse mode, makes the two modes disagree (FC-040). No example states `/***`; the test implementer may add one as a boundary.
- **The empty comment `/**/` is the stated boundary on the other side** (SHARED-COMMENT-001), with its own positive example, in place of a `/***` example.

## Follow-up candidates

_None._
