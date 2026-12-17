Role: spec author
Commit: f39f7a2
Verdict: #2117: change doc written; #2118: spec written (no change)

Repair round 1, finding 1 of `11-spec-checker.md` (`00-lead.md`, row 19). The prompt carried no intended fix, suspected cause, or hoped-for verdict. Only the change doc and this handover are touched.

## thoenissen/Reihitsu#2117

### Changed requirements

_None._

Change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, *Visible output changes* intro (line 37): the two sentences that said the formatter's *after*s were written by hand and the code-fix *after*s were not measured, since the change was not built, now say that each formatter *after* is the output of `scripts/format.sh` on the built change and a fixed point of it, and that each code-fix *after* is the built fix's result, pinned by the named rules' code-fix tests. Both statements were measured in this pass (*Examples checked*).

Rest of the change doc checked for statements the built change made stale in the same way: `rg` for `not built`, `not measured`, `by hand`, `derived from the requirements`, `would`, `will`, and a read of *What*, *Why*, *Code-fix results*, and *Special cases*. Nothing else is stale:
- *What* and *Code-fix results* already say "the fixes measured" (lines 27, 502), which now holds.
- *Special cases*: on the built diff, `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` appears only in the `JoinedGap.StatementSemicolon` arm of `ContinuationJoinRewriter.IsJoinedGap` (as *Checked and kept* says). The new joins use no such check, as *Deleted* says, and row 18's removed guard is not mentioned in the doc.
- *Decisions* and *Alternatives considered* describe decisions, not the state of the build.

### Examples for the tests

_None new._

### Examples checked

Fixtures in `/tmp/fx12`, which holds every `csharp` block of the change doc. `scripts/format.sh` ran twice on a copy of each input, on the built change at f39f7a2:
- Examples 1, 2, 3, 4, 5 (FMT-BREAK-066, FMT-BREAK-067): match the *after* (the only difference was a missing final newline, from how the blocks were extracted); a fixed point.
- Example 7 (FMT-BREAK-028, FMT-BREAK-067): output `case { } c when c.P != null:` matches the *after*.
- Example 6 (four inputs) and example 8 (FMT-UNSUP-017): exit code 2, the file is unchanged, and each reported line matches the doc's text and position, `(3,11)`, `(1,11)`, `(5,22)`, `(6,1)`, `(5,1)`.
- Code-fix results: `scripts/test.sh --project analyzer` filtered to RH5111, RH5302, RH5306, RH5401, RH5412, RH5417, RH5419, and RH7101 gave `Passed! - Failed: 0, Passed: 1232`. Each of these test classes was changed by this run.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

No change. The intro sentence covers both issues' examples. Example 5's *after*, and RH5302's and RH5306's, were measured as above.
