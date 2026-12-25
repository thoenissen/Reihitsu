Role: spec author
Commit: 21dad44, with `origin/main` (738d9ca) merged on top and not committed
Verdict: spec written

The two findings of `12-spec-checker.md` are committed in 21dad44. The merge is in progress: every Markdown file is resolved and staged, and `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs` is the only conflicted file left, untouched. No C# file is edited. The prompt carried no intended fix beyond the lead's recorded decisions.

## Changed requirements

Before the merge (21dad44):

- **RH5602-004** — clarified (finding 1): in the example, `/* note */` with trailing whitespace stands on a line of its own above `int y;`. The normative text is unchanged.
- **Change doc**, `Affected requirements`: RH5602-004 and SHARED-CASING-010 added (finding 2).

In the merge:

- **SHARED-EMPTY-008** — the conflict keeps both sides: `/**/` and the new `/*** d ***/` (class `N`) each stand on a line of their own between brace and semicolon, and the fix is offered. `main` had both on the brace's line.
- **SHARED-EMPTY-012** — the conflict keeps both sides: `; // x` stays without a fix, and the example of #2488 with `} // note` / `; /*** e ***/` is now "reported, and no code fix is offered" (decision 16) instead of `class L; // note` / `/*** e ***/`.
- **`Uses` of the empty-type spec**: SHARED-COMMENT-001 (`main`) and SHARED-FIX-017 (this run).
- **Change doc**: `Depends on` names `three-star-comments-are-ordinary.md`; *What* says that a comment that starts with `/***` counts wherever RH5104 reports it; entry 8 gives the RH5412 case, which `main` now fixes.

Merged and left as they are, because they agree with SHARED-FIX-017: RH3201 (its fix is an exception), RH5034, RH5104-009, RH7501-004 (each comment stands on a line the fix only moves or leaves), RH8302-004, RH8304, RH8305, RH8307, the comment specs, and the formatter specs. No rule page came in with the merge. The merged change docs stay as written (`sdd/README.md`, *Change docs*); two of their outputs no longer occur: the RH5412 result for `K` and `L` in `three-star-comments-are-ordinary.md`, and entry 2 of `section-block-brace-behind-comment.md`, as far as the brace stands behind a comment on its line.

## Examples for the tests

- RH5602-004, SHARED-EMPTY-008, SHARED-EMPTY-012.

## Tests that must follow

`RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests` (three conflict regions). `apply-fix.sh RH5412` on the merged production code gives, LF and CRLF alike:

| Test from #2488 | Result |
|---|---|
| The specification example of SHARED-EMPTY-008 (the first two conflict regions) | as the spec now shows it |
| `VerifyThreeStarCommentBetweenClosingBraceAndSemicolonKeepsTheFixInEveryDocumentationMode`, row `On its own line` | fix offered, result as in the row |
| The same test, its other five rows | no fix offered |
| `VerifyThreeStarCommentBehindTheSemicolonKeepsTheFixInEveryDocumentationMode`, all three rows | no fix offered |
| `VerifyDocumentationCommentNextToAThreeStarCommentWithholdsTheFixInEveryDocumentationMode` | not run; it expects no fix, and every declaration in it also has a comment that shares a line with code |

`VerifySpecificationExampleOfADocumentationCommentBelowTheSemicolonKeepsTheFix`, this run's side of the third region, still matches the spec.

`RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixPlacesSwitchSectionBlockBelowCommentOfTheLabelsLineInLambdaOfMethod` fails for LF and CRLF: no fix is offered, because the fix would split the line `b */ { A(); break; }`. It merged without a conflict and tags SHARED-BODY-003 and FMT-BREAK-103.

The other tests of these classes pass on the merged code: RH3201, RH3202, RH5034, RH5205, RH7501, RH8302, RH8304, RH8305, RH8307 (1067 passed, only the two cases above failed). Not run: every other analyzer class, and the formatter, Core, and CLI tests.

## Examples checked

- **All before/after examples of the analyzer and shared specs**, on the merged tree: `apply-fix.sh --diagnostics-only RH5104` ran over every block that holds a comment (1468 blocks, LF and CRLF, every arm accounted for). A script listed each block with a reported comment whose line is missing in the next block, and I read that list. RH5602-004 was the only stale example. Limits: the list compares text and does not run each fix, and 7 blocks do not parse on their own (one each in RH3201, RH8402, and `blank-line-spacing.md`, four in RH5604). The first run of this sweep lost part of its fixtures to a lack of memory; this is the complete repetition, in smaller parts, and took about four minutes.
- **Blocks new or changed by the merge** (112): the same check, no stale example left. `apply-fix.sh` for RH3201, RH5412, RH7501, RH8302, RH8305, and RH8307 on their blocks: every before/after pair gives the shown output, and every "no code fix is offered" holds. For RH7501-004, `case 1` to `case 3` are fixed and `case 4` is not.
- **Rule pages**: the same check over the 216 example blocks with a comment under `documentation/rules/`; only the pages of RH5104 and RH6025, whose fixes are exceptions, change such a line.
- **RH5602-004**: `apply-fix.sh RH5602` gives the shown output; `compile-fixture.sh` compiles.
- **Change doc, `class K { } /*** d ***/;`**: `apply-fix.sh RH5412` gives `no-fix-offered`. The output of `main` comes from `three-star-comments-are-ordinary.md` and was not run.
- **`scripts/test.sh --project architecture`**: 368 of 368 pass, in a copy of the tree outside the repository with `main`'s version of the RH5412 test file. In the repository the build stops at the conflict markers.

## Output questions

_None._ Decision 16 and the answers 4A and 11A decide every case.

## Internal choices

- **The SHARED-EMPTY-012 example keeps its input** and states the missing fix, instead of being removed, so the spec shows decision 16. Alternative: drop it, since `; // x` above shows the same.
- **RH5602-004 gets no negative example**; SHARED-FIX-017 names whitespace at the end of a line, and a test of RH5602 already pins it. Alternative: a second block with `int y; /* note */`.
- **The change doc does not list the RH3202 case**: entry 1 covers a fix that splits a line. Alternative: a sentence that names the block of a switch section.

## Follow-up candidates

_None._
