Role: spec author
Commit: 8f309c3
Verdict: #1552: spec written (no change); #2059: spec written, change doc written

This is the architecture repair for decision 15 of `00-lead.md`, which answers finding #3 of `14-auditor.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that recorded decision. The change doc stays `Status: Accepted`. No code change.

## thoenissen/Reihitsu#1552

### Changed requirements
_None._ This repair does not touch the initializer bullet or the #1552 cells.

### Examples for the tests
_None new._

### Examples checked
_None new._

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Changed requirements
- FMT-BREAK-024, clarified (`sdd/specs/formatter/line-breaks-attributes-accessors.md`). The boundary is now stated by its cause, the point at which the declaration is judged:
  - The lead-in sentence now says the declaration is judged "on the lines this phase gives it before it shapes and places the attribute lists of the declaration's accessors (FMT-BREAK-032, FMT-BREAK-027), which follow the layout judged here".
  - The first bullet is retitled *A line break the phase joins before that point does not count*. Its content is unchanged.
  - The second bullet is retitled *A line break the declaration still holds at that point counts*. It now also names the line break between an accessor's attribute list and the accessor, and the one between two of an accessor's attribute lists. It says such a line break counts even where the phase removes it afterwards, when it shapes and places the accessors' lists: behind a `param:`/`typevar:` list, or between two lists it merges (FMT-BREAK-032). New examples: `int U { get; [param: A]⏎set; }` and `int V { get; [param: A]⏎[param: B] set; }` are laid out. The bullet also says where their `param:` list stands is FMT-BREAK-027's to decide, and FMT-BREAK-027 leaves it unspecified (placement of a `param:` list on an owner other than a parameter, a type parameter, or a lambda).
  - *Why:* gained one sentence. The accessors' lists are shaped and placed on the layout this requirement decides (FMT-BREAK-032), so the layout is judged before that, and a line break only they remove is judged as it stands in front of them.
- Change doc `sdd/changes/2026-12/attributed-accessor-list.md`:
  - *What*, second bullet: states the judging point. Its inside-list paragraph gains a sentence: a line break removed only by shaping and placing the accessors' lists still counts, as before.
  - *What stays*: the line break the phase does not join before the declaration is judged, also where it is removed afterwards (`{ get; [param: A]⏎set; }`, `{ get; [param: A]⏎[param: B] set; }`).
  - *Decisions*, 2A section: a new paragraph beside the decision-12 pattern. It records decision 15 as the lead's own decision on a rare shape: output as before, the cause, and why following 2A's reason here would grow the formatter.
  - *Visible output changes*, subsection *a line break the phase joins inside the list*: members `U` and `V` are added to the input, *Before*, and *After*. Their output is the same before and after. The *after* is now cited as the output at 8f309c3, where production code is byte-identical to 6713546 apart from one comment. The closing paragraph explains `U` and `V`.

### Examples for the tests
From the change doc subsection *Formatter — a line break the phase joins inside the list* (FMT-BREAK-024), the two new members, both unchanged and laid out:
- `U`: `int U { get; [param: A]⏎        set; }` → `int U`, `{`, `get;`, `[param: A] set;`, `}`. This is the auditor's `P1` and the one decision 15 asks to pin.
- `V`: `int V { get; [param: A]⏎        [param: B] set; }` → `int V`, `{`, `get;`, `[param: A, B] set;`, `}`. This is the merge member.

The auditor's other members can serve as extra cases if the test implementer wants them: indexer, with an initializer, `init`, `[param: A] [param: B]⏎set;`, `[typevar: A]⏎set;`, and `[param: A]⏎get;`. I did not re-run these beyond what `14-auditor.md` reports.

### Examples checked
- Fixture `/tmp/sa15/in/d.cs` is the subsection's input, members `P` through `V`. I ran `scripts/format.sh` at HEAD 8f309c3 on it twice. Both passes give the doc's *After* exactly and are stable. CRLF gives the same output.
- On a worktree of main 42be213 (now removed), `scripts/format.sh` gives the doc's *Before* exactly. I compared each extracted doc block with the fixture file using `diff`: input, before, and after all match.
- The one-line forms (`/tmp/sa15/in/e.cs`: `int U { get; [param: A] set; }`, `int V { get; [param: A] [param: B] set; }`) give `{ get; [param: A] set; }` and `{ get; [param: A, B] set; }` on the line, on both HEAD and main. This confirms the case stated in the 2A paragraph and in the Why.
- `scripts/compile-fixture.sh`: the input and the HEAD output compile once `AAttribute` (constructors `()`, `(int)`, `(System.Type)`) and `BAttribute` are appended. As written in the doc, they parse only (CS0246 for `A`/`B`).
- `scripts/apply-fix.sh --diagnostics-only RH5530` on the input reports the same 6 diagnostics as before under LF and CRLF, none on `U` or `V`. The one-line forms give no diagnostic.
- `rg '\[param:|\[typevar:' src` finds no hit, which backs the "no hit in the repository's sources" claim.
- `scripts/test.sh --project architecture`: 302 passed.

### Output questions
_None._ Decision 15 settles the case: the lead decided a rare shape, the output is identical to main, and it is listed for the PR Review notes.

### Internal choices
- **Stated by the judging point, not by a list of cells.** The boundary is the moment the phase judges the declaration, which is before it shapes (FMT-BREAK-032) and places (FMT-BREAK-027) the accessors' attribute lists. `param:`/`typevar:` and the merge appear only as examples of what that shaping removes. The alternative was to name `param:`/`typevar:` lists as an exception, which would miss any other line break the shaping removes.
- **Where the `param:` list ends up is left unspecified.** The spec states that the list is laid out and leaves the `param:` list's own position to FMT-BREAK-027, which leaves it unspecified on an accessor. The change doc shows today's position as the before/after output. The alternative was to specify `[param: A] set;` inside FMT-BREAK-024, which would widen another requirement in a rare-shape repair.
- **The bullets are retitled.** The old title, "A line break the phase keeps counts", no longer covered a line break the phase removes afterwards, so I renamed both bullets after the judging point.

### Follow-up candidates
_None._

## Whole run
- Files changed: `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/changes/2026-12/attributed-accessor-list.md`, and this handover. No requirement ID was added, and no rule page, `Uses` row, or code owner changed.
- Fixtures are under `/tmp/sa15/`, outside the repository. I removed the main worktree.
