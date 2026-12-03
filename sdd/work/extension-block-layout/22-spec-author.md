Role: spec author
Commit: 096032d
Verdict: spec written

The run widens the refusal under lead decision 16 (`00-lead.md`, rows 12, 15, 16). The prompt carried that decision as the lead's own; I did not use it as a suspected cause. I wrote the cause from `21-test-implementer.md` (*Observation*) and from today's output, which I checked with the scripts (below).

## thoenissen/Reihitsu#1785

Nothing to do. RH5110-006 belongs to #1636's half of the run.

## thoenissen/Reihitsu#1636

### Changed requirements

- RH5110-006 — *A declaration directly behind comment text or its own label on its line is not reported* — changed. It is restated in place (row 15), and its title changed. The cause, in syntax-tree terms:
  - The first token does not start its line (SHARED-BLANK-008).
  - What stands **directly** in front of the first token on that line, with only whitespace between, is one of two things:
    - (a) comment text, whichever token owns it: the first token's leading trivia, the trailing trivia of the token in front, or the last line of a multi-line comment. This holds whatever stands in front of that comment on the line.
    - (b) the `:` of the labeled statement whose `Statement` is the declaration.
  - The earlier branch (a), "no token in front on the line", is a special case of the new (a) and is folded into it.
  - Reported side: the token directly in front is not the own label's colon. Examples are the end of a member, a statement, or a using directive, a `{`, or a `case` label. This also holds with a comment earlier on the line, in front of that token. The other two reported cells are unchanged: a first token that starts its line, and a comment only behind the first token or in front of a later token.
  - The *Why* is restated. The fix formats the declaration alone and keeps it behind a directly preceding comment in every case. Whether whole-document formatting keeps the declaration there or breaks it away depends on the comment's owner and on what stands in front of the comment, and the check does not predict that.
- RH5110-001 — clarified. Only the pointer sentence to RH5110-006 changed. The `Uses` row is unchanged, because every ID cited is already in it.
- Change doc `sdd/changes/2026-12/extension-block-layout.md`:
  - The *What* bullet for RH5110-006 is restated.
  - *Decisions* → *RH5110 does not report a declaration behind comment text or its label on its line* gains three things:
    - the third member, a comment between a token that formatting breaks away and the first token, with the fix's result today;
    - the restated check;
    - one more rejected alternative: making the fix break the declaration away behind a comment.
  - The rejected "refusal by a list" alternative now names both earlier lists.
  - The section is still not listed under *Visible output changes* (rows 12 and 16).
- The rule page `documentation/rules/RH5110.md` is unchanged. This is a narrowed report in a corner case.

### Examples for the tests

RH5110-006, examples 1 and 2. Example 3 is unchanged.
- Example 1 (not reported) adds two cases:
  - `int _b; /* e */ void P<U>() where U : struct` in class `C`;
  - `static int _c; /* z */ extension<T>(T? value) where T : struct` in `E`.

  These are the cells of `21-test-implementer.md`'s *Observation*. The tests `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` and `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` now sit on the not-reported side.
- Example 2 (reported and fixed) adds `/* f */ int _b; void Q<U>() where U : struct`, whose fix result is `/* f */ int _b;` ⏎ `void Q<U>()` ⏎ `    where U : struct`. This is the boundary of the new (a): there is a comment on the line, but a token stands directly in front of the first token.
- Other members of the new not-reported side, named in the text but not in an example:
  - `{ /* c */ void M<U>()` and `case 1: /* c */ void F<T>()`, which move from the reported side to the not-reported side;
  - `int x = 1; /* c */ void F<T>()`, a statement in front;
  - `L: /* c */ void F<T>()` and `/* c */ L: void F<T>()`.

  `VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsReported` now contradicts the spec. Its cell (`{ /* c */ void M`) is not reported.

### Examples checked

Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sa22/`.
- Example 1 (`neg/n.cs`):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH5110` today: `fixed (5 iterations)`, LF and CRLF. It is reported today, and must give `no-diagnostic` once the change is built.
  - `format.sh`: puts `void P` and the `_c` extension block on lines of their own. It keeps `b */ void N`, `y */ extension`, `L: void F`, and `/* c */ extension` behind their comment or label.
- Example 2 (`pos/p.cs` → `posout/p.cs`):
  - `compile-fixture.sh`: both compile.
  - `apply-fix.sh RH5110`: `fixed (2 iterations)`, LF and CRLF. The LF diff applied to the input equals `posout/p.cs` exactly.
  - `apply-fix.sh` on `posout`: `no-diagnostic`.
  - `format.sh`, run twice on a copy: equals `posout/p.cs` except for the file's final line break, which is today's whole-document behavior.
- Change-doc example (`probe/extcomment.cs`):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh`: `fixed (1 iteration)`. The diff is the "The fix gives" block exactly.
  - `format.sh` puts `extension` on its own line, and the formatted result gives `no-diagnostic`.
- Probes (`probe/`, 11 files, all compiling): `apply-fix.sh` reports and fixes every one today. Each fix keeps the declaration on its line and lays it out from the first token's column, except `fieldnocomment` and `commentbeforefield`, which the fix splits. On `format.sh`'s output (`probef/`), every probe gives `no-diagnostic` except `labelcomment` and `commentlabel`, where the formatter keeps the label (and comment) in front and its output is reported. The comment-in-gap cells (`fieldcomment`, `extcomment`, `stmtcomment`, `bracecomment`, `casecomment`) are broken away by formatting but kept on the line by the fix. That is the defect the refusal covers.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

### Output questions

_None._ Lead decision 16 settles the refusal. Not reporting a rare input class puts nothing in question (`maintainer.md`). The PR's Review notes should name the class in its final terms: comment text or the declaration's own label directly in front of its first token on its line.

### Internal choices

- The "no token in front on the line" branch is folded into "comment text directly in front" rather than kept as a separate bullet. The alternative was to keep three branches. One cause reads better, and the two are equivalent: with no token in front on the line, only comment trivia can stand there.
- The title is restated. The ID came in with this run (row 15).

### Follow-up candidates

- A reported-side fix result that SHARED-FIX-007 may not cover. RH5110-006 says such a result "follows SHARED-FIX-007", but the RH5110 fix does not break a declaration away from an opening brace or a `case` label on its line, even with no comment. It lays the clause and body out from the first token's column, and formatting the document then moves them:
  - `class O { void M<U>() where U : struct` gives `class O { void M<U>()` ⏎ `              where U : struct` ⏎ `          {` (probe `bracenocomment.cs`);
  - `static class E { extension<T>(T value) where T : class …` gives the same shape (fixture `brace/b.cs`);
  - `case 1: void F<T>() where T : class` gives the same shape (probe `casenocomment.cs`).

  SHARED-FIX-007's *Shared line* bullet names two members, not a `{` or a `case` label. Whether its first sentence ("formatting the result changes nothing in that code") is violated here is for the lead to judge. The method and `case` cells are pre-existing on `main`. The extension-block cell exists only through this run, because RH5110 did not report extension blocks before. The test implementer left these fix results untested in `21-test-implementer.md`, *Not covered*.
