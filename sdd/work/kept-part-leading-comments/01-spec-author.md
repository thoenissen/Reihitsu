Role: spec author
Commit: dd0ddcb (branch head), merging origin/main 94398a0; the merge is uncommitted in the working tree
Verdict: spec written

Scope: the spec side of the merge of `origin/main` (#2296, #2278) into this run's branch. No requirement text of this run changes.

## Changed requirements

None. The conflicts are resolved, and one sentence of the change doc is brought up to date:

- `sdd/specs/formatter/indentation.md`: the `Uses` row conflicted. Resolved to the union of both sides in sorted order: this run's FMT-PIPE-037, and main's FMT-BREAK-056 and FMT-BREAK-057.
- `sdd/specs/shared/code-fixes.md`: the `Uses` row conflicted. Resolved to the union of both sides: this run's FMT-PIPE-037 and RH5304-004, and main's FMT-UNSUP-017.
- `sdd/changes/2026-12/kept-part-leading-comments.md` (Accepted), *What*: the sentence that names the rules the change does not reach now names RH5105, RH5106, and RH5108 next to RH5107 and RH5109. It cites RH5105-004, RH5106-004, and RH5108-004. Under #2296 these three fixes lay out the parameter list under SHARED-FIX-013, so the lines above a part apply to them by default. They are withheld for every comment, directive, or disabled text in the list, from the opening parenthesis's leading trivia through the closing parenthesis's leading trivia (RH5108-004). That trivia holds every line above a parameter, so no visible output of theirs changes. No visible output changes, and so no output question.

## Consistency checks against main

- `sdd/specs/requirement-ids.txt` auto-merged: FMT-PIPE-037 is present, main's new IDs are present, and there are no duplicates. A `sort -V` check stops only at the existing `RH7305A-001` letter-suffix line, which was already there.
- `sdd/specs/README.md` auto-merged. The pipeline row has `KeptLinesAbove`, and main's rows are intact.
- RH5105/RH5106/RH5108 specs (#2296): each one uses SHARED-FIX-013, which now carries the lines-above rule (FMT-PIPE-037). As shown above, the RH5105-004, RH5106-004, and RH5108-004 withholding means they cannot be reached. Both texts agree, so they need no spec edit.
- #2278 (comments and directives in a declaration head are unsupported: FMT-UNSUP-017 rows, FMT-UNSUP-024): I checked every C# example this run adds to the change doc and the specs (pipeline.md FMT-PIPE-037, code-fixes.md SHARED-FIX-013, RH5404, RH5303, RH5304, RH3005). Each comment and directive stands on its own line above a member or statement, or in front of a part's first token on its line (`/* d */ int _b;`). That is the leading trivia of the declaration's first token, not a gap that FMT-UNSUP-017 or FMT-UNSUP-024 lists. None stands between a type and its name, behind a head keyword, between `this` and `[`, in front of a parameter list's `(`, or inside a type. No example uses a shape #2278 makes unsupported.
- #2278 made no change to `sdd/specs/formatter/pipeline.md`, which holds FMT-PIPE-035 and FMT-PIPE-037.

## Examples for the tests

No new examples. For the implementer: SHARED-FIX-013 says every fix that lays out its construct under it keeps the lines above its parts, unless its spec says otherwise (only RH5303-005 and RH5304-004 do). So the RH5105, RH5106, and RH5108 providers that #2296 brought in should ask for the lines above, as RH5107 and RH5109 do on this branch (`keepsLinesAboveParts: true`). The same goes for their withholding checks through `HoldsTabInFrontOfALineOfAPart`. The result is the same either way, because RH5105-004, RH5106-004, and RH5108-004 withhold first.

## Examples checked

No example was added or changed, so none was run. I did not run `scripts/test.sh --project architecture`: the merge still has conflicts in `src/` (the RH5107 and RH5109 providers), so the solution does not build yet. The two `Uses` rows changed, and only by taking the union of IDs that both sides had already validated. The implementer's build and test run after resolving `src/` covers the spec-structure tests.

## Output questions

_None._

## Internal choices

- I updated the accepted change doc's list of rules that do not reach the change, rather than leaving it stale after the merge. The alternative was to record the merge only here. I recommend the edit because the change doc is the record a reader checks, and the edit changes no visible output.
- FMT-PIPE-037 says "No caller that asks for the lines above its parts has the phases join a part onto the line in front of it". Read literally, this already sits uneasily with RH5101 and RH5107 on this branch, whose first part joins behind `(`. Only a blank line can stand above such a part there, because any comment withholds the fix. RH5105, RH5106, and RH5108 are in the same position, so the merge makes nothing new here. I left the sentence alone. The alternative was to narrow it to "a part with a comment, documentation-comment, or directive line above it", which would be a wording clarification for the lead to decide outside this merge.

## Follow-up candidates

_None._
