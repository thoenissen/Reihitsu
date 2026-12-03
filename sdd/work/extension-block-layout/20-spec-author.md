Role: spec author
Commit: 4e26c05
Verdict: spec written

This is the architecture round for the auditor's finding 2 (`19-auditor.md`), which repeats finding 1 (`13-auditor.md`), as the lead decided in `00-lead.md` (Decisions taken, row 12). The prompt carried the lead's decision and no other suspected cause. I wrote the spec from the findings, the specs, and today's output, not from the list of cells in the decision's wording.

## Changed requirements

- RH5110-006 — A declaration whose first token stands behind only comment text or its own label is not reported — changed (restated in place). The ID was added by this run and never shipped, so I restated it instead of retiring it and adding a new one. The cause, in syntax-tree terms, is this: the declaration's first token does not start its line (SHARED-BLANK-008), and one of the following holds:
  - (a) no token stands in front of it on that line. The token in front of it in the syntax tree ends on an earlier line, or there is none. Then only comment text stands in front of the first token, whichever token owns that text: the first token's own leading trivia, or the trailing trivia of the token in front, holding the last line of a multi-line comment.
  - (b) the declaration is `LabeledStatementSyntax.Statement`.
  
  On the other side, the following stay reported and fixed:
  - a first token behind any other token on its line: the end of a member, a statement, or a using directive, an opening brace, or a `case` label. This includes the case where a comment stands in between. SHARED-FIX-007's `int _a; void P<U>()` is in the example.
  - a first token that starts its line, including one with a comment on the line above.
  - a comment only behind the first token, or in front of a later token.
  
  Nested declarations are judged by their own first token. That rule and example 3 are unchanged.
- RH5110-001 — clarified. The pointer sentence is restated to match. `Uses` gains FMT-BREAK-002, FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-035, SHARED-BLANK-008, SHARED-COMMENT-012, and SHARED-FIX-007, which RH5110-006 now cites.
- Change doc `sdd/changes/2026-12/extension-block-layout.md`:
  - The *What* bullet is restated.
  - The *Decisions* section is renamed *RH5110 does not report a declaration behind comment text or its label on its line*. It gains the two new members (trailing multi-line comment before `extension`, and a label before a local function), the cause-based check, the reported side with SHARED-FIX-007, and two more rejected alternatives: a refusal by a list of shapes, and anchoring RH5110's column at the line start, which would predict the formatter.
  - It is still not listed under *Visible output changes*, per decision 12.
- The rule page `documentation/rules/RH5110.md` is unchanged. This narrows the report in a corner case, and the role file keeps that off the page.

## Examples for the tests

RH5110-006 has three examples:
1. Not reported. Example 1 adds two declarations behind the last line of a multi-line comment owned by the token in front:
   - `int _a; /* a` ⏎ `b */ void N<U>()`, which replaces the earlier leading-trivia multi-line case;
   - `static int _b; /* x` ⏎ `y */ extension<T>(T[] values)`.

   It also adds a labeled local function (`L: void F<U>() where U : struct`). The class with `/* c */`, `/** d */ void M<U>()`, and `/* c */ extension` stay. Split it per owner kind and per branch, (a) and (b). The existing leading-trivia multi-line test (`/* a` ⏎ `b */ void N<U>()`) still holds under branch (a) and can stay, with its doc comment updated.
2. Reported and fixed. The `int _a; void P<U>() where U : struct` member is added, and the fixed result splits it into `int _a;` ⏎ `void P<U>()` ⏎ `    where U : struct`. A `case 1: void F<U>() …` member and an opening-brace member (`class O { /* c */ void M<U>() …`) are other members of this side. I checked both (below), and they could get tests of their own.
3. Nested: unchanged.

Formatter-closure tests should cover the formatter's output of the two new branches: the trailing multi-line comment, and the label. That output is the auditor's cycle. Today both are reported.

## Examples checked

Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sa20/`.
- RH5110-006 example 1 (`neg/n.cs`):
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH5110` today: `fixed (3 iterations)`, LF and CRLF.
  - `format.sh` (`negf/n.cs`) leaves `b */ void N`, `y */ extension`, and `L: void F` in front, with each clause one level deeper than its line's start. `apply-fix.sh` on that output reports it again and moves the clauses and bodies to the first token's column, which is finding 2's cycle.
  - After the change, the input and its formatted output must give `no-diagnostic`. That is not built yet.
- RH5110-006 example 2 (`pos/p.cs` → `posout/p.cs`):
  - `compile-fixture.sh`: both compile.
  - `apply-fix.sh RH5110`: `fixed (2 iterations)`, LF and CRLF. Its result equals `posout/p.cs` exactly.
  - `apply-fix.sh` on `posout`: `no-diagnostic`.
  - `format.sh`, run twice on a copy: equals `posout/p.cs` except for the file's final line break, which is today's whole-document behavior and not part of the example.
- RH5110-006 example 3: unchanged since `14-spec-author.md`.
- Change doc example (`cd/a.cs`):
  - `compile-fixture.sh`: compiles.
  - `format.sh` gives `       y */ extension<T>(T value)` ⏎ `        where T : class` and `L: void F<T>()` ⏎ `            where T : class`.
  - `apply-fix.sh` on that output: `fixed (2 iterations)`, so the formatter's output is reported today, as the doc says.
- Reported-side probes (`probe/`, and their formatter outputs in `probef/`), all compiling:
  - `namespace N; class C<T> …`, `using System; class C<T> …`, `[assembly: …] class C<T> …`, and `class O { /* c */ void M<U>() …`: `fixed (1 iteration)`. Their formatter outputs give `no-diagnostic`. They stay reported, and they hold.
  - `case 1: L: void F<T>() …` (`casel.cs`) and `L: /* x` ⏎ `y */ void F<T>() …` (`labml.cs`): the formatter keeps the label, and its output is reported today. Both fall under branch (b), and `labml` under (a) as well.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._ Lead decision 12 settles the refusal. Not reporting a rare input class puts nothing in question (`maintainer.md`). The PR's Review notes should name the class in the new terms: comment text only, or the declaration's own label, in front of its first token on its line.

## Internal choices

- I restated RH5110-006 in place instead of retiring it and adding RH5110-007. The ID came in with this unshipped run, so no released link or test outside the run depends on its old wording, and the rulebook's retirement exists for dropped requirements. Alternative: retire RH5110-006 and add RH5110-007, which would also need re-tagging all 18 tests.
- I stated branch (a) as "the token in front ends on an earlier line, or there is none", not as "a comment in some trivia list". This one check covers the leading-trivia member, the trailing multi-line member, and the start of the file without naming trivia owners. Alternative: two checks, one per trivia owner, which is a list.
- I stated branch (b) by node kind (`LabeledStatementSyntax.Statement`), not as "the token in front is a colon". Alternative: a token-kind test, which would also match `case 1:`, and the formatter breaks that one away.
- The Why says that comment text and the label *can* stay in front of the first token. It does not claim the formatter always keeps a member behind a multi-line comment's `*/`. Today it does, and that contradicts SHARED-COMMENT-012 (follow-up candidate in `00-lead.md`). The refusal does not depend on that behavior.

## Follow-up candidates

_None_ beyond the one `00-lead.md` already records (`MemberLineStartRewriter`). Fixing that one would not make branch (a) unnecessary for the leading-trivia member.
